using Microsoft.AspNetCore.Mvc;

namespace SeniorMexico.Web.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index()
    {
        return View("~/Areas/Administration/Views/Users/AdminLogin.cshtml");
    }

    public IActionResult Error() => View();
}