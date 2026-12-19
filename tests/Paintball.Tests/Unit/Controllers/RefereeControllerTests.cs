using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Paintball.Web.Controllers;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.ViewModels;
using Xunit;

namespace Paintball.Tests.Unit.Controllers;

public class RefereeControllerTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static RefereeController CreateController(AppDbContext db, long userId)
    {
        var controller = new RefereeController(db, NullLogger<RefereeController>.Instance);
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, "Referee")
        }, "TestAuth");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    [Fact]
    public async Task MyMatches_WhenNoAssignedMatches_ReturnsViewWithEmptyList()
    {
        await using var db = CreateDbContext();
        var controller = CreateController(db, 20);

        var result = await controller.MyMatches();

        var viewResult = Assert.IsType<ViewResult>(result);
        var matches = Assert.IsAssignableFrom<IEnumerable<RefereeMatchVM>>(viewResult.Model);
        Assert.Empty(matches);
    }
}
