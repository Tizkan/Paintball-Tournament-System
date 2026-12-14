using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Workflows;

[Collection(LiveAppCollection.Name)]
public class AdminLiveAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_26_AdminDashboardAndManagementPages_AllReturnHttp200()
    {
        using var client = app.CreateClient();
        await app.LoginAsync(client, "admin", "Admin@123");

        foreach (var path in new[] { "/Admin", "/Admin/Tournaments", "/Admin/Users", "/Admin/Schedules", "/Admin/Courts", "/GmailOAuth" })
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task Auto_27_AdminDisabledCreateTournament_ReturnsForbidAccessDenied()
    {
        using var client = app.CreateClient();
        await app.LoginAsync(client, "admin", "Admin@123");
        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Admin/Tournaments")).Content.ReadAsStringAsync());

        var resp = await LiveAppFixture.PostFormAsync(client, "/Admin/CreateTournament", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Name"] = "Forbidden"
        });
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
        Assert.Contains("/Account/AccessDenied", resp.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Auto_28_AdminInvalidIdsAndInvalidRoleEnum_HandledWithoutHttp500()
    {
        using var client = app.CreateClient();
        await app.LoginAsync(client, "admin", "Admin@123");
        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Admin/Users")).Content.ReadAsStringAsync());

        var rDel = await LiveAppFixture.PostFormAsync(client, "/Admin/DeleteTournament/999999999", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token
        });
        Assert.NotEqual(HttpStatusCode.InternalServerError, rDel.StatusCode);

        var rRole = await LiveAppFixture.PostFormAsync(client, "/Admin/ChangeUserRole", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["id"] = "1",
            ["role"] = "999"
        });
        Assert.Equal("/Admin/Users", rRole.Headers.Location?.OriginalString);
    }
}
