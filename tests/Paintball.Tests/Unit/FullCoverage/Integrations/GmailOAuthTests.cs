using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Integrations;

public class GmailOAuthTests
{
    [Fact]
    public void TC_148_GmailOAuthConnect_WithoutConfig_RedirectsToIndexWithError()
    {
        using var db = CreateDb();
        var ctrl = CreateGmailOAuthController(db);

        var res = Assert.IsType<RedirectToActionResult>(ctrl.Connect());
        Assert.Equal("Index", res.ActionName);
        Assert.Contains("User Secrets", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public void TC_149_GmailOAuthConnect_WithConfig_SetsStateCookieAndRedirectsToGoogle()
    {
        using var db = CreateDb();
        var cfg = new Dictionary<string, string?>
        {
            ["GoogleOAuth:ClientId"] = "client-id",
            ["GoogleOAuth:ClientSecret"] = "client-secret",
            ["GoogleOAuth:RedirectUri"] = "https://localhost:7188/GmailOAuth/Callback"
        };
        var ctrl = CreateGmailOAuthController(db, cfg);

        var res = Assert.IsType<RedirectResult>(ctrl.Connect());
        Assert.StartsWith("https://accounts.google.com/o/oauth2/v2/auth?", res.Url);
        Assert.Contains("__PaintballGoogleOAuthState=", ctrl.Response.Headers.SetCookie.ToString());
    }

    [Fact]
    public async Task TC_150_GmailOAuthCallback_InvalidOrMissingState_ReturnsBadRequest()
    {
        await using var db = CreateDb();
        var ctrl = CreateGmailOAuthController(db);

        var res = await ctrl.Callback("fake_code", "fake_state", null);
        Assert.IsType<BadRequestObjectResult>(res);
    }

    [Fact]
    public async Task TC_151_GmailOAuthCallback_AccessDeniedError_RedirectsWithError()
    {
        await using var db = CreateDb();
        var ctx = CreateHttpContext(1, "Admin", "Admin");
        ctx.Request.Headers["Cookie"] = "__PaintballGoogleOAuthState=VALIDSTATE123";
        var ctrl = CreateGmailOAuthController(db, ctx: ctx);

        var res = Assert.IsType<RedirectToActionResult>(await ctrl.Callback(null, "VALIDSTATE123", "access_denied"));
        Assert.Equal("Index", res.ActionName);
        Assert.Contains("hủy kết nối", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_152_GmailOAuthDisconnect_Idempotent()
    {
        await using var db = CreateDb();
        db.GmailIntegrations.Add(new GmailIntegration { Id = 1, SenderEmail = "a@gmail.com", ProtectedRefreshToken = "tok" });
        await db.SaveChangesAsync();

        var ctrl = CreateGmailOAuthController(db);
        await ctrl.Disconnect();
        Assert.Empty(db.GmailIntegrations);
        await ctrl.Disconnect();
        Assert.Empty(db.GmailIntegrations);
    }

}
