using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Paintball.Web.Controllers;

[AllowAnonymous]
public class PublicController : Controller
{
    public IActionResult Index() => Redirect("/#tournaments");

    public IActionResult Standings() => Redirect("/#standings");
}
