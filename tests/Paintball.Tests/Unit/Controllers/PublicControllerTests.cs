using Microsoft.AspNetCore.Mvc;
using Paintball.Web.Controllers;
using Xunit;
namespace Paintball.Tests.Unit.Controllers;
public class PublicControllerTests
{
    [Fact] public void Index_redirects_to_tournaments_section() => Assert.Equal("/#tournaments", ((RedirectResult)new PublicController().Index()).Url);
    [Fact] public void Standings_redirects_to_standings_section() => Assert.Equal("/#standings", ((RedirectResult)new PublicController().Standings()).Url);
}
