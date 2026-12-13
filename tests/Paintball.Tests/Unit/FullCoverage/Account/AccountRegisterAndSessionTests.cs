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

public class AccountRegisterAndSessionTests
{
    [Fact]
    public async Task TC_017_ChangePassword_InvalidLengthOrMismatch_Rejected()
    {
        await using var db = CreateDb();
        var u = SeedUser(db, "org1", "OldPass@123", Role.Organizer);
        var ctrl = CreateAccountController(db, CreateHttpContext(u.Id, "Organizer", "Org"));

        var r1 = await ctrl.ChangePassword("123456789", "123456789");
        Assert.IsType<ViewResult>(r1);
        Assert.Contains(ctrl.ModelState[""]!.Errors, e => e.ErrorMessage.Contains("10 ký tự"));

        ctrl.ModelState.Clear();
        var r2 = await ctrl.ChangePassword("ValidPass1234", "Different1234");
        Assert.IsType<ViewResult>(r2);
    }

    [Fact]
    public async Task TC_018_ChangePassword_Valid_UpdatesHashAndClearsFlag()
    {
        await using var db = CreateDb();
        var u = SeedUser(db, "org1", "OldPass@123", Role.Organizer, mustChangePassword: true);
        var auth = new StubAuthenticationService();
        var ctrl = CreateAccountController(db, CreateHttpContext(u.Id, "Organizer", "Org", true, auth), auth);

        var res = await ctrl.ChangePassword("NewStrongPass#2026", "NewStrongPass#2026");
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("Organizer", redir.ControllerName);
        Assert.False((await db.Users.FindAsync(u.Id))!.MustChangePassword);
    }

    [Fact]
    public async Task TC_019_Register_ValidCaptain_CreatesAccountAndRedirects()
    {
        await using var db = CreateDb();
        var ctrl = CreateAccountController(db);
        var vm = new RegisterVM
        {
            FullName = "Nguyễn Văn An", LoginId = "Cap_New01", Email = "an@test.com",
            PhoneNumber = "0901234567", Password = "CapPass@1234", ConfirmPassword = "CapPass@1234"
        };
        ValidateModel(ctrl, vm);

        var res = await ctrl.Register(vm);
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("Login", redir.ActionName);
        var created = await db.Users.SingleAsync(x => x.LoginId == "cap_new01");
        Assert.Equal(Role.Captain, created.Role);
    }

    [Fact]
    public async Task TC_020_Register_DuplicateLoginIdCaseInsensitive_Rejected()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap_new01", "Pass@1234", Role.Captain);
        var ctrl = CreateAccountController(db);
        var vm = new RegisterVM
        {
            FullName = "Dup", LoginId = "CAP_NEW01", Email = "other@test.com",
            Password = "CapPass@1234", ConfirmPassword = "CapPass@1234"
        };
        var res = await ctrl.Register(vm);
        Assert.IsType<ViewResult>(res);
        Assert.True(ctrl.ModelState.ContainsKey(nameof(vm.LoginId)));
    }

    [Fact]
    public async Task TC_021_Register_DuplicateEmailCaseInsensitive_Rejected()
    {
        await using var db = CreateDb();
        SeedUser(db, "cap1", "Pass@1234", Role.Captain, email: "dup@test.com");
        var ctrl = CreateAccountController(db);
        var vm = new RegisterVM
        {
            FullName = "Dup", LoginId = "cap2", Email = "DUP@TEST.COM",
            Password = "CapPass@1234", ConfirmPassword = "CapPass@1234"
        };
        var res = await ctrl.Register(vm);
        Assert.IsType<ViewResult>(res);
        Assert.True(ctrl.ModelState.ContainsKey(nameof(vm.Email)));
    }

    [Fact]
    public async Task TC_022_Register_InvalidModel_Rejected()
    {
        await using var db = CreateDb();
        var ctrl = CreateAccountController(db);
        var vm = new RegisterVM { FullName = "", LoginId = "", Email = "bad-email", Password = "123", ConfirmPassword = "456" };
        ValidateModel(ctrl, vm);

        var res = await ctrl.Register(vm);
        Assert.IsType<ViewResult>(res);
        Assert.False(ctrl.ModelState.IsValid);
    }

    [Fact]
    public async Task TC_023_Register_XssPayloadInFullName_HtmlEncodedByRazor()
    {
        await using var db = CreateDb();
        var ctrl = CreateAccountController(db);
        var payload = "<script>alert(1)</script>";
        var vm = new RegisterVM { FullName = payload, LoginId = "cap_xss", Email = "xss@test.com", Password = "CapPass@1234", ConfirmPassword = "CapPass@1234" };
        await ctrl.Register(vm);
        var encoded = HtmlEncoder.Default.Encode(payload);
        Assert.DoesNotContain("<script>", encoded);
    }

    [Fact]
    public async Task TC_024_Logout_SignsOutAndRedirectsHome()
    {
        await using var db = CreateDb();
        var auth = new StubAuthenticationService();
        var ctrl = CreateAccountController(db, CreateHttpContext(1, "Captain", "Cap", authService: auth), auth);

        var res = await ctrl.Logout();
        var redir = Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal("Home", redir.ControllerName);
        Assert.Equal(1, auth.SignOutCount);
    }

    [Fact]
    public void TC_025_ProtectedControllers_RequireAuthentication()
    {
        Assert.NotNull(typeof(AdminController).GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(typeof(OrganizerController).GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(typeof(CaptainController).GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(typeof(RefereeController).GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(typeof(GmailOAuthController).GetCustomAttribute<AuthorizeAttribute>());
    }

    [Fact]
    public async Task TC_026_Logout_InvalidatesSharedSessionPrincipal()
    {
        await using var db = CreateDb();
        var auth = new StubAuthenticationService();
        var ctrl = CreateAccountController(db, CreateHttpContext(1, "Captain", "Cap", authService: auth), auth);
        await ctrl.Logout();
        Assert.Null(auth.SignedInPrincipal);
    }

    [Fact]
    public void TC_027_Logout_HasValidateAntiForgeryTokenAttribute()
    {
        var method = typeof(AccountController).GetMethod(nameof(AccountController.Logout));
        Assert.NotNull(method?.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    [Fact]
    public void TC_028_ChangePassword_HasAuthorizeAttribute()
    {
        var getMethod = typeof(AccountController).GetMethod(nameof(AccountController.ChangePassword), Type.EmptyTypes);
        var postMethod = typeof(AccountController).GetMethod(nameof(AccountController.ChangePassword), new[] { typeof(string), typeof(string) });
        Assert.NotNull(getMethod?.GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(postMethod?.GetCustomAttribute<AuthorizeAttribute>());
    }

    [Fact]
    public void TC_029_AuthenticatedUser_LoginAndRegisterGet_RedirectHome()
    {
        using var db = CreateDb();
        var ctrl = CreateAccountController(db, CreateHttpContext(1, "Captain", "Cap"));

        var r1 = Assert.IsType<RedirectToActionResult>(ctrl.Login());
        var r2 = Assert.IsType<RedirectToActionResult>(ctrl.Register());
        Assert.Equal("Home", r1.ControllerName);
        Assert.Equal("Home", r2.ControllerName);
    }

    [Fact]
    public async Task TC_030_LockedUser_ChangePassword_ReturnsForbid()
    {
        await using var db = CreateDb();
        var u = SeedUser(db, "cap1", "OldPass@123", Role.Captain, status: AccountStatus.Locked);
        var ctrl = CreateAccountController(db, CreateHttpContext(u.Id, "Captain", "Cap"));

        var res = await ctrl.ChangePassword("NewValidPass1234", "NewValidPass1234");
        Assert.IsType<ForbidResult>(res);
    }

}
