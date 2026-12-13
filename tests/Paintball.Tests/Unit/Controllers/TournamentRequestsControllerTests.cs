using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Controllers;
using Paintball.Web.Data;
using Xunit;
namespace Paintball.Tests.Unit.Controllers;
public class TournamentRequestsControllerTests
{
    [Fact] public void Create_get_returns_view_with_form_model()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var result = new TournamentRequestsController(db).Create();
        Assert.IsType<ViewResult>(result);
        Assert.NotNull(((ViewResult)result).Model);
    }
}
