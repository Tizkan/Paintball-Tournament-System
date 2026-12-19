using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Security;

[Collection(LiveAppCollection.Name)]
public class AuthorizationAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_20_AnonymousUser_RedirectedToLoginOnProtectedRoutes()
    {
        using var client = app.CreateClient();
        foreach (var path in new[] { "/Admin", "/Organizer", "/Captain/MyTeam", "/Referee/MyMatches", "/GmailOAuth", "/Account/ChangePassword" })
        {
            var resp = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Contains("/Account/Login", resp.Headers.Location?.OriginalString);
        }
    }

    [Fact]
    public async Task Auto_21_CaptainAccessingAdminOrganizerReferee_RedirectedToAccessDenied()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        foreach (var path in new[] { "/Admin/Users", "/Admin/Tournaments", "/Organizer/Teams", "/Referee/MyMatches", "/GmailOAuth" })
        {
            var resp = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Contains("/Account/AccessDenied", resp.Headers.Location?.OriginalString);
        }
    }

    [Fact]
    public async Task Auto_22_AdminAccessingOtherRoleRoutes_RedirectedToAccessDenied()
    {
        using var client = app.CreateClient();
        await app.LoginAsync(client, "admin", "Admin@123");

        foreach (var path in new[] { "/Captain/MyTeam", "/Organizer/Index", "/Referee/MyMatches" })
        {
            var resp = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Contains("/Account/AccessDenied", resp.Headers.Location?.OriginalString);
        }
    }
}
