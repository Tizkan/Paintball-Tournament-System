using System.Net;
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
}
