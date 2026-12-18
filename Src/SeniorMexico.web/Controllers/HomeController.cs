using Microsoft.AspNetCore.Mvc;

namespace SeniorMexico.Web.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction(
            "Index",
            "Evaluations",
            new { area = "HumanResources" });
    }

    public IActionResult Error() => View();
}