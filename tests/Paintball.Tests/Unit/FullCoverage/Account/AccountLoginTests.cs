using System.Reflection;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Controllers;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Account;

public class AccountLoginTests
{
    [Fact]
    public async Task TC_001_AdminLogin_RedirectsToAdmin()
    {
        await using var db = CreateDb();
        SeedUser(db, "admin", "Admin@123", Role.Admin);
        var auth = new StubAuthenticationService();
        var ctrl = CreateAccountController(db, authSvc: auth);

        var res = await ctrl.Login(new LoginVM { LoginId = "admin", Password = "Admin@123" });
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("Admin", redir.ControllerName);
        Assert.Equal("Index", redir.ActionName);
        Assert.Equal(1, auth.SignInCount);
    }

    [Fact]
    public async Task TC_002_OrganizerLogin_RedirectsToOrganizer()
    {
        await using var db = CreateDb();
        SeedUser(db, "org1", "OrgPass@123", Role.Organizer);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "org1", Password = "OrgPass@123" });
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("Organizer", redir.ControllerName);
        Assert.Equal("Index", redir.ActionName);
    }

    [Fact]
    public async Task TC_003_RefereeLogin_RedirectsToRefereeMyMatches()
    {
        await using var db = CreateDb();
        SeedUser(db, "ref1", "RefPass@123", Role.Referee);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "ref1", Password = "RefPass@123" });
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("Referee", redir.ControllerName);
        Assert.Equal("MyMatches", redir.ActionName);
    }

    [Fact]
    public async Task TC_004_CaptainLogin_RedirectsToCaptainMyTeam()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap1", "CapPass@123", Role.Captain);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "cap1", Password = "CapPass@123" });
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("Captain", redir.ControllerName);
        Assert.Equal("MyTeam", redir.ActionName);
    }

    [Fact]
    public async Task TC_005_Login_LocalReturnUrl_Honored()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap1", "CapPass@123", Role.Captain);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "cap1", Password = "CapPass@123", ReturnUrl = "/Captain/Tournaments" });
        var redir = Assert.IsType<RedirectResult>(res);
        Assert.Equal("/Captain/Tournaments", redir.Url);
    }

    [Fact]
    public async Task TC_006_Login_ExternalReturnUrl_BlockedAgainstOpenRedirect()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap1", "CapPass@123", Role.Captain);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "cap1", Password = "CapPass@123", ReturnUrl = "https://evil.example.com" });
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("Captain", redir.ControllerName);
    }

    [Fact]
    public async Task TC_007_Login_NonExistentUser_RejectedWithGenericMessage()
    {
        await using var db = CreateDb();
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "not_exist_999", Password = "SomePass123!" });
        Assert.IsType<ViewResult>(res);
        Assert.Contains(ctrl.ModelState[""]!.Errors, e => e.ErrorMessage.Contains("không chính xác"));
    }

    [Fact]
    public async Task TC_008_Login_WrongPassword_IncrementsFailedCount()
    {
        await using var db = CreateDb();
        var u = SeedUser(db, "cap1", "CapPass@123", Role.Captain);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "cap1", Password = "WrongPassword!" });
        Assert.IsType<ViewResult>(res);
        Assert.Equal(1, (await db.Users.FindAsync(u.Id))!.FailedLoginCount);
    }

    [Fact]
    public async Task TC_009_Login_EmptyFields_FailsModelValidation()
    {
        await using var db = CreateDb();
        var ctrl = CreateAccountController(db);
        var vm = new LoginVM { LoginId = "", Password = "" };
        ValidateModel(ctrl, vm);

        var res = await ctrl.Login(vm);
        Assert.IsType<ViewResult>(res);
        Assert.False(ctrl.ModelState.IsValid);
    }

    [Fact]
    public async Task TC_010_Login_CaseInsensitiveAndTrimmedLoginId_Succeeds()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap1", "CapPass@123", Role.Captain);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "  CAP1  ", Password = "CapPass@123" });
        Assert.IsType<RedirectToActionResult>(res);
    }

    [Fact]
    public async Task TC_011_Login_PasswordWithSpaces_Rejected()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap1", "CapPass@123", Role.Captain);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "cap1", Password = " CapPass@123 " });
        Assert.IsType<ViewResult>(res);
    }

    [Fact]
    public async Task TC_012_Login_SqlInjectionPayload_RejectedSafely()
    {
        await using var db = CreateDb();
        SeedUser(db, "admin", "Admin@123", Role.Admin);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "' OR '1'='1", Password = "' OR '1'='1" });
        Assert.IsType<ViewResult>(res);
        Assert.Contains(ctrl.ModelState[""]!.Errors, e => e.ErrorMessage.Contains("không chính xác"));
    }

    [Fact]
    public async Task TC_013_Login_FiveFailedAttempts_TemporarilyLocksAccount()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap1", "CapPass@123", Role.Captain);
        var ctrl = CreateAccountController(db);

        for (var i = 0; i < 5; i++)
        {
            ctrl.ModelState.Clear();
            await ctrl.Login(new LoginVM { LoginId = "cap1", Password = "Wrong!" });
        }

        ctrl.ModelState.Clear();
        var res = await ctrl.Login(new LoginVM { LoginId = "cap1", Password = "CapPass@123" });
        Assert.IsType<ViewResult>(res);
        Assert.Contains(ctrl.ModelState[""]!.Errors, e => e.ErrorMessage.Contains("khóa tạm thời"));
    }

    [Fact]
    public async Task TC_014_Login_SuccessBeforeThreshold_ResetsFailedLoginCount()
    {
        await using var db = CreateDb();
        var u = SeedUser(db, "cap1", "CapPass@123", Role.Captain);
        u.FailedLoginCount = 4;
        await db.SaveChangesAsync();

        var ctrl = CreateAccountController(db);
        var res = await ctrl.Login(new LoginVM { LoginId = "cap1", Password = "CapPass@123" });
        Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal(0, (await db.Users.FindAsync(u.Id))!.FailedLoginCount);
    }

    [Fact]
    public async Task TC_015_Login_PermanentlyLockedAccount_Rejected()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap1", "CapPass@123", Role.Captain, status: AccountStatus.Locked);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "cap1", Password = "CapPass@123" });
        Assert.IsType<ViewResult>(res);
        Assert.Contains(ctrl.ModelState[""]!.Errors, e => e.ErrorMessage.Contains("đã bị khóa"));
    }

    [Fact]
    public async Task TC_016_Login_MustChangePassword_RedirectsToChangePassword()
    {
        await using var db = CreateDb();
        SeedUser(db, "org_new", "TempPass@123", Role.Organizer, mustChangePassword: true);
        var ctrl = CreateAccountController(db);

        var res = await ctrl.Login(new LoginVM { LoginId = "org_new", Password = "TempPass@123" });
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("ChangePassword", redir.ActionName);
    }

}
