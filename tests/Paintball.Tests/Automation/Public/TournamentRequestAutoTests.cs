using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Public;

[Collection(LiveAppCollection.Name)]
public class TournamentRequestAutoTests(LiveAppFixture app)
{
    private static Dictionary<string, string> BuildRequestForm(string token, string regEnd = "2026-06-15", string maxTeams = "8", string ptsWin = "3", string ptsDraw = "1") => new()
    {
        ["__RequestVerificationToken"] = token,
        ["OrganizerName"] = "Auto Org",
        ["OrganizerEmail"] = "autoorg@paintball.test",
        ["OrganizerLoginId"] = $"auto_org_{Guid.NewGuid():N}"[..16],
        ["TournamentName"] = "Auto Cup",
        ["RegistrationStart"] = "2026-06-15",
        ["RegistrationEnd"] = regEnd,
        ["MaxTeams"] = maxTeams,
        ["PointsWin"] = ptsWin,
        ["PointsDraw"] = ptsDraw,
        ["PointsLoss"] = "0",
        ["CourtName"] = "Sân 1",
        ["Province"] = "HCM",
        ["CourtAddress"] = "Q7"
    };

    [Fact]
    public async Task Auto_04_TournamentRequestCreate_GetRendersForm()
    {
        using var client = app.CreateClient();
        var resp = await client.GetAsync("/TournamentRequests/Create");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Contains("__RequestVerificationToken", await resp.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Auto_05_TournamentRequest_EndDateBeforeStartDate_ShowsValidationError()
    {
        using var client = app.CreateClient();
        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/TournamentRequests/Create")).Content.ReadAsStringAsync());
        var resp = await LiveAppFixture.PostFormAsync(client, "/TournamentRequests/Create", BuildRequestForm(token, regEnd: "2026-06-10"));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Contains("Ngày kết thúc đăng ký phải sau ngày bắt đầu", await LiveAppFixture.ReadDecodedHtmlAsync(resp));
    }

    [Fact]
    public async Task Auto_06_TournamentRequest_InvalidPointOrder_ShowsValidationError()
    {
        using var client = app.CreateClient();
        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/TournamentRequests/Create")).Content.ReadAsStringAsync());
        var resp = await LiveAppFixture.PostFormAsync(client, "/TournamentRequests/Create", BuildRequestForm(token, regEnd: "2026-06-25", ptsWin: "2", ptsDraw: "2"));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Contains("Thứ tự điểm cần là thắng", await LiveAppFixture.ReadDecodedHtmlAsync(resp));
    }

    [Fact]
    public async Task Auto_07_TournamentRequest_MaxTeamsLessThan2_RendersWithoutHttp500()
    {
        using var client = app.CreateClient();
        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/TournamentRequests/Create")).Content.ReadAsStringAsync());
        var resp = await LiveAppFixture.PostFormAsync(client, "/TournamentRequests/Create", BuildRequestForm(token, regEnd: "2026-06-25", maxTeams: "1"));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }
}
