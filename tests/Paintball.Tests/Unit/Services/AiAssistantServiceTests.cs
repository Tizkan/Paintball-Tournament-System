using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;
using Xunit;

namespace Paintball.Tests.Unit.Services;

public class AiAssistantServiceTests
{
    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static IConfiguration CreateConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Support:Email"] = "support@paintball.vn",
                ["Support:Hotline"] = "0900 123 456",
                ["Support:WorkingHours"] = "07:30 – 18:00"
            })
            .Build();

    [Fact]
    public async Task AskAsync_InScopeTournamentQuestion_ReturnsLiveDbInfoWithoutEscalation()
    {
        await using var db = CreateDb();
        db.Tournaments.Add(new Tournament
        {
            Name = "Paintball Spring Cup 2026",
            Status = TournamentStatus.RegistrationOpen,
            MaxTeams = 16,
            GroupCount = 4,
            OrganizerEmail = "btc-spring@paintball.vn",
            RegistrationStart = new DateTime(2026, 3, 1),
            RegistrationEnd = new DateTime(2026, 3, 20)
        });
        await db.SaveChangesAsync();

        var service = new AiAssistantService(db, new StubHttpClientFactory(), CreateConfig(), NullLogger<AiAssistantService>.Instance);

        var result = await service.AskAsync(new AssistantChatRequest { Message = "Thông tin giải đấu hiện tại" }, null);

        Assert.False(result.NeedsSupport);
        Assert.False(result.OutOfScope);
        Assert.Null(result.SupportContact);
        Assert.Contains("Paintball Spring Cup 2026", result.Answer);
    }

    [Fact]
    public async Task AskAsync_GroupFormulaQuestion_CalculatesUsingTournamentPlanner()
    {
        await using var db = CreateDb();
        var service = new AiAssistantService(db, new StubHttpClientFactory(), CreateConfig(), NullLogger<AiAssistantService>.Instance);

        var result = await service.AskAsync(new AssistantChatRequest { Message = "16 đội thì chia mấy bảng và bao nhiêu trận?" }, null);

        Assert.False(result.NeedsSupport);
        Assert.False(result.OutOfScope);
        Assert.Contains("4 bảng", result.Answer);
        Assert.Contains("32 trận", result.Answer);
    }

    [Fact]
    public async Task AskAsync_GeneralPaintballKnowledge_AnswersInScope()
    {
        await using var db = CreateDb();
        var service = new AiAssistantService(db, new StubHttpClientFactory(), CreateConfig(), NullLogger<AiAssistantService>.Instance);

        var result = await service.AskAsync(new AssistantChatRequest { Message = "Thể thức 3v3, 5v5 và trang bị Paintball cho người mới?" }, null);

        Assert.False(result.NeedsSupport);
        Assert.False(result.OutOfScope);
        Assert.Contains("3v3", result.Answer);
        Assert.Contains("X-Ball", result.Answer);
    }

    [Fact]
    public async Task AskAsync_UnrelatedOutOfScopeQuestion_RefusesPolitelyWithoutEscalatingToCsnd()
    {
        await using var db = CreateDb();
        var service = new AiAssistantService(db, new StubHttpClientFactory(), CreateConfig(), NullLogger<AiAssistantService>.Instance);

        var result = await service.AskAsync(new AssistantChatRequest { Message = "Chỉ tôi công thức nấu phở bò ngon" }, null);

        Assert.True(result.OutOfScope);
        Assert.False(result.NeedsSupport);
        Assert.Null(result.SupportContact);
        Assert.Contains("ngoài phạm vi", result.Answer);
    }

    [Theory]
    [InlineData("Tôi muốn khiếu nại kết quả trận đấu vừa rồi")]
    [InlineData("Hệ thống bị lỗi không nhận được email tạo giải")]
    [InlineData("Lệ phí tham gia giải và hoàn tiền thế nào?")]
    [InlineData("Đội tôi muốn đổi thành viên sau khi đã chốt lịch")]
    [InlineData("Cho tôi liên hệ bộ phận CSND")]
    public async Task AskAsync_CsndMandatoryScenarios_EscalatesToCsndWithContactCard(string question)
    {
        await using var db = CreateDb();
        db.Tournaments.Add(new Tournament
        {
            Name = "Paintball Open 2026",
            Status = TournamentStatus.RegistrationOpen,
            MaxTeams = 8,
            GroupCount = 2,
            OrganizerEmail = "btc@open2026.vn",
            RegistrationStart = DateTime.Today,
            RegistrationEnd = DateTime.Today.AddDays(10)
        });
        await db.SaveChangesAsync();

        var service = new AiAssistantService(db, new StubHttpClientFactory(), CreateConfig(), NullLogger<AiAssistantService>.Instance);
        var user = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, "Nguyễn Văn A"),
            new Claim(ClaimTypes.Role, "Captain"),
            new Claim("LoginId", "doi1")
        ], "TestAuth"));

        var result = await service.AskAsync(new AssistantChatRequest { Message = question }, user);

        Assert.True(result.NeedsSupport);
        Assert.False(result.OutOfScope);
        Assert.NotNull(result.SupportContact);
        Assert.Equal("btc@open2026.vn", result.SupportContact!.Email);
        Assert.StartsWith("mailto:btc@open2026.vn?", result.SupportContact.MailtoUrl);
        Assert.Contains("Nguyễn Văn A", result.SupportContact.PrefilledSummary);
    }

    [Fact]
    public async Task AskAsync_AccountSelfServiceQuestion_ProvidesGuidanceInsteadOfMandatoryEscalation()
    {
        await using var db = CreateDb();
        var service = new AiAssistantService(db, new StubHttpClientFactory(), CreateConfig(), NullLogger<AiAssistantService>.Instance);

        var result = await service.AskAsync(new AssistantChatRequest { Message = "Quên mật khẩu tài khoản thì xử lý thế nào?" }, null);

        Assert.False(result.NeedsSupport);
        Assert.False(result.OutOfScope);
        Assert.Contains("15 phút", result.Answer);
    }
}
