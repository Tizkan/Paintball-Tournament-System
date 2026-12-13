using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Account;

[Collection(LiveAppCollection.Name)]
public class PasswordAndSessionAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_16_BruteForceFiveWrongPasswords_LocksAccountTemporarily()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);

        for (var i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.OK, (await app.LoginAsync(client, loginId, $"WrongPass!{i}")).StatusCode);

        var lockedResp = await app.LoginAsync(client, loginId, password);
        Assert.Equal(HttpStatusCode.OK, lockedResp.StatusCode);
        Assert.Contains("khóa tạm thời", await LiveAppFixture.ReadDecodedHtmlAsync(lockedResp));
    }

    [Fact]
    public async Task Auto_17_ChangePassword_LessThan10Chars_Rejected()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Account/ChangePassword")).Content.ReadAsStringAsync());
        var resp = await LiveAppFixture.PostFormAsync(client, "/Account/ChangePassword", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["newPassword"] = "short123",
            ["confirmPassword"] = "short123"
        });
        Assert.Contains("ít nhất 10 ký tự", await LiveAppFixture.ReadDecodedHtmlAsync(resp));
    }

    [Fact]
    public async Task Auto_18_ChangePassword_Valid10PlusChars_SucceedsAndNewPasswordWorks()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Account/ChangePassword")).Content.ReadAsStringAsync());
        var newPass = "NewAutoStrongPass#2026";
        var resp = await LiveAppFixture.PostFormAsync(client, "/Account/ChangePassword", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["newPassword"] = newPass,
            ["confirmPassword"] = newPass
        });
        Assert.Equal("/Captain/MyTeam", resp.Headers.Location?.OriginalString);

        using var verifyClient = app.CreateClient();
        Assert.Equal("/Captain/MyTeam", (await app.LoginAsync(verifyClient, loginId, newPass)).Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Auto_19_Logout_ClearsSessionAndBlocksProtectedRoutes()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        await app.LoginAsync(client, loginId, password);

        // Authenticated visiting Login redirects home
        Assert.Equal("/", (await client.GetAsync("/Account/Login")).Headers.Location?.OriginalString);

        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Captain/MyTeam")).Content.ReadAsStringAsync());
        var logoutResp = await LiveAppFixture.PostFormAsync(client, "/Account/Logout", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token
        });
        Assert.Equal("/", logoutResp.Headers.Location?.OriginalString);

        var afterLogout = await client.GetAsync("/Captain/MyTeam");
        Assert.Equal(HttpStatusCode.Redirect, afterLogout.StatusCode);
        Assert.Contains("/Account/Login", afterLogout.Headers.Location?.OriginalString);
    }
}
