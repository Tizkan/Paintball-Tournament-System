using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Account;

[Collection(LiveAppCollection.Name)]
public class RegisterAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_13_RegisterValidCaptain_RedirectsToLogin()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        var loginResp = await app.LoginAsync(client, loginId, password);
        Assert.Equal("/Captain/MyTeam", loginResp.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Auto_14_RegisterDuplicateLoginIdCaseInsensitive_Rejected()
    {
        using var client = app.CreateClient();
        var (loginId, _, password) = await app.RegisterUniqueCaptainAsync(client);
        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Account/Register")).Content.ReadAsStringAsync());

        var resp = await LiveAppFixture.PostFormAsync(client, "/Account/Register", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["FullName"] = "Dup Login",
            ["LoginId"] = loginId.ToUpperInvariant(),
            ["Email"] = $"other_{Guid.NewGuid():N}@paintball.test",
            ["PhoneNumber"] = "0901234568",
            ["Password"] = password,
            ["ConfirmPassword"] = password
        });
        Assert.Contains("Tên tài khoản này đã được sử dụng", await LiveAppFixture.ReadDecodedHtmlAsync(resp));
    }

    [Fact]
    public async Task Auto_15_RegisterDuplicateEmailCaseInsensitive_Rejected()
    {
        using var client = app.CreateClient();
        var (_, email, password) = await app.RegisterUniqueCaptainAsync(client);
        var token = LiveAppFixture.ExtractAntiForgeryToken(await (await client.GetAsync("/Account/Register")).Content.ReadAsStringAsync());

        var resp = await LiveAppFixture.PostFormAsync(client, "/Account/Register", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["FullName"] = "Dup Email",
            ["LoginId"] = $"uniq_{Guid.NewGuid():N}"[..16],
            ["Email"] = email.ToUpperInvariant(),
            ["PhoneNumber"] = "0901234569",
            ["Password"] = password,
            ["ConfirmPassword"] = password
        });
        Assert.Contains("Email này đã được đăng ký", await LiveAppFixture.ReadDecodedHtmlAsync(resp));
    }
}
