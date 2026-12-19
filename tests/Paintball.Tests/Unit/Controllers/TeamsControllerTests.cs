using Microsoft.AspNetCore.Mvc;
using Paintball.Web.Controllers;
using Xunit;
namespace Paintball.Tests.Unit.Controllers;
public class TeamsControllerTests
{
    [Fact] public void Index_redirects_to_teams_section() => Assert.Equal("/#teams", ((RedirectResult)new TeamsController().Index()).Url);
}
