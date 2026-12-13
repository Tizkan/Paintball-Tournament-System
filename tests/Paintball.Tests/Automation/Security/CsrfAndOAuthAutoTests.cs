using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Security;

[Collection(LiveAppCollection.Name)]
public class CsrfAndOAuthAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_23_PostLogoutWithoutCsrfToken_ReturnsHttp400()
    {
        using var client = app.CreateClient();
        await app.LoginAsync(client, "admin", "Admin@123");
        var resp = await LiveAppFixture.PostFormAsync(client, "/Account/Logout", new Dictionary<string, string>());
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Auto_24_AdminPostWithoutCsrfToken_ReturnsHttp400()
    {
        using var client = app.CreateClient();
        await app.LoginAsync(client, "admin", "Admin@123");
        var resp = await LiveAppFixture.PostFormAsync(client, "/Admin/DeleteTournament/999999", new Dictionary<string, string>());
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Auto_25_GmailOAuthCallbackWithInvalidState_ReturnsHttp400()
    {
        using var client = app.CreateClient();
        var resp = await client.GetAsync("/GmailOAuth/Callback?code=fake&state=invalid_state");
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}
