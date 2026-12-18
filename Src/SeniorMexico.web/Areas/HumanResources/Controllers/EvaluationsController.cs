using Microsoft.AspNetCore.Mvc;

namespace SeniorMexico.Web.Areas.HumanResources.Controllers;

[Area("HumanResources")]
public sealed class EvaluationsController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Review() => View();

    public IActionResult Admin() =>
        View("~/Areas/HumanResources/Views/HRAdmiVista.cshtml");
}