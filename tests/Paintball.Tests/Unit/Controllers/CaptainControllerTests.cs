using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Controllers;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;

namespace Paintball.Tests.Unit.Controllers;

public class CaptainControllerTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static CaptainController CreateController(AppDbContext db, long userId)
    {
        var controller = new CaptainController(db);
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, "Captain")
        }, "TestAuth");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    [Fact]
    public async Task MyTeam_WhenCaptainHasNoTeam_ReturnsViewWithNullModel()
    {
        await using var db = CreateDbContext();
        db.Users.Add(new UserAccount { Id = 5, Email = "cap@test.local", FullName = "Cap", PasswordHash = "x", Role = Role.Captain });
        await db.SaveChangesAsync();
        var controller = CreateController(db, 5);

        var result = await controller.MyTeam();

        var viewResult = Assert.IsType<ViewResult>(result);
        var dashboard = Assert.IsType<CaptainDashboardVM>(viewResult.Model);
        Assert.NotNull(dashboard.TeamId);
        Assert.Contains("Cap", dashboard.TeamName);
    }

    [Fact]
    public async Task MyTeam_WhenCaptainHasTeam_ReturnsViewWithTeam()
    {
        await using var db = CreateDbContext();
        db.Users.Add(new UserAccount { Id = 5, Email = "cap@test.local", FullName = "Cap", PasswordHash = "x", Role = Role.Captain });
        db.Teams.Add(new Team
        {
            Id = 1,
            CaptainId = 5,
            Name = "Alpha Squad",
            Contact = "0901234567"
        });
        await db.SaveChangesAsync();

        var controller = CreateController(db, 5);

        var result = await controller.MyTeam();

        var viewResult = Assert.IsType<ViewResult>(result);
        var dashboard = Assert.IsType<CaptainDashboardVM>(viewResult.Model);
        Assert.Equal(1, dashboard.TeamId);
        Assert.Equal("Alpha Squad", dashboard.TeamName);
    }
}
