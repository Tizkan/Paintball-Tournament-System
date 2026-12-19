using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Controllers;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Services;
using Xunit;
namespace Paintball.Tests.Unit.Controllers;
public class AccountControllerTests
{
    private static AccountController Controller()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var controller = new AccountController(new AuthService(db, new PasswordHasher<UserAccount>()), db, new PasswordHasher<UserAccount>());
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return controller;
    }
    [Fact] public void Login_get_preserves_return_url() { var result = (ViewResult)Controller().Login("/admin"); Assert.Equal("/admin", ((Paintball.Web.Models.ViewModels.LoginVM)result.Model!).ReturnUrl); }
    [Fact] public void Register_get_returns_view() => Assert.IsType<ViewResult>(Controller().Register());
    [Fact] public void Access_denied_returns_view() => Assert.IsType<ViewResult>(Controller().AccessDenied());
}
