using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Workflows;

[Collection(LiveAppCollection.Name)]
public class OrganizerLiveAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_40_OrganizerPages_RedirectAnonymousToLogin()
    {
        using var client = app.CreateClient();
        foreach (var path in new[] { "/Organizer", "/Organizer/Teams", "/Organizer/Referees", "/Organizer/Matches", "/Organizer/Courts" })
        {
            var resp = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Contains("/Account/Login", resp.Headers.Location?.OriginalString);
        }
    }

    [Fact]
    public async Task Auto_41_OrganizerPagesAndPosts_RejectNonOrganizerRolesWithAccessDenied()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        foreach (var path in new[] { "/Organizer", "/Organizer/Teams", "/Organizer/Referees", "/Organizer/Matches", "/Organizer/Courts" })
        {
            var resp = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Contains("/Account/AccessDenied", resp.Headers.Location?.OriginalString);
        }

        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Captain/MyTeam")).Content.ReadAsStringAsync());
        foreach (var postPath in new[] { "/Organizer/UpdateMatchSchedule", "/Organizer/AssignReferee", "/Organizer/ApproveResult", "/Organizer/AddReferee" })
        {
            var resp = await LiveAppFixture.PostFormAsync(client, postPath, new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token
            });
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Contains("/Account/AccessDenied", resp.Headers.Location?.OriginalString);
        }
    }

    [Fact]
    public async Task Auto_42_OrganizerPostEndpoints_WithoutCsrf_NeverReturnHttp500()
    {
        using var client = app.CreateClient();
        await app.LoginAsync(client, "admin", "Admin@123");

        foreach (var postPath in new[] { "/Organizer/DecideRegistration", "/Organizer/UpdateMatchSchedule", "/Organizer/Finish" })
        {
            var resp = await LiveAppFixture.PostFormAsync(client, postPath, new Dictionary<string, string>());
            Assert.NotEqual(HttpStatusCode.InternalServerError, resp.StatusCode);
            Assert.True(resp.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.BadRequest or HttpStatusCode.Forbidden);
        }
    }
}
