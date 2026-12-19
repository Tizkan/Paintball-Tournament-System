using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Paintball.Controllers;

[AllowAnonymous]
public class SchedulesController : Controller
{
    public IActionResult Index() => Redirect("/#schedule");
}
