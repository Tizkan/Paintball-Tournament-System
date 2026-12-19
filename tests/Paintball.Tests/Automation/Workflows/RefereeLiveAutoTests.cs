using System.Net;
using System.Text.RegularExpressions;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Workflows;

[Collection(LiveAppCollection.Name)]
public class RefereeLiveAutoTests(LiveAppFixture app)
{
    private async Task<(string LoginId, string Password)> CreateRefereeViaAdminAsync()
    {
        using var regClient = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(regClient);

        using var adminClient = app.CreateClient();
        await app.LoginAsync(adminClient, "admin", "Admin@123");
        var usersResp = await adminClient.GetAsync("/Admin/Users");
        Assert.Equal(HttpStatusCode.OK, usersResp.StatusCode);
        var usersHtml = await usersResp.Content.ReadAsStringAsync();
        var token = LiveAppFixture.ExtractAntiForgeryToken(usersHtml);

        var rowPattern = $@"{Regex.Escape(loginId)}.*?action=""/Admin/ChangeUserRole"".*?name=""id""\s+value=""(\d+)""";
        var idMatch = Regex.Match(usersHtml, rowPattern, RegexOptions.Singleline | RegexOptions.IgnoreCase);
        Assert.True(idMatch.Success, $"Could not find user row for {loginId} in /Admin/Users.");
        var userId = idMatch.Groups[1].Value;

        var changeResp = await LiveAppFixture.PostFormAsync(adminClient, "/Admin/ChangeUserRole", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["id"] = userId,
            ["role"] = "Referee"
        });
        Assert.Equal(HttpStatusCode.Redirect, changeResp.StatusCode);

        return (loginId, password);
    }

    [Fact]
    public async Task Auto_43_RefereeMyMatches_RendersHttp200ForAuthenticatedReferee()
    {
        var (loginId, password) = await CreateRefereeViaAdminAsync();
        using var refClient = app.CreateClient();
        var loginResp = await app.LoginAsync(refClient, loginId, password);
        Assert.Equal(HttpStatusCode.Redirect, loginResp.StatusCode);
        Assert.Equal("/Referee/MyMatches", loginResp.Headers.Location?.OriginalString);

        var resp = await refClient.GetAsync("/Referee/MyMatches");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task Auto_44_RefereeEnterScore_InvalidMatchHandledAndMissingCsrfRejected()
    {
        var (loginId, password) = await CreateRefereeViaAdminAsync();
        using var refClient = app.CreateClient();
        await app.LoginAsync(refClient, loginId, password);

        var getInvalid = await refClient.GetAsync("/Referee/EnterScore/999999999");
        Assert.Equal(HttpStatusCode.Redirect, getInvalid.StatusCode);
        Assert.Equal("/Referee/MyMatches", getInvalid.Headers.Location?.OriginalString);

        var postNoCsrf = await LiveAppFixture.PostFormAsync(refClient, "/Referee/EnterScore", new Dictionary<string, string>
        {
            ["MatchId"] = "999999999",
            ["ScoreA"] = "3",
            ["ScoreB"] = "1"
        });
        Assert.Equal(HttpStatusCode.BadRequest, postNoCsrf.StatusCode);
    }

    [Fact]
    public async Task Auto_45_RefereeAccessingOtherRoleRoutes_RedirectedToAccessDenied()
    {
        var (loginId, password) = await CreateRefereeViaAdminAsync();
        using var refClient = app.CreateClient();
        await app.LoginAsync(refClient, loginId, password);

        foreach (var path in new[] { "/Admin", "/Organizer", "/Captain/MyTeam" })
        {
            var resp = await refClient.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Contains("/Account/AccessDenied", resp.Headers.Location?.OriginalString);
        }
    }
}
