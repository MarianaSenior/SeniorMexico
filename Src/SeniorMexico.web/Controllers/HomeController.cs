using Microsoft.AspNetCore.Mvc;

namespace SeniorMexico.Web.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index()
    {
        return Redirect("/Login");
    }

    public IActionResult Error() => View();
}