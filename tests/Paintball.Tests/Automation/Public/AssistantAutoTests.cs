using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Paintball.Tests.Automation.Shared;
using Paintball.Web.Models.ViewModels;
using Xunit;

namespace Paintball.Tests.Automation.Public;

[Collection(LiveAppCollection.Name)]
public class AssistantAutoTests(LiveAppFixture app)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    [Fact]
    public async Task Auto_33_PublicPages_RenderAiAssistantWidgetAndScript()
    {
        using var client = app.CreateClient();
        foreach (var path in new[] { "/", "/Home/Privacy", "/Home/Safety", "/Account/Login" })
        {
            var resp = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            var html = await resp.Content.ReadAsStringAsync();
            Assert.Contains("id=\"pbAiWidget\"", html);
            Assert.Contains("/js/assistant.js", html);
        }
    }

    [Fact]
    public async Task Auto_34_AssistantAsk_EmptyOrTooLongMessage_ReturnsHttp400()
    {
        using var client = app.CreateClient();

        var emptyResp = await client.PostAsJsonAsync("/Assistant/Ask", new AssistantChatRequest { Message = "   " });
        Assert.Equal(HttpStatusCode.BadRequest, emptyResp.StatusCode);

        var longResp = await client.PostAsJsonAsync("/Assistant/Ask", new AssistantChatRequest { Message = new string('a', 1005) });
        Assert.Equal(HttpStatusCode.BadRequest, longResp.StatusCode);
    }

    [Theory]
    [InlineData("Thông tin giải đấu hiện tại")]
    [InlineData("Quy định an toàn trên sân Paintball")]
    [InlineData("Thể thức 3v3, 5v5 và trang bị cho người mới")]
    [InlineData("Cách đăng ký đội tham gia giải")]
    public async Task Auto_35_AssistantAsk_InScopeQuestions_AnswerWithoutEscalation(string question)
    {
        using var client = app.CreateClient();
        var resp = await client.PostAsJsonAsync("/Assistant/Ask", new AssistantChatRequest { Message = question });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var payload = await resp.Content.ReadFromJsonAsync<AssistantChatResponse>(JsonOptions);
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload!.Answer));
        Assert.False(payload.NeedsSupport);
        Assert.False(payload.OutOfScope);
        Assert.Null(payload.SupportContact);
    }

    [Fact]
    public async Task Auto_36_AssistantAsk_TournamentFormula_ReturnsAccurateGroupAndMatchCounts()
    {
        using var client = app.CreateClient();
        var resp = await client.PostAsJsonAsync("/Assistant/Ask", new AssistantChatRequest
        {
            Message = "16 đội thì chia mấy bảng và bao nhiêu trận?"
        });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var payload = await resp.Content.ReadFromJsonAsync<AssistantChatResponse>(JsonOptions);
        Assert.NotNull(payload);
        Assert.False(payload!.NeedsSupport);
        Assert.Contains("4 bảng", payload.Answer);
        Assert.Contains("32 trận", payload.Answer);
    }

    [Fact]
    public async Task Auto_37_AssistantAsk_OutOfScopeQuestion_RefusesPolitelyWithoutCsndCard()
    {
        using var client = app.CreateClient();
        var resp = await client.PostAsJsonAsync("/Assistant/Ask", new AssistantChatRequest
        {
            Message = "Chỉ tôi công thức nấu phở bò ngon"
        });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var payload = await resp.Content.ReadFromJsonAsync<AssistantChatResponse>(JsonOptions);
        Assert.NotNull(payload);
        Assert.True(payload!.OutOfScope);
        Assert.False(payload.NeedsSupport);
        Assert.Null(payload.SupportContact);
    }

    [Theory]
    [InlineData("Tôi muốn khiếu nại kết quả trận đấu")]
    [InlineData("Báo lỗi hệ thống không nhận được email tạo giải")]
    [InlineData("Lệ phí tham gia giải và hoàn tiền thế nào?")]
    [InlineData("Đội tôi muốn đổi thành viên sau khi đã chốt lịch")]
    [InlineData("Cho tôi gặp bộ phận CSND")]
    public async Task Auto_38_AssistantAsk_CsndScenarios_AutoEscalateWithContactCard(string question)
    {
        using var client = app.CreateClient();
        var resp = await client.PostAsJsonAsync("/Assistant/Ask", new AssistantChatRequest { Message = question });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var payload = await resp.Content.ReadFromJsonAsync<AssistantChatResponse>(JsonOptions);
        Assert.NotNull(payload);
        Assert.True(payload!.NeedsSupport);
        Assert.False(payload.OutOfScope);
        Assert.NotNull(payload.SupportContact);
        Assert.False(string.IsNullOrWhiteSpace(payload.SupportContact!.Email));
        Assert.StartsWith("mailto:", payload.SupportContact.MailtoUrl);
        Assert.Contains(question, payload.SupportContact.PrefilledSummary);
    }

    [Fact]
    public async Task Auto_39_AssistantAsk_AuthenticatedUserEscalation_IncludesUserIdentityInSummary()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        var resp = await client.PostAsJsonAsync("/Assistant/Ask", new AssistantChatRequest
        {
            Message = "Tôi muốn liên hệ bộ phận CSND để khiếu nại trận đấu"
        });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var payload = await resp.Content.ReadFromJsonAsync<AssistantChatResponse>(JsonOptions);
        Assert.NotNull(payload);
        Assert.True(payload!.NeedsSupport);
        Assert.NotNull(payload.SupportContact);
        Assert.Contains(loginId, payload.SupportContact!.PrefilledSummary);
    }
}
