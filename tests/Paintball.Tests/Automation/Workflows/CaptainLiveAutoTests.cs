using System.Net;
using System.Text.RegularExpressions;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Workflows;

[Collection(LiveAppCollection.Name)]
public class CaptainLiveAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_29_CaptainMyTeam_AutoCreatesDefaultTeamOnFirstVisit()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        var resp = await client.GetAsync("/Captain/MyTeam");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Contains("Đội Auto Captain", await LiveAppFixture.ReadDecodedHtmlAsync(resp));
    }

    [Fact]
    public async Task Auto_30_CaptainCreateTeam_BlockedWhenTeamAlreadyExists()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Captain/MyTeam")).Content.ReadAsStringAsync());
        var resp = await LiveAppFixture.PostFormAsync(client, "/Captain/CreateTeam", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Name"] = "Second Team"
        });
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
        Assert.Contains("Bạn đã có đội tuyển rồi", await LiveAppFixture.ReadDecodedHtmlAsync(await client.GetAsync("/Captain/MyTeam")));
    }

    [Fact]
    public async Task Auto_31_CaptainRegisterNonExistentTournament_ShowsErrorMessage()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);
        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Captain/MyTeam")).Content.ReadAsStringAsync());

        var resp = await LiveAppFixture.PostFormAsync(client, "/Captain/RegisterTournament", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["tournamentId"] = "999999"
        });
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
        Assert.Contains("Giải đấu không tồn tại", await LiveAppFixture.ReadDecodedHtmlAsync(await client.GetAsync("/Captain/Tournaments")));
    }

    [Fact]
    public async Task Auto_32_CaptainTournamentsAndMyMatches_RenderHttp200()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);
        await client.GetAsync("/Captain/MyTeam");

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Captain/Tournaments")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Captain/MyMatches")).StatusCode);
    }

    [Fact]
    public async Task Auto_46_CaptainEditTeamAndAddAthlete_PersistsAndRendersUpdatedRoster()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        var myTeamHtml = await (await client.GetAsync("/Captain/MyTeam")).Content.ReadAsStringAsync();
        var token = LiveAppFixture.ExtractAntiForgeryToken(myTeamHtml);
        var teamIdMatch = Regex.Match(myTeamHtml, @"name=""TeamId""\s+value=""(\d+)""");
        Assert.True(teamIdMatch.Success);
        var teamId = teamIdMatch.Groups[1].Value;

        var newTeamName = $"Auto Squad {Guid.NewGuid():N}"[..18];
        var editResp = await LiveAppFixture.PostFormAsync(client, "/Captain/EditTeam", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["TeamId"] = teamId,
            ["Name"] = newTeamName,
            ["Contact"] = "0909888777"
        });
        Assert.Equal(HttpStatusCode.Redirect, editResp.StatusCode);

        var addResp = await LiveAppFixture.PostFormAsync(client, "/Captain/AddAthlete", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["TeamId"] = teamId,
            ["FullName"] = "Nguyễn Thành Viên Auto",
            ["Contact"] = "0911222333"
        });
        Assert.Equal(HttpStatusCode.Redirect, addResp.StatusCode);

        var updatedHtml = await LiveAppFixture.ReadDecodedHtmlAsync(await client.GetAsync("/Captain/MyTeam"));
        Assert.Contains(newTeamName, updatedHtml);
        Assert.Contains("Nguyễn Thành Viên Auto", updatedHtml);
    }

    [Fact]
    public async Task Auto_47_CaptainPostWithoutCsrf_ReturnsHttp400()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);
        await client.GetAsync("/Captain/MyTeam");

        var resp = await LiveAppFixture.PostFormAsync(client, "/Captain/AddAthlete", new Dictionary<string, string>
        {
            ["TeamId"] = "1",
            ["FullName"] = "No CSRF Athlete"
        });
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}
