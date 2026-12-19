using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Paintball.Web.Controllers;

[AllowAnonymous]
public class TeamsController : Controller
{
    public IActionResult Index() => Redirect("/#teams");
}
