using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Account;

[Collection(LiveAppCollection.Name)]
public class LoginAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_08_AdminLogin_SetsAuthCookieAndRedirectsToAdmin()
    {
        using var client = app.CreateClient();
        var resp = await app.LoginAsync(client, "admin", "Admin@123");
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
        Assert.Equal("/Admin", resp.Headers.Location?.OriginalString);
        Assert.Contains("__PaintballAuth=", resp.Headers.GetValues("Set-Cookie").First());
    }

    [Fact]
    public async Task Auto_09_NonExistentAndSqlInjectionLogin_RejectedWithGenericError()
    {
        using var client = app.CreateClient();
        foreach (var (u, p) in new[] { ("not_exist_auto_999", "SomePass123!"), ("' OR '1'='1", "' OR '1'='1") })
        {
            var resp = await app.LoginAsync(client, u, p);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            Assert.Contains("Thông tin đăng nhập không chính xác", await LiveAppFixture.ReadDecodedHtmlAsync(resp));
        }
    }

    [Fact]
    public async Task Auto_10_LocalReturnUrl_HonoredAfterLogin()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);

        using var loginClient = app.CreateClient();
        var resp = await app.LoginAsync(loginClient, loginId, password, "/Captain/Tournaments");
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
        Assert.Equal("/Captain/Tournaments", resp.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Auto_11_ExternalReturnUrl_BlockedAgainstOpenRedirect()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);

        using var loginClient = app.CreateClient();
        var resp = await app.LoginAsync(loginClient, loginId, password, "https://evil.example.com");
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
        Assert.Equal("/Captain/MyTeam", resp.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Auto_12_LoginIdCaseTrimmedAccepted_PasswordSpacesRejected()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);

        using var cTrim = app.CreateClient();
        var rTrim = await app.LoginAsync(cTrim, $"  {loginId.ToUpperInvariant()}  ", password);
        Assert.Equal("/Captain/MyTeam", rTrim.Headers.Location?.OriginalString);

        using var cSpc = app.CreateClient();
        var rSpc = await app.LoginAsync(cSpc, loginId, $" {password} ");
        Assert.Equal(HttpStatusCode.OK, rSpc.StatusCode);
    }
}
