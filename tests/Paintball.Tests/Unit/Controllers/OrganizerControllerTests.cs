using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Controllers;
using Paintball.Web.Data;
using Xunit;

namespace Paintball.Tests.Unit.Controllers;

public class OrganizerControllerTests
{
    private static OrganizerController Controller()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        return new OrganizerController(db);
    }

    [Fact] public void UpdateCourt_is_forbidden_placeholder() => Assert.IsType<ForbidResult>(Controller().UpdateCourt());
    [Fact] public void SaveScore_is_forbidden_placeholder() => Assert.IsType<ForbidResult>(Controller().SaveScore(1, 2, 1));
}
