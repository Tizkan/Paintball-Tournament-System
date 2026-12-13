using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;
using Xunit;
namespace Paintball.Tests.Unit.Services;
public class AuthLoginTests
{
    private static (AppDbContext Db, AuthService Service) Create() { var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options); return (db, new AuthService(db, new PasswordHasher<UserAccount>())); }
    [Fact] public async Task Correct_password_succeeds() { var (_, s) = Create(); await s.RegisterAsync(new RegisterVM { FullName = "A", LoginId = "player", Password = "Password123!" }); Assert.Equal(LoginResult.Success, (await s.LoginAsync("player", "Password123!")).Result); }
    [Fact] public async Task Wrong_password_is_invalid() { var (_, s) = Create(); await s.RegisterAsync(new RegisterVM { FullName = "A", LoginId = "player", Password = "Password123!" }); Assert.Equal(LoginResult.InvalidCredentials, (await s.LoginAsync("player", "wrong")).Result); }
    [Fact] public async Task Unknown_login_is_invalid() { var (_, s) = Create(); Assert.Equal(LoginResult.InvalidCredentials, (await s.LoginAsync("missing", "wrong")).Result); }
}
