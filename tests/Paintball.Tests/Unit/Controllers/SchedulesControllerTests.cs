using Microsoft.AspNetCore.Mvc;
using Paintball.Controllers;
using Xunit;
namespace Paintball.Tests;
public class SchedulesControllerTests
{
    [Fact] public void Index_redirects_to_schedule_section() => Assert.Equal("/#schedule", ((RedirectResult)new SchedulesController().Index()).Url);
}
