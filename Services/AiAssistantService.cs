using System.Globalization;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;

namespace Paintball.Web.Services;

public interface IAiAssistantService
{
    Task<AssistantChatResponse> AskAsync(AssistantChatRequest request, ClaimsPrincipal? user, CancellationToken cancellationToken = default);
}

public sealed partial class AiAssistantService(
    AppDbContext db,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<AiAssistantService> logger) : IAiAssistantService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly string[] PaintballDomainSignals =
    [
        "paintball", "sung son", "giai dau", "giai ", "bang dau", "vong bang", "knockout", "loai truc tiep",
        "lich thi dau", "lich dau", "tran dau", "san dau", "san thi dau", "doi tuyen", "doi truong",
        "van dong vien", "vdv", "trong tai", "btc", "ban to chuc", "bang xep hang", "bxh", "ty so",
        "dieu le", "mat na", "khoa nong", "fps", "3v3", "5v5", "x-ball", "xball", "dan son", "ao giap",
        "dang ky giai", "dang nhap", "tai khoan", "mat khau", "ho so"
    ];

    public async Task<AssistantChatResponse> AskAsync(
        AssistantChatRequest request,
        ClaimsPrincipal? user,
        CancellationToken cancellationToken = default)
    {
        var question = (request.Message ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(question))
        {
            return new AssistantChatResponse
            {
                Answer = "Bạn hãy nhập câu hỏi về giải đấu, lịch thi đấu, bảng xếp hạng, điều lệ, kiến thức Paintball hoặc cách sử dụng hệ thống nhé.",
                NeedsSupport = false,
                OutOfScope = false,
                Source = "local"
            };
        }

        var snapshot = await LoadContextSnapshotAsync(user, cancellationToken);
        var normalized = NormalizeText(question);

        // 1. Các tình huống BẮT BUỘC chuyển sang Bộ phận CSND / Hỗ trợ
        if (TryMatchCsndEscalation(normalized, out var csndReason))
        {
            return BuildEscalationResponse(
                "Yêu cầu này thuộc phạm vi xử lý của Bộ phận CSND & Hỗ trợ để đảm bảo chính xác và quyền lợi của bạn. Tôi đã chuẩn bị sẵn thông tin liên hệ và nội dung yêu cầu bên dưới.",
                csndReason,
                question,
                snapshot,
                "local");
        }

        // 2. Ưu tiên gọi Gemini API nếu đã cấu hình AiAssistant:ApiKey
        var apiKey = configuration["AiAssistant:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            var geminiResponse = await TryAskGeminiAsync(question, request.History, snapshot, apiKey, cancellationToken);
            if (geminiResponse != null)
            {
                // Nếu câu hỏi ngoài lề hoàn toàn -> không đẩy sang CSND
                if (geminiResponse.OutOfScope)
                {
                    geminiResponse.NeedsSupport = false;
                    geminiResponse.EscalationReason = null;
                    geminiResponse.SupportContact = null;
                }
                else if (geminiResponse.NeedsSupport && geminiResponse.SupportContact == null)
                {
                    geminiResponse.SupportContact = BuildSupportContact(question, snapshot);
                }
                return geminiResponse;
            }
        }

        // 3. Dự phòng thông minh dựa trên dữ liệu thật từ DB và phạm vi đã thống nhất
        return RespondLocally(question, normalized, snapshot);
    }

    private async Task<AssistantContextSnapshot> LoadContextSnapshotAsync(ClaimsPrincipal? user, CancellationToken ct)
    {
        var snapshot = new AssistantContextSnapshot
        {
            UserName = user?.Identity?.IsAuthenticated == true ? user.Identity.Name : null,
            UserRole = user?.FindFirstValue(ClaimTypes.Role),
            UserLoginId = user?.FindFirstValue("LoginId"),
            SupportEmail = configuration["Support:Email"] ?? "btc@paintballleague.vn",
            SupportHotline = configuration["Support:Hotline"] ?? "0900 123 456",
            WorkingHours = configuration["Support:WorkingHours"] ?? "07:30 – 18:00 hàng ngày"
        };

        try
        {
            var tournaments = await db.Tournaments
                .AsNoTracking()
                .OrderByDescending(t => t.Id)
                .ToListAsync(ct);

            snapshot.TotalTournaments = tournaments.Count;
            snapshot.TotalTeams = await db.Teams.AsNoTracking().CountAsync(ct);
            snapshot.TotalCourts = await db.Courts.AsNoTracking().CountAsync(c => c.Available, ct);

            var active = tournaments.FirstOrDefault(t => t.Status != TournamentStatus.Finished)
                ?? tournaments.FirstOrDefault();

            if (active != null)
            {
                snapshot.ActiveTournamentName = active.Name;
                snapshot.ActiveTournamentStatus = GetStatusLabel(active.Status);
                snapshot.ActiveMaxTeams = active.MaxTeams;
                snapshot.ActiveGroupCount = active.GroupCount;
                snapshot.ActiveRegistrationPeriod = $"{active.RegistrationStart:dd/MM/yyyy} – {active.RegistrationEnd:dd/MM/yyyy}";
                snapshot.ActiveRegisteredTeams = await db.Registrations
                    .AsNoTracking()
                    .CountAsync(r => r.TournamentId == active.Id, ct);

                if (!string.IsNullOrWhiteSpace(active.OrganizerEmail))
                {
                    snapshot.SupportEmail = active.OrganizerEmail.Trim();
                }

                var matches = await db.Matches
                    .AsNoTracking()
                    .Where(m => m.Published && m.Group.TournamentId == active.Id)
                    .Include(m => m.Group)
                    .Include(m => m.TeamA)
                    .Include(m => m.TeamB)
                    .Include(m => m.Slot).ThenInclude(s => s!.Court)
                    .Include(m => m.Result)
                    .OrderBy(m => m.Slot == null)
                    .ThenBy(m => m.Slot!.Day)
                    .ThenBy(m => m.Slot!.StartTime)
                    .Take(5)
                    .ToListAsync(ct);

                snapshot.PublishedMatches = matches.Select(m =>
                {
                    var score = m.Result?.Status == ResultStatus.Final
                        ? $" (KQ: {m.Result.ScoreA}-{m.Result.ScoreB})"
                        : "";
                    var when = m.Slot != null
                        ? $"{m.Slot.Day:dd/MM/yyyy} {m.Slot.StartTime:HH\\:mm}-{m.Slot.EndTime:HH\\:mm} tại {m.Slot.Court?.Name ?? "Sân đấu"}"
                        : "Chưa xếp giờ";
                    return $"{m.Group.Name}: {m.TeamA.Name} vs {m.TeamB.Name} • {when}{score}";
                }).ToList();
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not load database snapshot for AI assistant");
        }

        return snapshot;
    }

    private async Task<AssistantChatResponse?> TryAskGeminiAsync(
        string question,
        List<AssistantHistoryItem>? history,
        AssistantContextSnapshot snapshot,
        string apiKey,
        CancellationToken ct)
    {
        try
        {
            var model = configuration["AiAssistant:Model"];
            if (string.IsNullOrWhiteSpace(model)) model = "gemini-2.5-flash";

            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent?key={Uri.EscapeDataString(apiKey)}";
            var contents = new List<object>();

            if (history != null)
            {
                foreach (var item in history.TakeLast(6))
                {
                    if (string.IsNullOrWhiteSpace(item.Text)) continue;
                    var role = string.Equals(item.Role, "assistant", StringComparison.OrdinalIgnoreCase) ? "model" : "user";
                    contents.Add(new
                    {
                        role,
                        parts = new[] { new { text = item.Text.Length > 600 ? item.Text[..600] : item.Text } }
                    });
                }
            }

            contents.Add(new
            {
                role = "user",
                parts = new[] { new { text = question } }
            });

            var payload = new
            {
                systemInstruction = new
                {
                    parts = new[] { new { text = BuildSystemPrompt(snapshot) } }
                },
                contents,
                generationConfig = new
                {
                    temperature = 0.25,
                    maxOutputTokens = 650,
                    responseMimeType = "application/json"
                }
            };

            var client = httpClientFactory.CreateClient("AiAssistant");
            using var response = await client.PostAsJsonAsync(endpoint, payload, ct);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Gemini API returned status {StatusCode}", response.StatusCode);
                return null;
            }

            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            var rawText = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            if (string.IsNullOrWhiteSpace(rawText)) return null;

            var cleanedJson = StripCodeFences(rawText);
            var parsed = JsonSerializer.Deserialize<GeminiStructuredReply>(cleanedJson, JsonOptions);
            if (parsed == null || string.IsNullOrWhiteSpace(parsed.Answer)) return null;

            var result = new AssistantChatResponse
            {
                Answer = parsed.Answer.Trim(),
                OutOfScope = parsed.OutOfScope,
                NeedsSupport = !parsed.OutOfScope && parsed.NeedsSupport,
                EscalationReason = (!parsed.OutOfScope && parsed.NeedsSupport)
                    ? (string.IsNullOrWhiteSpace(parsed.EscalationReason) ? "Yêu cầu cần Bộ phận CSND & Hỗ trợ xử lý trực tiếp." : parsed.EscalationReason.Trim())
                    : null,
                Source = "gemini",
                QuickLinks = BuildQuickLinksFromTopics(parsed.SuggestedTopics)
            };

            if (result.NeedsSupport)
            {
                result.SupportContact = BuildSupportContact(question, snapshot);
            }

            return result;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Gemini AI assistant call failed; falling back to local assistant.");
            return null;
        }
    }

    private static string BuildSystemPrompt(AssistantContextSnapshot s)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Bạn là Trợ lý ảo AI chính thức của hệ thống quản lý giải đấu súng sơn Paintball League.");
        sb.AppendLine();
        sb.AppendLine("PHÂN LOẠI 3 PHẠM VI BẮT BUỘC:");
        sb.AppendLine("A. TRONG PHẠM VI TỰ TRẢ LỜI (outOfScope=false, needsSupport=false):");
        sb.AppendLine("   - Tra cứu dữ liệu giải đấu, lịch thi đấu, sân đấu, bảng xếp hạng, đội tuyển (chỉ dựa trên dữ liệu cung cấp, không bịa).");
        sb.AppendLine("   - Hướng dẫn thao tác theo 5 vai trò (Khách, Đội trưởng, BTC, Trọng tài, Admin).");
        sb.AppendLine("   - Điều lệ giải đấu, cách tính điểm, quy định an toàn sân Paintball.");
        sb.AppendLine("   - Công thức chia bảng & tính số trận theo số đội (N).");
        sb.AppendLine("   - Kiến thức/luật chơi Paintball phổ thông cho người mới (trang bị, thể thức 3v3, 5v5, X-Ball).");
        sb.AppendLine("   - Hướng dẫn tự kiểm tra tài khoản cơ bản (nhập sai 5 lần tự khóa 15 phút rồi tự mở; kiểm tra hộp thư email khi nhận tài khoản BTC/Trọng tài).");
        sb.AppendLine();
        sb.AppendLine("B. CHUYỂN BỘ PHẬN CSND & HỖ TRỢ (outOfScope=false, needsSupport=true):");
        sb.AppendLine("   - Khiếu nại, tranh chấp kết quả đã chốt, báo gian lận, xin hoãn/dời/hủy trận đấu.");
        sb.AppendLine("   - Báo lỗi kỹ thuật hệ thống, lỗi không nhận được email tạo giải.");
        sb.AppendLine("   - Lệ phí tham gia, thanh toán, hoàn tiền, tài trợ hoặc thuê sân ngoài hệ thống.");
        sb.AppendLine("   - Sửa/gỡ đội hoặc đổi danh sách VĐV sau khi giải đã chốt hoặc đã xếp lịch.");
        sb.AppendLine("   - Người dùng chủ động yêu cầu gặp nhân viên / CSND / BTC.");
        sb.AppendLine("   - Câu hỏi thuộc nghiệp vụ Paintball League nhưng bạn không đủ dữ liệu chắc chắn để giải quyết.");
        sb.AppendLine();
        sb.AppendLine("C. NGOÀI LỀ HOÀN TOÀN (outOfScope=true, needsSupport=false):");
        sb.AppendLine("   - Câu hỏi không liên quan đến Paintball hoặc hệ thống Paintball League (nấu ăn, thời tiết, bài tập, lập trình, y tế, tin tức chung...).");
        sb.AppendLine("   - Từ chối lịch sự bằng tiếng Việt, nhắc rõ phạm vi hỗ trợ của Paintball League và TUYỆT ĐỐI đặt needsSupport=false để không làm phiền bộ phận CSND.");
        sb.AppendLine();
        sb.AppendLine("DỮ LIỆU HỆ THỐNG HIỆN TẠI:");
        sb.AppendLine($"- Tổng số giải đấu: {s.TotalTournaments} | Đội tuyển: {s.TotalTeams} | Sân sẵn sàng: {s.TotalCourts}");
        if (!string.IsNullOrWhiteSpace(s.ActiveTournamentName))
        {
            sb.AppendLine($"- Giải nổi bật: {s.ActiveTournamentName} ({s.ActiveTournamentStatus}), quy mô {s.ActiveRegisteredTeams}/{s.ActiveMaxTeams} đội, {s.ActiveGroupCount} bảng, đăng ký: {s.ActiveRegistrationPeriod}.");
        }
        if (s.PublishedMatches.Count > 0)
        {
            sb.AppendLine("- Trận đấu đã công bố gần nhất:");
            foreach (var m in s.PublishedMatches) sb.AppendLine($"  * {m}");
        }
        if (!string.IsNullOrWhiteSpace(s.UserRole))
        {
            sb.AppendLine($"- Người dùng đang đăng nhập: {s.UserName} (vai trò: {s.UserRole}).");
        }
        sb.AppendLine();
        sb.AppendLine("TRẢ VỀ DUY NHẤT JSON hợp lệ theo schema sau (không thêm markdown):");
        sb.AppendLine("{\"answer\":\"string\",\"needsSupport\":false,\"outOfScope\":false,\"escalationReason\":null,\"suggestedTopics\":[\"schedule|standings|teams|rules|safety|register|organizer-request\"]}");
        return sb.ToString();
    }

    private AssistantChatResponse RespondLocally(string question, string normalized, AssistantContextSnapshot s)
    {
        // 1. Chào hỏi
        if (GreetingRegex().IsMatch(normalized) || ContainsAny(normalized, "ban la ai", "giup duoc gi", "ho tro gi"))
        {
            return new AssistantChatResponse
            {
                Answer = "Xin chào! Tôi là Trợ lý ảo AI của Paintball League. Tôi có thể hỗ trợ bạn:\n" +
                         "• Tra cứu giải đấu, lịch thi đấu, sân đấu, bảng xếp hạng & đội tuyển\n" +
                         "• Hướng dẫn thao tác cho Khách, Đội trưởng, BTC, Trọng tài và Admin\n" +
                         "• Giải đáp điều lệ, quy định an toàn và kiến thức Paintball (3v3, 5v5, X-Ball, trang bị)\n" +
                         "• Tính nhanh số bảng & số trận theo số đội tham dự\n\n" +
                         "Với các vấn đề khiếu nại, lỗi kỹ thuật, lệ phí hoặc sửa đội sau khi chốt lịch, tôi sẽ chuyển ngay sang Bộ phận CSND & Hỗ trợ.",
                NeedsSupport = false,
                OutOfScope = false,
                Source = "local",
                QuickLinks =
                [
                    new() { Label = "Xem lịch thi đấu", Url = "/#schedule" },
                    new() { Label = "Bảng xếp hạng", Url = "/#standings" },
                    new() { Label = "Điều lệ giải", Url = "/Home/Privacy" }
                ]
            };
        }

        // 2. Công thức chia bảng / tính số trận theo N đội
        if (ContainsAny(normalized, "chia bang", "may bang", "bao nhieu bang", "bao nhieu tran", "cong thuc chia", "cong thuc tinh tran", "cong thuc giai", "tinh so tran"))
        {
            var matchNum = NumberRegex().Match(normalized);
            if (matchNum.Success && int.TryParse(matchNum.Value, out var n) && n >= 2 && n <= 64)
            {
                var plan = TournamentPlanner.Create(n);
                var groupBreakdown = string.Join(", ", plan.TeamsPerGroup.Select((sz, i) => $"Bảng {(char)('A' + i)}: {sz} đội"));
                var mins1Court = plan.TotalMatches * 15 + 30;
                var mins2Courts = (int)Math.Ceiling(plan.TotalMatches * 15.0 / 2.0) + 30;
                return new AssistantChatResponse
                {
                    Answer = $"Theo bộ công thức chuẩn cho giải {n} đội:\n" +
                             $"• Số bảng đấu: {plan.GroupCount} bảng ({groupBreakdown})\n" +
                             $"• Mỗi đội bắn tối thiểu: {plan.MinimumMatchesPerTeam} trận\n" +
                             $"• Vòng bảng: {plan.GroupMatches} trận | Vòng loại trực tiếp (Top {plan.Qualifiers}): {plan.KnockoutMatches} trận\n" +
                             $"• Tổng cộng: {plan.TotalMatches} trận đấu\n" +
                             $"• Thời lượng dự kiến: ~{mins1Court} phút (1 sân) hoặc ~{mins2Courts} phút (2 sân).",
                    NeedsSupport = false,
                    Source = "local",
                    QuickLinks = [new() { Label = "Gửi yêu cầu tạo giải", Url = "/TournamentRequests/Create" }]
                };
            }

            return new AssistantChatResponse
            {
                Answer = "Hệ thống chia bảng tự động theo công thức chuẩn: mỗi bảng từ 3–5 đội (tối ưu 4 đội/bảng, số bảng ưu tiên lũy thừa của 2). Bạn có thể hỏi cụ thể như \"12 đội thì chia mấy bảng?\" hoặc \"16 đội có bao nhiêu trận?\" để tôi tính chi tiết ngay.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks = [new() { Label = "Gửi yêu cầu tạo giải", Url = "/TournamentRequests/Create" }]
            };
        }

        // 3. Kiến thức Paintball phổ thông cho người mới (3v3, 5v5, X-Ball, trang bị)
        if (ContainsAny(normalized, "3v3", "5v5", "x-ball", "xball", "trang bi", "sung son", "dan son", "ao giap", "nguoi moi", "choi paintball", "the thuc"))
        {
            return new AssistantChatResponse
            {
                Answer = "Kiến thức Paintball cơ bản cho người mới:\n" +
                         "• Thể thức phổ biến: 3v3 và 5v5 phong trào (5–10 phút/trận, loại trực tiếp hoặc cướp cờ); X-Ball chuyên nghiệp (10–15 phút, đấu nhiều điểm liên tiếp).\n" +
                         "• Trang bị cơ bản: Súng sơn (marker) + bình khí nén, hộp tiếp đạn (hopper), mặt nạ bảo hộ toàn mặt (mask), túi khóa nòng (barrel sock), áo giáp ngực, găng tay và giày bám sân.\n" +
                         "• Nguyên tắc loại: Trúng đạn sơn vỡ rõ trên người/trang bị thì giơ cao súng hô \"Hit/Out\" và rời sân ngay.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks =
                [
                    new() { Label = "Điều lệ giải đấu", Url = "/Home/Privacy" },
                    new() { Label = "Quy định an toàn", Url = "/Home/Safety" }
                ]
            };
        }

        // 4. Quy định an toàn
        if (ContainsAny(normalized, "an toan", "mat na", "mask", "khoa nong", "fps", "toc do dan", "bao ho", "khoang cach"))
        {
            return new AssistantChatResponse
            {
                Answer = "Quy định an toàn bắt buộc trên sân Paintball:\n" +
                         "• Đeo mặt nạ bảo hộ (Mask) liên tục khi ở trong sân, tuyệt đối không tháo khi chưa có lệnh trọng tài.\n" +
                         "• Luôn bật chốt an toàn và bọc túi khóa nòng (Barrel Sock) khi rời sân hoặc ở khu vực chờ.\n" +
                         "• Súng phải kiểm tra tốc độ đạn không vượt quá 280–300 FPS.\n" +
                         "• Không bắn trực diện ở khoảng cách dưới 3m và không bắn người đã báo loại.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks = [new() { Label = "Xem Quy định an toàn", Url = "/Home/Safety" }]
            };
        }

        // 5. Điều lệ / cách tính điểm / xếp hạng
        if (ContainsAny(normalized, "dieu le", "luat choi", "luat thi dau", "luat tinh diem", "luat paintball", "quy che", "tinh diem", "bang xep hang", "xep hang", "bxh", "hieu so"))
        {
            return new AssistantChatResponse
            {
                Answer = "Luật tính điểm & xếp hạng mặc định của giải:\n" +
                         "• Thắng: +3 điểm | Hòa: +1 điểm | Thua: 0 điểm (tùy cấu hình từng giải).\n" +
                         "• Thứ tự ưu tiên khi bằng điểm: Hiệu số điểm (HS) → Tổng điểm ghi được → Đối đầu.\n" +
                         "• Bảng xếp hạng được tự động cập nhật ngay sau khi Trọng tài nhập điểm và BTC giải duyệt chốt kết quả.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks =
                [
                    new() { Label = "Xem Bảng xếp hạng", Url = "/#standings" },
                    new() { Label = "Đọc Điều lệ giải đấu", Url = "/Home/Privacy" }
                ]
            };
        }

        // 6. Hỗ trợ tự khắc phục tài khoản / đăng nhập cơ bản
        if (ContainsAny(normalized, "quen mat khau", "doi mat khau", "khoa tai khoan", "khong dang nhap duoc", "dang nhap"))
        {
            return new AssistantChatResponse
            {
                Answer = "Hướng dẫn xử lý nhanh về tài khoản & đăng nhập:\n" +
                         "• Nếu nhập sai mật khẩu 5 lần liên tiếp, tài khoản sẽ tự khóa tạm 15 phút và tự mở lại sau đó.\n" +
                         "• Tài khoản BTC / Trọng tài được cấp qua email tiêu đề \"Thông tin tài khoản tổ chức giải\" — hãy kiểm tra cả thư mục Spam/Quảng cáo; lần đầu đăng nhập hệ thống sẽ yêu cầu đổi mật khẩu mới (tối thiểu 10 ký tự).\n" +
                         "• Nếu tài khoản bị khóa cố định hoặc gặp lỗi kỹ thuật, hãy nhắn \"Liên hệ CSND\" để kết nối trực tiếp bộ phận hỗ trợ.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks =
                [
                    new() { Label = "Trang Đăng nhập", Url = "/Account/Login" },
                    new() { Label = "Đăng ký tài khoản", Url = "/Account/Register" }
                ]
            };
        }

        // 7. Mở giải / Tổ chức giải mới
        if (ContainsAny(normalized, "to chuc giai", "tao giai", "mo giai", "lam btc", "ban to chuc"))
        {
            return new AssistantChatResponse
            {
                Answer = "Để tổ chức một giải đấu mới trên hệ thống:\n" +
                         "1. Truy cập mục \"Gửi yêu cầu tạo giải\" và điền thông tin giải, số đội dự kiến, địa điểm sân và email BTC.\n" +
                         "2. Admin hệ thống sẽ xét duyệt yêu cầu, tự động khởi tạo giải đấu, chia bảng và gửi tài khoản BTC + Trọng tài qua email.\n" +
                         "3. BTC đăng nhập để duyệt đội đăng ký, xếp lịch sân và duyệt kết quả thi đấu.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks = [new() { Label = "Gửi yêu cầu tạo giải", Url = "/TournamentRequests/Create" }]
            };
        }

        // 8. Lịch thi đấu & sân
        if (ContainsAny(normalized, "lich thi dau", "lich dau", "tran dau", "may gio dau", "san dau", "san thi dau", "lich hom nay", "tran hom nay"))
        {
            if (s.PublishedMatches.Count > 0)
            {
                var listText = string.Join("\n", s.PublishedMatches.Select(m => $"• {m}"));
                return new AssistantChatResponse
                {
                    Answer = $"Lịch thi đấu đã công bố của giải {s.ActiveTournamentName}:\n{listText}",
                    NeedsSupport = false,
                    Source = "local",
                    QuickLinks = [new() { Label = "Xem toàn bộ lịch đấu", Url = "/#schedule" }]
                };
            }

            return new AssistantChatResponse
            {
                Answer = $"Hiện tại hệ thống có {s.TotalCourts} sân sẵn sàng nhưng chưa có trận đấu mới nào được công bố lịch. Lịch sẽ hiển thị ngay khi BTC xếp sân, giờ và phân công trọng tài chính.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks = [new() { Label = "Xem mục Lịch thi đấu", Url = "/#schedule" }]
            };
        }

        // 9. Đăng ký đội / Đội trưởng / Vận động viên
        if (ContainsAny(normalized, "dang ky doi", "tao doi", "doi tuyen", "thanh vien", "van dong vien", "vdv", "doi truong", "tham gia giai", "dang ky tai khoan"))
        {
            return new AssistantChatResponse
            {
                Answer = $"Hiện hệ thống có {s.TotalTeams} đội tuyển. Để tham gia giải đấu:\n" +
                         "1. Đăng ký tài khoản (mặc định vai trò Đội trưởng) và đăng nhập.\n" +
                         "2. Vào mục \"Đội tuyển của tôi\" để đặt tên đội và thêm đủ vận động viên (khuyến nghị 3–5 VĐV).\n" +
                         "3. Vào mục \"Đăng ký giải đấu\" chọn giải đang mở để gửi hồ sơ chờ BTC phê duyệt và bốc bảng.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks =
                [
                    new() { Label = "Đăng ký tài khoản", Url = "/Account/Register" },
                    new() { Label = "Xem danh sách đội", Url = "/#teams" }
                ]
            };
        }

        // 10. Trọng tài & nhập điểm
        if (ContainsAny(normalized, "trong tai", "nhap diem", "ty so", "duyet ket qua", "cham diem"))
        {
            return new AssistantChatResponse
            {
                Answer = "Quy trình nhập và duyệt kết quả trận đấu:\n" +
                         "1. BTC phân công Trọng tài chính và công bố lịch đấu tại mục \"Lịch, điểm & duyệt kết quả\".\n" +
                         "2. Trọng tài đăng nhập → vào \"Trận đấu phân công\" → nhập tỷ số (có thể Lưu nháp hoặc Gửi BTC duyệt).\n" +
                         "3. BTC kiểm tra và bấm \"Duyệt\" để chốt kết quả chính thức và cập nhật Bảng xếp hạng.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks = [new() { Label = "Đăng nhập hệ thống", Url = "/Account/Login" }]
            };
        }

        // 11. Thông tin giải đấu chung
        if (ContainsAny(normalized, "giai dau", "giai nao", "thong tin giai", "mua giai"))
        {
            var tourInfo = !string.IsNullOrWhiteSpace(s.ActiveTournamentName)
                ? $"Giải đấu nổi bật hiện tại là \"{s.ActiveTournamentName}\" (Trạng thái: {s.ActiveTournamentStatus}), quy mô {s.ActiveRegisteredTeams}/{s.ActiveMaxTeams} đội, {s.ActiveGroupCount} bảng, thời gian đăng ký: {s.ActiveRegistrationPeriod}."
                : "Hiện chưa có giải đấu nào đang mở. Bạn có thể theo dõi trang chủ hoặc gửi yêu cầu tạo giải đấu mới.";

            return new AssistantChatResponse
            {
                Answer = $"{tourInfo}\nToàn hệ thống đang có {s.TotalTournaments} giải đấu, {s.TotalTeams} đội tuyển và {s.TotalCourts} sân sẵn sàng.",
                NeedsSupport = false,
                Source = "local",
                QuickLinks =
                [
                    new() { Label = "Xem các giải đấu", Url = "/#tournaments" },
                    new() { Label = "Gửi yêu cầu mở giải", Url = "/TournamentRequests/Create" }
                ]
            };
        }

        // 12. Câu hỏi liên quan Paintball/hệ thống nhưng phức tạp vượt khả năng bot -> chuyển CSND
        if (ContainsAny(normalized, PaintballDomainSignals))
        {
            return BuildEscalationResponse(
                "Câu hỏi của bạn liên quan đến giải đấu Paintball nhưng vượt quá phạm vi xử lý tự động của Trợ lý AI. Tôi đã chuyển tiếp sang Bộ phận CSND & Hỗ trợ để nhân viên hỗ trợ bạn trực tiếp.",
                "Yêu cầu nghiệp vụ chuyên sâu cần Bộ phận CSND & Hỗ trợ kiểm tra trực tiếp.",
                question,
                s,
                "local");
        }

        // 13. Câu hỏi hoàn toàn ngoài lề -> Từ chối lịch sự, KHÔNG đẩy sang CSND
        return new AssistantChatResponse
        {
            Answer = "Xin lỗi, câu hỏi này nằm ngoài phạm vi của hệ thống Paintball League. Tôi chỉ hỗ trợ các thông tin liên quan đến giải đấu súng sơn Paintball (lịch thi đấu, bảng xếp hạng, đội tuyển, điều lệ, quy định an toàn, chia bảng và hướng dẫn sử dụng hệ thống).\n\nBạn có thể chọn một chủ đề bên dưới hoặc nhập câu hỏi liên quan đến Paintball nhé!",
            NeedsSupport = false,
            OutOfScope = true,
            Source = "local",
            QuickLinks =
            [
                new() { Label = "Xem giải đấu", Url = "/#tournaments" },
                new() { Label = "Lịch thi đấu", Url = "/#schedule" },
                new() { Label = "Điều lệ giải", Url = "/Home/Privacy" }
            ]
        };
    }

    private static bool TryMatchCsndEscalation(string normalized, out string reason)
    {
        // 1. Khiếu nại, tranh chấp kết quả đã chốt, báo gian lận, xin hoãn/dời/hủy trận
        if (ContainsAny(normalized,
            "khieu nai", "tranh chap", "gian lan", "khieu kien", "to cao",
            "sua ty so da chot", "doi ket qua", "hoan tran", "doi lich tran", "doi gio dau", "huy tran"))
        {
            reason = "Khiếu nại chuyên môn, tranh chấp kết quả hoặc xin dời/hoãn trận cần Bộ phận CSND & Ban Tổ Chức xử lý trực tiếp.";
            return true;
        }

        // 2. Báo lỗi kỹ thuật hệ thống, lỗi không nhận được email tạo giải
        if (ContainsAny(normalized,
            "bao loi", "loi he thong", "sap web", "web loi", "bi loi",
            "khong nhan duoc email", "khong nhan duoc mail", "chua nhan duoc email", "chua nhan duoc mail", "loi gui mail"))
        {
            reason = "Sự cố kỹ thuật hệ thống hoặc lỗi gửi/nhận email cần Bộ phận CSND & Kỹ thuật kiểm tra trực tiếp.";
            return true;
        }

        // 3. Lệ phí tham gia, thanh toán, hoàn tiền, tài trợ, thuê sân ngoài hệ thống
        if (ContainsAny(normalized,
            "le phi", "dong phi", "thanh toan", "chuyen khoan", "hoan tien",
            "tai tro", "hop tac", "thue san", "dat san ngoai"))
        {
            reason = "Các vấn đề về lệ phí, thanh toán, hoàn tiền, tài trợ hoặc thuê sân cần Bộ phận CSND & BTC trao đổi trực tiếp.";
            return true;
        }

        // 4. Sửa/gỡ đội hoặc đổi danh sách VĐV sau khi giải đã chốt / đã xếp lịch
        var asksTeamChange = ContainsAny(normalized, "sua doi", "go doi", "xoa doi", "doi thanh vien", "doi vdv", "thay vdv", "rut khoi giai", "huy dang ky giai");
        var afterLocked = ContainsAny(normalized, "da chot", "sau khi chot", "da xep lich", "da chia bang", "da duyet", "rut khoi giai");
        if (asksTeamChange && afterLocked)
        {
            reason = "Yêu cầu thay đổi/gỡ đội hoặc danh sách VĐV sau khi đã duyệt/chốt lịch cần Bộ phận CSND & BTC phê duyệt trực tiếp.";
            return true;
        }

        // 5. Người dùng chủ động yêu cầu gặp nhân viên / CSND / BTC
        if (ContainsAny(normalized,
            "gap nhan vien", "nguoi that", "tu van vien", "csnd", "cskh",
            "bo phan ho tro", "lien he ho tro", "lien he btc", "hotline", "so dien thoai ho tro"))
        {
            reason = "Bạn đã yêu cầu kết nối trực tiếp với Bộ phận CSND & Ban Tổ Chức.";
            return true;
        }

        reason = string.Empty;
        return false;
    }

    private static AssistantChatResponse BuildEscalationResponse(
        string answer,
        string reason,
        string question,
        AssistantContextSnapshot snapshot,
        string source)
    {
        return new AssistantChatResponse
        {
            Answer = answer,
            NeedsSupport = true,
            OutOfScope = false,
            EscalationReason = reason,
            Source = source,
            SupportContact = BuildSupportContact(question, snapshot)
        };
    }

    private static SupportContactInfo BuildSupportContact(string question, AssistantContextSnapshot s)
    {
        var sender = !string.IsNullOrWhiteSpace(s.UserName)
            ? $"{s.UserName} ({s.UserRole ?? "Thành viên"}{(string.IsNullOrWhiteSpace(s.UserLoginId) ? "" : $", tài khoản: {s.UserLoginId}")})"
            : "Khách truy cập";

        var subject = "[Paintball League - CSND] Yêu cầu hỗ trợ từ Trợ lý AI";
        var summary = $"Người gửi: {sender}\n" +
                      $"Giải đấu hiện tại: {(string.IsNullOrWhiteSpace(s.ActiveTournamentName) ? "Chưa xác định" : s.ActiveTournamentName)}\n" +
                      $"Nội dung cần CSND hỗ trợ: {question}";

        var mailto = $"mailto:{s.SupportEmail}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(summary)}";

        return new SupportContactInfo
        {
            DepartmentName = "Bộ phận CSND & Hỗ trợ Paintball League",
            Email = s.SupportEmail,
            Hotline = s.SupportHotline,
            WorkingHours = s.WorkingHours,
            MailtoUrl = mailto,
            PrefilledSummary = summary
        };
    }

    private static List<AssistantQuickLink> BuildQuickLinksFromTopics(List<string>? topics)
    {
        var links = new List<AssistantQuickLink>();
        if (topics == null) return links;

        foreach (var topic in topics.Distinct(StringComparer.OrdinalIgnoreCase).Take(3))
        {
            var link = topic.Trim().ToLowerInvariant() switch
            {
                "schedule" => new AssistantQuickLink { Label = "Xem lịch thi đấu", Url = "/#schedule" },
                "standings" => new AssistantQuickLink { Label = "Bảng xếp hạng", Url = "/#standings" },
                "teams" => new AssistantQuickLink { Label = "Đội tuyển", Url = "/#teams" },
                "rules" => new AssistantQuickLink { Label = "Điều lệ giải đấu", Url = "/Home/Privacy" },
                "safety" => new AssistantQuickLink { Label = "Quy định an toàn", Url = "/Home/Safety" },
                "register" => new AssistantQuickLink { Label = "Đăng ký tài khoản", Url = "/Account/Register" },
                "organizer-request" => new AssistantQuickLink { Label = "Gửi yêu cầu tạo giải", Url = "/TournamentRequests/Create" },
                _ => null
            };
            if (link != null) links.Add(link);
        }

        return links;
    }

    private static string StripCodeFences(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            var firstNewLine = trimmed.IndexOf('\n');
            if (firstNewLine >= 0) trimmed = trimmed[(firstNewLine + 1)..];
            if (trimmed.EndsWith("```", StringComparison.Ordinal)) trimmed = trimmed[..^3];
        }
        return trimmed.Trim();
    }

    private static string NormalizeText(string input)
    {
        var formD = input.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);
        foreach (var ch in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    private static bool ContainsAny(string haystack, params string[] needles)
        => needles.Any(n => haystack.Contains(n, StringComparison.Ordinal));

    private static string GetStatusLabel(TournamentStatus status) => status switch
    {
        TournamentStatus.Preparing => "Đang chuẩn bị",
        TournamentStatus.RegistrationOpen => "Đang mở đăng ký",
        TournamentStatus.TeamsLocked => "Đã khóa đội",
        TournamentStatus.GroupsDrawn => "Đã chia bảng",
        TournamentStatus.SchedulePublished => "Đang diễn ra",
        TournamentStatus.Finished => "Đã kết thúc",
        _ => status.ToString()
    };

    [GeneratedRegex(@"\b\d{1,2}\b")]
    private static partial Regex NumberRegex();

    [GeneratedRegex(@"^(xin chao|chao ban|chao|hello|hi|hey|alo)(\b|[\s!.,?]+$)")]
    private static partial Regex GreetingRegex();

    private sealed class AssistantContextSnapshot
    {
        public string? UserName { get; set; }
        public string? UserRole { get; set; }
        public string? UserLoginId { get; set; }
        public int TotalTournaments { get; set; }
        public int TotalTeams { get; set; }
        public int TotalCourts { get; set; }
        public string? ActiveTournamentName { get; set; }
        public string ActiveTournamentStatus { get; set; } = "";
        public int ActiveMaxTeams { get; set; }
        public int ActiveGroupCount { get; set; }
        public int ActiveRegisteredTeams { get; set; }
        public string ActiveRegistrationPeriod { get; set; } = "";
        public List<string> PublishedMatches { get; set; } = new();
        public string SupportEmail { get; set; } = "btc@paintballleague.vn";
        public string SupportHotline { get; set; } = "0900 123 456";
        public string WorkingHours { get; set; } = "07:30 – 18:00 hàng ngày";
    }

    private sealed class GeminiStructuredReply
    {
        public string Answer { get; set; } = "";
        public bool NeedsSupport { get; set; }
        public bool OutOfScope { get; set; }
        public string? EscalationReason { get; set; }
        public List<string>? SuggestedTopics { get; set; }
    }
}
