using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;

namespace Paintball.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<UserAccount> _hasher;
    private readonly ILogger<AdminController> _logger;
    private readonly IEmailSender _email;
    private readonly IWebHostEnvironment _environment;

    public AdminController(AppDbContext db, IPasswordHasher<UserAccount> hasher, ILogger<AdminController> logger, IEmailSender email, IWebHostEnvironment environment)
    {
        _db = db;
        _hasher = hasher;
        _logger = logger;
        _email = email;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult TournamentRequests() => RedirectToAction(nameof(Tournaments));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveTournamentRequest(long id)
    {
        if (!await _db.GmailIntegrations.AnyAsync(x => x.Id == 1))
        {
            TempData["ErrorMsg"] = "Admin cần kết nối Gmail gửi thư trước khi duyệt. Mở mục Kết nối Gmail, đăng nhập Google rồi thử lại.";
            return RedirectToAction(nameof(Tournaments));
        }

        var request = await _db.TournamentRequests.FirstOrDefaultAsync(r => r.Id == id && r.Status == TournamentRequestStatus.Pending);
        if (request == null) return NotFound();
        if (await _db.Users.AnyAsync(u => u.LoginId == request.OrganizerLoginId))
        {
            TempData["ErrorMsg"] = "Tên đăng nhập BTC này đã được sử dụng. Hãy sửa yêu cầu hoặc chọn tên khác.";
            return RedirectToAction(nameof(Tournaments));
        }

        var organizerPassword = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12)) + "aA1!";
        var refereePassword = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12)) + "rR2!";
        var organizer = new UserAccount { FullName = request.OrganizerName, LoginId = request.OrganizerLoginId, Email = request.OrganizerEmail, Role = Role.Organizer, MustChangePassword = true, CreatedAt = DateTime.UtcNow };
        organizer.PasswordHash = _hasher.HashPassword(organizer, organizerPassword);
        var referee = new UserAccount { FullName = $"Trọng tài - {request.TournamentName}", LoginId = $"ref_{Guid.NewGuid():N}"[..16], Email = request.OrganizerEmail, Role = Role.Referee, MustChangePassword = true, CreatedAt = DateTime.UtcNow };
        referee.PasswordHash = _hasher.HashPassword(referee, refereePassword);
        var tournament = new Tournament
        {
            Name = request.TournamentName, Description = request.Description, RegistrationStart = request.RegistrationStart,
            RegistrationEnd = request.RegistrationEnd, MaxTeams = request.MaxTeams,
            GroupCount = TournamentPlanner.Create(request.MaxTeams).GroupCount,
            Format = "RoundRobin", Status = TournamentStatus.RegistrationOpen, OrganizerEmail = request.OrganizerEmail,
            Rule = new ScoringRule { PointsWin = request.PointsWin, PointsDraw = request.PointsDraw, PointsLoss = request.PointsLoss }
        };
        organizer.Tournament = tournament;
        referee.Tournament = tournament;
        for (var i = 0; i < tournament.GroupCount; i++) tournament.Groups.Add(new TournamentGroup { Name = $"Bảng {(char)('A' + i)}" });
        tournament.Courts.Add(new Court { Name = request.CourtName, Province = request.Province, Address = request.CourtAddress });

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            _db.Users.AddRange(organizer, referee);
            _db.Tournaments.Add(tournament);
            request.Status = TournamentRequestStatus.Approved;
            await _db.SaveChangesAsync();
            tournament.OrganizerUserId = organizer.Id;
            tournament.RefereeUserId = referee.Id;
            await _db.SaveChangesAsync();

            await _email.SendAsync(request.OrganizerEmail, "Thông tin tài khoản tổ chức giải", $"Tài khoản BTC: {organizer.LoginId}\nMật khẩu tạm: {organizerPassword}\nTài khoản trọng tài: {referee.LoginId}\nMật khẩu tạm: {refereePassword}\nHãy đăng nhập và đổi mật khẩu ngay.");
            await transaction.CommitAsync();
            TempData["SuccessMsg"] = "Đã duyệt yêu cầu, tạo giải và gửi thông tin tài khoản.";
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Tournament approval or credentials email failed for request {RequestId}", id);
            var rootError = ex.GetBaseException();
            TempData["ErrorMsg"] = _environment.IsDevelopment()
                ? $"Không thể hoàn tất duyệt; yêu cầu vẫn đang chờ. Lỗi: {rootError.GetType().Name}: {rootError.Message}"
                : ex is EmailDeliveryException
                    ? $"Không gửi được email nên yêu cầu vẫn đang chờ. Chi tiết: {ex.Message}"
                    : "Không thể hoàn tất duyệt và gửi email. Yêu cầu vẫn đang chờ; kiểm tra kết nối Gmail rồi thử lại.";
        }

        return RedirectToAction(nameof(Tournaments));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectTournamentRequest(long id)
    {
        var request = await _db.TournamentRequests.FirstOrDefaultAsync(r => r.Id == id && r.Status == TournamentRequestStatus.Pending);
        if (request != null) { request.Status = TournamentRequestStatus.Rejected; await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Tournaments));
    }

    // 1. Dashboard Quản trị viên
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var vm = new AdminDashboardVM();
        try
        {
            if (_db.Database.CanConnect())
            {
                vm.TotalTournaments = await _db.Tournaments.CountAsync();
                vm.TotalTeams = await _db.Teams.CountAsync();
                vm.TotalMatches = await _db.Matches.CountAsync();
                ViewBag.DatabaseAvailable = true;
            }
            else
            {
                ViewBag.DatabaseAvailable = false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load admin system overview");
            ViewBag.DatabaseAvailable = false;
        }
        return View(vm);
    }
    // 2. Quản lý Giải đấu (Tournaments)
    [HttpGet]
    public async Task<IActionResult> Tournaments()
    {
        ViewBag.TournamentRequests = await _db.TournamentRequests
            .OrderByDescending(r => r.SubmittedAt).ToListAsync();
        var gmailIntegration = await _db.GmailIntegrations.SingleOrDefaultAsync(x => x.Id == 1);
        ViewBag.GmailSenderEmail = gmailIntegration?.SenderEmail;

        var list = new List<AdminTournamentItemVM>();
        try
        {
            if (_db.Database.CanConnect())
            {
                list = await _db.Tournaments
                    .Include(t => t.Rule)
                    .OrderByDescending(t => t.Id)
                    .Select(t => new AdminTournamentItemVM
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Description = t.Description,
                        Status = t.Status.ToString(),
                        MaxTeams = t.MaxTeams,
                        RegisteredTeams = _db.Registrations.Count(r => r.TournamentId == t.Id),
                        GroupCount = t.GroupCount,
                        RegistrationStart = t.RegistrationStart,
                        RegistrationEnd = t.RegistrationEnd,
                        PointsWin = t.Rule != null ? t.Rule.PointsWin : 3,
                        PointsDraw = t.Rule != null ? t.Rule.PointsDraw : 1,
                        PointsLoss = t.Rule != null ? t.Rule.PointsLoss : 0
                    }).ToListAsync();
            }
        }
        catch { }

        return View(list);
    }

    // Tạo giải đấu mới
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CreateTournament(CreateTournamentVM vm) => Forbid();
    // Chỉnh sửa giải đấu
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTournament(EditTournamentVM vm)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMsg"] = "Thông tin giải đấu không hợp lệ.";
            return RedirectToAction(nameof(Tournaments));
        }
        if (vm.RegistrationEnd <= vm.RegistrationStart)
        {
            TempData["ErrorMsg"] = "Ngày kết thúc đăng ký phải sau ngày bắt đầu.";
            return RedirectToAction(nameof(Tournaments));
        }
        if (vm.PointsWin <= vm.PointsDraw || vm.PointsDraw < vm.PointsLoss)
        {
            TempData["ErrorMsg"] = "Thứ tự điểm cần là thắng > hòa ≥ thua.";
            return RedirectToAction(nameof(Tournaments));
        }
        if (vm.MaxTeams < 2)
        {
            TempData["ErrorMsg"] = "Số đội tối đa phải từ 2 trở lên.";
            return RedirectToAction(nameof(Tournaments));
        }

        try
        {
            if (_db.Database.CanConnect())
            {
                var tour = await _db.Tournaments.Include(t => t.Rule).FirstOrDefaultAsync(t => t.Id == vm.Id);
                if (tour == null)
                {
                    TempData["ErrorMsg"] = "Không tìm thấy giải đấu.";
                    return RedirectToAction(nameof(Tournaments));
                }

                tour.Name = vm.Name.Trim();
                tour.Description = vm.Description?.Trim();
                tour.RegistrationStart = vm.RegistrationStart;
                tour.RegistrationEnd = vm.RegistrationEnd;
                tour.MaxTeams = vm.MaxTeams;
                tour.GroupCount = TournamentPlanner.Create(vm.MaxTeams).GroupCount;
                if (Enum.TryParse<TournamentStatus>(vm.Status, out var parsedStatus))
                    tour.Status = parsedStatus;

                if (tour.Rule == null)
                {
                    tour.Rule = new ScoringRule
                    {
                        PointsWin = vm.PointsWin,
                        PointsDraw = vm.PointsDraw,
                        PointsLoss = vm.PointsLoss
                    };
                }
                else
                {
                    tour.Rule.PointsWin = vm.PointsWin;
                    tour.Rule.PointsDraw = vm.PointsDraw;
                    tour.Rule.PointsLoss = vm.PointsLoss;
                }

                await _db.SaveChangesAsync();
                TempData["SuccessMsg"] = $"Đã cập nhật giải đấu '{tour.Name}'!";
            }
        }
        catch
        {
            TempData["ErrorMsg"] = "Không thể cập nhật giải đấu.";
        }

        return RedirectToAction(nameof(Tournaments));
    }

    // Xóa giải đấu
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTournament(long id)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var tour = await _db.Tournaments.FirstOrDefaultAsync(t => t.Id == id);
            if (tour == null)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMsg"] = "Không tìm thấy giải đấu cần xóa.";
                return RedirectToAction(nameof(Tournaments));
            }

            var groupIds = await _db.Groups.Where(g => g.TournamentId == id).Select(g => g.Id).ToListAsync();
            var matchIds = await _db.Matches.Where(m => groupIds.Contains(m.GroupId)).Select(m => m.Id).ToListAsync();
            var accountIds = await _db.Users
                .Where(u => u.TournamentId == id && (u.Role == Role.Organizer || u.Role == Role.Referee))
                .Select(u => u.Id).ToListAsync();

            if (tour.OrganizerUserId.HasValue && await _db.Users.AnyAsync(u => u.Id == tour.OrganizerUserId && u.Role == Role.Organizer))
                accountIds.Add(tour.OrganizerUserId.Value);
            if (tour.RefereeUserId.HasValue && await _db.Users.AnyAsync(u => u.Id == tour.RefereeUserId && u.Role == Role.Referee))
                accountIds.Add(tour.RefereeUserId.Value);
            accountIds = accountIds.Distinct().ToList();

            // Clear the tournament's direct account references before removing those users.
            tour.OrganizerUserId = null;
            tour.RefereeUserId = null;
            await _db.SaveChangesAsync();

            // Remove references to matches and teams first; teams themselves can belong to other tournaments.
            var results = await _db.MatchResults.Where(r => matchIds.Contains(r.MatchId)).ToListAsync();
            var matches = await _db.Matches.Where(m => matchIds.Contains(m.Id)).ToListAsync();
            var rankings = await _db.Rankings.Where(r => groupIds.Contains(r.GroupId)).ToListAsync();
            var registrations = await _db.Registrations.Where(r => r.TournamentId == id).ToListAsync();
            _db.MatchResults.RemoveRange(results);
            _db.Matches.RemoveRange(matches);
            _db.Rankings.RemoveRange(rankings);
            _db.Registrations.RemoveRange(registrations);
            await _db.SaveChangesAsync();

            var slots = await _db.TimeSlots.Where(s => s.TournamentId == id).ToListAsync();
            _db.TimeSlots.RemoveRange(slots);
            await _db.SaveChangesAsync();

            var groups = await _db.Groups.Where(g => g.TournamentId == id).ToListAsync();
            var courts = await _db.Courts.Where(c => c.TournamentId == id).ToListAsync();
            var tieBreaks = await _db.TieBreaks.Where(t => t.TournamentId == id).ToListAsync();
            var rule = await _db.ScoringRules.FirstOrDefaultAsync(r => r.TournamentId == id);
            _db.Groups.RemoveRange(groups);
            _db.Courts.RemoveRange(courts);
            _db.TieBreaks.RemoveRange(tieBreaks);
            if (rule != null) _db.ScoringRules.Remove(rule);
            await _db.SaveChangesAsync();

            if (accountIds.Count > 0)
            {
                var notifications = await _db.Notifications.Where(n => accountIds.Contains(n.RecipientId)).ToListAsync();
                var accounts = await _db.Users.Where(u => accountIds.Contains(u.Id)).ToListAsync();
                _db.Notifications.RemoveRange(notifications);
                _db.Users.RemoveRange(accounts);
                await _db.SaveChangesAsync();
            }

            _db.Tournaments.Remove(tour);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            TempData["SuccessMsg"] = $"Đã xóa giải '{tour.Name}', dữ liệu đăng ký/lịch/kết quả và tài khoản BTC, trọng tài thuộc giải. Hồ sơ đội và thành viên vẫn được giữ.";
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Failed to delete tournament {TournamentId} and its scoped accounts", id);
            TempData["ErrorMsg"] = "Không thể xóa giải đấu.";
        }

        return RedirectToAction(nameof(Tournaments));
    }

    // 3. Quản lý Đội tuyển có trong DB (Registrations)
    [HttpGet]
    public IActionResult Registrations() => RedirectToAction(nameof(Tournaments));
    // 3b. Duyệt hồ sơ đăng ký riêng theo từng giải đấu
    [HttpGet]
    public IActionResult TournamentRegistrations(long id) => RedirectToAction(nameof(Tournaments));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateTournamentGroups(long id)
    {
        try
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();
            var tournament = await _db.Tournaments
                .Include(t => t.Groups)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (tournament == null)
            {
                TempData["ErrorMsg"] = "Không tìm thấy giải đấu.";
                return RedirectToAction(nameof(Tournaments));
            }

            var registrations = await _db.Registrations
                .Include(r => r.Team)
                .Where(r => r.TournamentId == id && r.Status == RegistrationStatus.Approved)
                .OrderBy(r => r.Id)
                .ToListAsync();
            var teams = registrations.Select(r => r.Team).ToList();
            if (teams.Count < 2)
            {
                TempData["ErrorMsg"] = "Cần ít nhất 2 đội đã được duyệt để tạo bảng và lịch vòng bảng.";
                return RedirectToAction(nameof(Tournaments), new { id });
            }
            if (teams.Count > tournament.MaxTeams)
            {
                TempData["ErrorMsg"] = $"Có {teams.Count} đội đã duyệt, vượt quá giới hạn {tournament.MaxTeams} đội của giải.";
                return RedirectToAction(nameof(Tournaments), new { id });
            }

            var oldGroupIds = tournament.Groups.Select(g => g.Id).ToList();
            if (oldGroupIds.Count > 0 && await _db.Matches.AnyAsync(m => oldGroupIds.Contains(m.GroupId)))
            {
                TempData["ErrorMsg"] = "Giải đã có trận đấu. Không thể bốc thăm lại vì sẽ làm thay đổi lịch hiện tại.";
                return RedirectToAction(nameof(Tournaments), new { id });
            }

            if (oldGroupIds.Count > 0)
            {
                var oldRankings = await _db.Rankings.Where(r => oldGroupIds.Contains(r.GroupId)).ToListAsync();
                _db.Rankings.RemoveRange(oldRankings);
                _db.Groups.RemoveRange(tournament.Groups);
                await _db.SaveChangesAsync();
            }

            var plan = TournamentPlanner.Create(teams.Count);
            tournament.GroupCount = plan.GroupCount;
            var groups = Enumerable.Range(0, plan.GroupCount)
                .Select(i => new TournamentGroup { TournamentId = id, Name = $"Bảng {(char)('A' + i)}" })
                .ToList();
            _db.Groups.AddRange(groups);
            await _db.SaveChangesAsync();

            // Xáo trộn trước rồi chia vòng quanh các bảng để số đội giữa các bảng cân bằng.
            var random = Random.Shared;
            for (var i = teams.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (teams[i], teams[j]) = (teams[j], teams[i]);
            }

            var teamsByGroup = Enumerable.Range(0, groups.Count).Select(_ => new List<Team>()).ToArray();
            for (var i = 0; i < teams.Count; i++)
                teamsByGroup[i % groups.Count].Add(teams[i]);

            for (var groupIndex = 0; groupIndex < groups.Count; groupIndex++)
            {
                var group = groups[groupIndex];
                var groupTeams = teamsByGroup[groupIndex];
                foreach (var team in groupTeams)
                    _db.Rankings.Add(new RankingEntry { GroupId = group.Id, TeamId = team.Id, Provisional = true });

                for (var a = 0; a < groupTeams.Count; a++)
                for (var b = a + 1; b < groupTeams.Count; b++)
                    _db.Matches.Add(new Match { GroupId = group.Id, TeamAId = groupTeams[a].Id, TeamBId = groupTeams[b].Id });
            }

            tournament.Status = TournamentStatus.GroupsDrawn;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["SuccessMsg"] = $"Đã chia {teams.Count} đội thành {plan.GroupCount} bảng và tạo {plan.GroupMatches} trận vòng bảng. Dự kiến cả giải: {plan.TotalMatches} trận (bao gồm vòng loại trực tiếp).";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate groups and round-robin schedule for tournament {TournamentId}", id);
            TempData["ErrorMsg"] = $"Không thể tạo bảng và lịch tự động. Chi tiết lỗi: {ex.GetBaseException().Message}";
        }

        return RedirectToAction(nameof(Tournaments), new { id });
    }

    // Duyệt hồ sơ đăng ký
    // 4. Quản lý Tài khoản (Users)
    [HttpGet]
    public async Task<IActionResult> Users()
    {
        var list = new List<AdminUserItemVM>();
        try
        {
            if (_db.Database.CanConnect())
            {
                list = await _db.Users
                    .OrderByDescending(u => u.Id)
                    .Select(u => new AdminUserItemVM
                    {
                        Id = u.Id,
                        FullName = u.FullName,
                        LoginId = u.LoginId,
                        Email = u.Email,
                        PhoneNumber = u.PhoneNumber,
                        Role = u.Role.ToString(),
                        Status = u.Status.ToString(),
                        CreatedAt = u.CreatedAt
                    }).ToListAsync();
            }
        }
        catch { }

        return View(list);
    }

    // Khóa / Mở khóa tài khoản
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserStatus(long id)
    {
        try
        {
            if (_db.Database.CanConnect())
            {
                var user = await _db.Users.FindAsync(id);
                if (user != null)
                {
                    if (user.LoginId.Equals("admin", StringComparison.OrdinalIgnoreCase))
                    {
                        TempData["ErrorMsg"] = "Không thể khóa tài khoản admin mặc định.";
                        return RedirectToAction(nameof(Users));
                    }
                    if (user.Status == AccountStatus.Active) user.Lock();
                    else user.Unlock();
                    await _db.SaveChangesAsync();
                    TempData["SuccessMsg"] = $"Đã cập nhật trạng thái tài khoản {user.LoginId}.";
                }
            }
        }
        catch { }

        return RedirectToAction(nameof(Users));
    }

    // Thay đổi vai trò tài khoản
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeUserRole(long id, Role role)
    {
        try
        {
            if (!Enum.IsDefined(role))
            {
                TempData["ErrorMsg"] = "Vai trò được chọn không hợp lệ.";
                return RedirectToAction(nameof(Users));
            }
            if (_db.Database.CanConnect())
            {
                var user = await _db.Users.FindAsync(id);
                if (user != null)
                {
                    if (user.LoginId == "admin")
                    {
                        TempData["ErrorMsg"] = "Không thể thay đổi vai trò của tài khoản admin mặc định.";
                        return RedirectToAction(nameof(Users));
                    }

                    // BTC phải gắn với một giải cụ thể. Không cho đổi tài khoản bất kỳ
                    // thành BTC nếu chưa được gắn làm người phụ trách giải.
                    if (role == Role.Organizer && user.Role != Role.Organizer &&
                        !await _db.Tournaments.AnyAsync(t => t.OrganizerUserId == user.Id))
                    {
                        TempData["ErrorMsg"] = "Chỉ cấp role BTC thông qua duyệt yêu cầu tạo giải để tài khoản được gắn đúng phạm vi giải.";
                        return RedirectToAction(nameof(Users));
                    }

                    user.Role = role;
                    await _db.SaveChangesAsync();
                    TempData["SuccessMsg"] = $"Đã cập nhật vai trò tài khoản {user.LoginId} thành {role}.";
                }
            }
        }
        catch { }

        return RedirectToAction(nameof(Users));
    }

    // 5. Quản lý Lịch thi đấu (Schedules)
    [HttpGet]
    public async Task<IActionResult> Schedules()
    {
        var list = new List<AdminMatchItemVM>();
        ViewBag.Tournaments = new List<Tournament>();
        ViewBag.Groups = new List<TournamentGroup>();
        ViewBag.Teams = new List<Team>();
        ViewBag.Courts = new List<Court>();
        ViewBag.Referees = new List<UserAccount>();

        try
        {
            if (_db.Database.CanConnect())
            {
                try { ViewBag.Tournaments = await _db.Tournaments.OrderByDescending(t => t.Id).ToListAsync(); } catch { }
                try { ViewBag.Groups = await _db.Groups.OrderBy(g => g.Name).ToListAsync(); } catch { }
                try { ViewBag.Teams = await _db.Teams.OrderBy(t => t.Name).ToListAsync(); } catch { }
                try { ViewBag.Courts = await _db.Courts.Where(c => c.Available).OrderBy(c => c.Name).ToListAsync(); } catch { }
                try { ViewBag.Referees = await _db.Users.Where(u => u.Role == Role.Referee && u.Status == AccountStatus.Active).OrderBy(u => u.FullName).ToListAsync(); } catch { }

                var matches = await _db.Matches
                    .Include(m => m.Group).ThenInclude(g => g.Tournament)
                    .Include(m => m.TeamA)
                    .Include(m => m.TeamB)
                    .Include(m => m.Slot).ThenInclude(s => s!.Court)
                    .Include(m => m.MainReferee)
                    .Include(m => m.Result)
                    .OrderByDescending(m => m.Id)
                    .ToListAsync();

                list = matches.Select(m => new AdminMatchItemVM
                    {
                        Id = m.Id,
                        TournamentId = m.Group.TournamentId,
                        CourtId = m.Slot?.CourtId,
                        DayValue = m.Slot?.Day.ToString("yyyy-MM-dd") ?? "",
                        StartTimeValue = m.Slot?.StartTime.ToString("HH:mm") ?? "",
                        EndTimeValue = m.Slot?.EndTime.ToString("HH:mm") ?? "",
                        TournamentName = m.Group?.Tournament?.Name ?? "Giải đấu",
                        GroupName = m.Group?.Name ?? "Bảng A",
                        CourtName = m.Slot?.Court?.Name ?? "Chưa xếp sân",
                        DateString = m.Slot?.Day.ToString("dd/MM/yyyy") ?? "—",
                        TimeSlotString = m.Slot != null ? $"{m.Slot.StartTime:HH\\:mm} - {m.Slot.EndTime:HH\\:mm}" : "—",
                        TeamAName = m.TeamA?.Name ?? "Đội A",
                        TeamACode = m.TeamA != null && m.TeamA.Name.Length >= 3 ? m.TeamA.Name.Substring(0, 3).ToUpper() : "TMA",
                        TeamBName = m.TeamB?.Name ?? "Đội B",
                        TeamBCode = m.TeamB != null && m.TeamB.Name.Length >= 3 ? m.TeamB.Name.Substring(0, 3).ToUpper() : "TMB",
                        RefereeName = m.MainReferee?.FullName ?? "Chưa phân công",
                        Published = m.Published,
                        ResultId = m.Result?.Id,
                        IsFinal = m.Result?.Status == ResultStatus.Final,
                        ScoreA = m.Result?.ScoreA,
                        ScoreB = m.Result?.ScoreB,
                        ResultStatus = m.Result == null ? "Chưa đấu"
                            : m.Result.Status == ResultStatus.Final ? "Đã kết thúc"
                            : m.Result.Status == ResultStatus.PendingApproval ? "Chờ duyệt" : "Bản nháp"
                    }).ToList();
            }
        }
        catch { }

        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMatchTime(EditScheduleTimeVM vm)
    {
        if (vm.EndTime <= vm.StartTime)
        {
            TempData["ErrorMsg"] = "Giờ kết thúc phải sau giờ bắt đầu.";
            return RedirectToAction(nameof(Schedules));
        }

        try
        {
            var match = await _db.Matches
                .Include(m => m.Group)
                .Include(m => m.Slot)
                .Include(m => m.Result)
                .FirstOrDefaultAsync(m => m.Id == vm.Id);
            if (match == null)
            {
                TempData["ErrorMsg"] = "Không tìm thấy trận đấu cần chỉnh sửa.";
                return RedirectToAction(nameof(Schedules));
            }
            if (match.Result?.Status == ResultStatus.Final)
            {
                TempData["ErrorMsg"] = "Không thể đổi thời gian trận đấu đã chốt kết quả.";
                return RedirectToAction(nameof(Schedules));
            }

            var tournamentId = match.Group.TournamentId;
            var court = vm.CourtId.HasValue && vm.CourtId.Value > 0
                ? await _db.Courts.FirstOrDefaultAsync(c => c.Id == vm.CourtId.Value && c.TournamentId == tournamentId)
                : await _db.Courts.FirstOrDefaultAsync(c => c.TournamentId == tournamentId && c.Available);
            if (court == null && (!vm.CourtId.HasValue || vm.CourtId.Value == 0))
            {
                court = new Court { TournamentId = tournamentId, Name = "Sân A", Available = true };
                _db.Courts.Add(court);
                await _db.SaveChangesAsync();
            }
            if (court == null)
            {
                TempData["ErrorMsg"] = "Sân đã chọn không thuộc giải đấu của trận này.";
                return RedirectToAction(nameof(Schedules));
            }

            var candidate = new TimeSlot
            {
                TournamentId = tournamentId,
                CourtId = court.Id,
                Day = vm.Day,
                StartTime = vm.StartTime,
                EndTime = vm.EndTime
            };

            var otherCourtSlots = await _db.TimeSlots
                .Where(s => s.CourtId == court.Id && s.Day == vm.Day && s.Id != (match.SlotId ?? 0))
                .ToListAsync();
            if (otherCourtSlots.Any(s => s.Overlaps(candidate)))
            {
                TempData["ErrorMsg"] = $"Sân '{court.Name}' đã có lịch trùng giờ trong khung này.";
                return RedirectToAction(nameof(Schedules));
            }

            var teamMatches = await _db.Matches
                .Include(m => m.Slot)
                .Where(m => m.Id != match.Id && m.Slot != null && m.Slot.Day == vm.Day &&
                    (m.TeamAId == match.TeamAId || m.TeamBId == match.TeamAId ||
                     m.TeamAId == match.TeamBId || m.TeamBId == match.TeamBId))
                .ToListAsync();
            if (teamMatches.Any(m => m.Slot != null && m.Slot.Overlaps(candidate)))
            {
                TempData["ErrorMsg"] = "Một trong hai đội đã có trận khác trùng khung giờ này.";
                return RedirectToAction(nameof(Schedules));
            }

            if (match.Slot == null)
            {
                match.Slot = candidate;
            }
            else
            {
                match.Slot.CourtId = court.Id;
                match.Slot.Day = vm.Day;
                match.Slot.StartTime = vm.StartTime;
                match.Slot.EndTime = vm.EndTime;
            }

            await _db.SaveChangesAsync();
            TempData["SuccessMsg"] = "Đã cập nhật sân và thời gian thi đấu.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update schedule time for match {MatchId}", vm.Id);
            TempData["ErrorMsg"] = "Không thể cập nhật lịch thi đấu. Vui lòng kiểm tra lại dữ liệu.";
        }

        return RedirectToAction(nameof(Schedules));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMatch(CreateScheduleMatchVM vm)
    {
        if (vm.TeamAId == vm.TeamBId)
        {
            TempData["ErrorMsg"] = "Hai đội thi đấu không được trùng nhau.";
            return RedirectToAction(nameof(Schedules));
        }

        if (vm.EndTime <= vm.StartTime)
        {
            TempData["ErrorMsg"] = "Giờ kết thúc phải sau giờ bắt đầu.";
            return RedirectToAction(nameof(Schedules));
        }

        try
        {
            if (_db.Database.CanConnect())
            {
                var group = vm.GroupId.HasValue
                    ? await _db.Groups.FindAsync(vm.GroupId.Value)
                    : await _db.Groups.FirstOrDefaultAsync(g => g.TournamentId == vm.TournamentId);

                if (group == null)
                {
                    group = new TournamentGroup { TournamentId = vm.TournamentId, Name = "Bảng A" };
                    _db.Groups.Add(group);
                    await _db.SaveChangesAsync();
                }

                var court = vm.CourtId.HasValue
                    ? await _db.Courts.FindAsync(vm.CourtId.Value)
                    : await _db.Courts.FirstOrDefaultAsync(c => c.TournamentId == vm.TournamentId);

                if (court == null)
                {
                    court = new Court { TournamentId = vm.TournamentId, Name = "Sân A", Available = true };
                    _db.Courts.Add(court);
                    await _db.SaveChangesAsync();
                }

                var newSlot = new TimeSlot
                {
                    TournamentId = vm.TournamentId,
                    CourtId = court.Id,
                    Day = vm.Day,
                    StartTime = vm.StartTime,
                    EndTime = vm.EndTime
                };

                // Kiểm tra trùng khung giờ trên cùng sân
                var courtSlots = await _db.TimeSlots
                    .Where(s => s.CourtId == court.Id && s.Day == vm.Day)
                    .ToListAsync();
                if (courtSlots.Any(s => s.Overlaps(newSlot)))
                {
                    TempData["ErrorMsg"] = $"Sân '{court.Name}' đã có lịch trùng khung giờ {vm.StartTime:HH\\:mm} - {vm.EndTime:HH\\:mm} ngày {vm.Day:dd/MM/yyyy}.";
                    return RedirectToAction(nameof(Schedules));
                }

                // Kiểm tra trùng lịch thi đấu của 2 đội trong cùng khung giờ
                var teamBusy = await _db.Matches
                    .Include(m => m.Slot)
                    .Where(m => m.Slot != null && m.Slot.Day == vm.Day && (m.TeamAId == vm.TeamAId || m.TeamBId == vm.TeamAId || m.TeamAId == vm.TeamBId || m.TeamBId == vm.TeamBId))
                    .ToListAsync();
                if (teamBusy.Any(m => m.Slot != null && m.Slot.Overlaps(newSlot)))
                {
                    TempData["ErrorMsg"] = "Một trong hai đội đã có lịch thi đấu trùng khung giờ này.";
                    return RedirectToAction(nameof(Schedules));
                }

                _db.TimeSlots.Add(newSlot);
                await _db.SaveChangesAsync();

                var match = new Match
                {
                    GroupId = group.Id,
                    TeamAId = vm.TeamAId,
                    TeamBId = vm.TeamBId,
                    SlotId = newSlot.Id,
                    MainRefereeId = vm.MainRefereeId,
                    Published = vm.Published
                };
                _db.Matches.Add(match);
                await _db.SaveChangesAsync();

                TempData["SuccessMsg"] = "Đã tạo lịch thi đấu mới thành công!";
            }
        }
        catch
        {
            TempData["ErrorMsg"] = "Không thể tạo lịch thi đấu. Vui lòng kiểm tra lại dữ liệu.";
        }

        return RedirectToAction(nameof(Schedules));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublishMatch(long id)
    {
        try
        {
            if (_db.Database.CanConnect())
            {
                var match = await _db.Matches.FindAsync(id);
                if (match != null)
                {
                    if (!match.Published && (!match.SlotId.HasValue || !match.MainRefereeId.HasValue))
                    {
                        TempData["ErrorMsg"] = "Không thể công bố trận đấu khi chưa xếp sân/giờ và phân công trọng tài chính.";
                        return RedirectToAction(nameof(Schedules));
                    }
                    match.Published = !match.Published;
                    await _db.SaveChangesAsync();
                    TempData["SuccessMsg"] = match.Published ? "Đã công bố trận đấu lên lịch thi đấu." : "Đã ẩn trận đấu khỏi lịch công khai.";
                }
            }
        }
        catch { }

        return RedirectToAction(nameof(Schedules));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignReferee(long id, long? mainRefereeId)
    {
        try
        {
            if (_db.Database.CanConnect())
            {
                var match = await _db.Matches.FindAsync(id);
                if (match != null)
                {
                    match.MainRefereeId = mainRefereeId;
                    await _db.SaveChangesAsync();
                    TempData["SuccessMsg"] = "Đã cập nhật phân công trọng tài cho trận đấu.";
                }
            }
        }
        catch { }

        return RedirectToAction(nameof(Schedules));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMatch(long id)
    {
        try
        {
            if (_db.Database.CanConnect())
            {
                var match = await _db.Matches.Include(m => m.Result).FirstOrDefaultAsync(m => m.Id == id);
                if (match != null)
                {
                    if (match.Result != null && match.Result.Status == ResultStatus.Final)
                    {
                        TempData["ErrorMsg"] = "Không thể xóa trận đấu đã khóa kết quả.";
                        return RedirectToAction(nameof(Schedules));
                    }
                    _db.Matches.Remove(match);
                    await _db.SaveChangesAsync();
                    TempData["SuccessMsg"] = "Đã xóa trận đấu khỏi lịch.";
                }
            }
        }
        catch { }

        return RedirectToAction(nameof(Schedules));
    }

    // 6. Quản lý Sân thi đấu (Courts)
    [HttpGet]
    public async Task<IActionResult> Courts()
    {
        var list = new List<AdminCourtItemVM>();
        try
        {
            if (_db.Database.CanConnect())
            {
                list = await _db.Courts
                    .Include(c => c.Tournament)
                    .OrderByDescending(c => c.Id)
                    .Select(c => new AdminCourtItemVM
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Province = c.Province,
                        Address = c.Address,
                        TournamentName = c.Tournament != null ? c.Tournament.Name : "Giải đấu",
                        Available = c.Available,
                        SlotCount = _db.Matches.Count(m => m.Slot != null && m.Slot.CourtId == c.Id)
                    }).ToListAsync();

                ViewBag.Tournaments = await _db.Tournaments.OrderByDescending(t => t.Id).ToListAsync();
            }
        }
        catch { }

        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCourt(CreateCourtVM vm)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMsg"] = "Vui lòng nhập tên sân hợp lệ.";
            return RedirectToAction(nameof(Courts));
        }

        try
        {
            if (_db.Database.CanConnect())
            {
                var courtName = vm.Name.Trim();
                bool exists = await _db.Courts.AnyAsync(c => c.TournamentId == vm.TournamentId && c.Name.ToLower() == courtName.ToLower());
                if (exists)
                {
                    TempData["ErrorMsg"] = $"Sân '{courtName}' đã tồn tại trong giải đấu này.";
                    return RedirectToAction(nameof(Courts));
                }

                var court = new Court
                {
                    TournamentId = vm.TournamentId,
                    Name = courtName,
                    Province = vm.Province.Trim(),
                    Address = vm.Address.Trim(),
                    Available = vm.Available
                };
                _db.Courts.Add(court);
                await _db.SaveChangesAsync();
                TempData["SuccessMsg"] = $"Đã tạo sân '{court.Name}' thành công!";
            }
        }
        catch
        {
            TempData["ErrorMsg"] = "Không thể tạo sân. Vui lòng kiểm tra lại.";
        }

        return RedirectToAction(nameof(Courts));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCourtAvailability(long id)
    {
        try
        {
            if (_db.Database.CanConnect())
            {
                var court = await _db.Courts.FindAsync(id);
                if (court != null)
                {
                    court.Available = !court.Available;
                    await _db.SaveChangesAsync();
                    TempData["SuccessMsg"] = $"Đã cập nhật trạng thái sân '{court.Name}'.";
                }
            }
        }
        catch { }

        return RedirectToAction(nameof(Courts));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCourt(long id)
    {
        try
        {
            if (_db.Database.CanConnect())
            {
                bool hasSlots = await _db.TimeSlots.AnyAsync(s => s.CourtId == id);
                if (hasSlots)
                {
                    TempData["ErrorMsg"] = "Không thể xóa sân đã có lịch thi đấu.";
                    return RedirectToAction(nameof(Courts));
                }

                var court = await _db.Courts.FindAsync(id);
                if (court != null)
                {
                    _db.Courts.Remove(court);
                    await _db.SaveChangesAsync();
                    TempData["SuccessMsg"] = $"Đã xóa sân '{court.Name}'.";
                }
            }
        }
        catch { }

        return RedirectToAction(nameof(Courts));
    }
}


