using Microsoft.AspNetCore.Mvc;

namespace SeniorMexico.Web.Controllers;

public sealed class LegacyPagesController : Controller
{
    private static readonly IReadOnlyDictionary<string, string> ViewPaths =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Login.html"] = "~/Views/Account/Login.cshtml",
            ["loginN.html"] = "~/Views/Account/Login.cshtml",
            ["UserLogin.html"] = "~/Views/Account/UserLogin.cshtml",
            ["Users/UsersLogin.html"] = "~/Areas/Administration/Views/UsersLogin.cshtml",
            ["Admi/AdminLogin.html"] = "~/Areas/Administration/Views/Users/AdminLogin.cshtml",
            ["Admi/RegistrarUsuario.html"] = "~/Areas/Administration/Views/Users/RegistrarUsuario.cshtml",

            ["Admi/Extratime_Taxi/Approbals.html"] = "~/Areas/OvertimeTaxi/Views/Approbals.cshtml",
            ["Admi/Extratime_Taxi/DetallesSolHEAERO.html"] = "~/Areas/OvertimeTaxi/Views/DetallesSolHEAERO.cshtml",
            ["Admi/Extratime_Taxi/DetallesSolHECNC.html"] = "~/Areas/OvertimeTaxi/Views/DetallesSolHECNC.cshtml",
            ["Admi/Extratime_Taxi/DetallesSolINSULACION.html"] = "~/Areas/OvertimeTaxi/Views/DetallesSolINSULACION.cshtml",
            ["Admi/Extratime_Taxi/NuevaSolicitud.html"] = "~/Areas/OvertimeTaxi/Views/NuevaSolicitud.cshtml",

            ["Admi/FAI/AgregarNReporte.html"] = "~/Areas/FaiTracker/Views/AgregarNReporte.cshtml",
            ["Admi/FAI/FaiTracker.html"] = "~/Areas/FaiTracker/Views/FaiTracker.cshtml",
            ["Admi/FAI/VerReportes.html"] = "~/Areas/FaiTracker/Views/VerReportes.cshtml",
            ["Admi/FAI/VerResumen.html"] = "~/Areas/FaiTracker/Views/VerResumen.cshtml",
            ["Admi/FAI/vistaVerreportes.html"] = "~/Areas/FaiTracker/Views/vistaVerreportes.cshtml",

            ["Admi/HR/HREvaluaciones.html"] = "~/Areas/HumanResources/Views/Evaluations/Index.cshtml",
            ["Admi/HR/HREvaMod/EvaluacionModAdm.html"] = "~/Areas/HumanResources/Views/Evaluations/Review.cshtml",
            ["Admi/HR/HREvaMod/HRAdmiVista.html"] = "~/Areas/HumanResources/Views/Evaluations/Admin.cshtml",

            ["Admi/Maintenance/ELAddnewEqui.html"] = "~/Areas/Maintenance/Views/Equipment/ELAddnewEqui.cshtml",
            ["Admi/Maintenance/Equipoments.html"] = "~/Areas/Maintenance/Views/Equipment/Equipoments.cshtml",
            ["Admi/Maintenance/ELExportToExcel.html"] = "~/Areas/Maintenance/Views/Equipment/ExportPending.cshtml",
            ["Admi/Maintenance/GeneOrdenTP.html"] = "~/Areas/Maintenance/Views/WorkOrders/GeneOrdenTP.cshtml",
            ["Admi/Maintenance/GestiondeTecnicos.html"] = "~/Areas/Maintenance/Views/Technicians/GestiondeTecnicos.cshtml",
            ["Admi/Maintenance/HRAgregarTecnico.html"] = "~/Areas/Maintenance/Views/Technicians/HRAgregarTecnico.cshtml",
            ["Admi/Maintenance/Operations.html"] = "~/Areas/Operations/Views/Operations.cshtml",
            ["Admi/Maintenance/PACrearTicket.html"] = "~/Areas/Maintenance/Views/Tickets/PACrearTicket.cshtml",
            ["Admi/Maintenance/PendingAssignments.html"] = "~/Areas/Maintenance/Views/Tickets/PendingAssignments.cshtml",
            ["Admi/Maintenance/QRS.html"] = "~/Areas/Maintenance/Views/Qr/QRS.cshtml",
            ["Admi/Maintenance/QRgener.html"] = "~/Areas/Maintenance/Views/Qr/QRgener.cshtml",
            ["Admi/Maintenance/TallerView.html"] = "~/Areas/Maintenance/Views/Tickets/TallerView.cshtml",
            ["Admi/Maintenance/Tickets.html"] = "~/Areas/Maintenance/Views/Tickets/Tickets.cshtml",
            ["Admi/Maintenance/TicketsCerrEqui.html"] = "~/Areas/Maintenance/Views/Tickets/TicketsCerrEqui.cshtml",

            ["Admi/Others/Ducts.html"] = "~/Areas/Operations/Views/Ducts/Index.cshtml",
            ["Admi/Others/Labels.html"] = "~/Areas/Operations/Views/Labels/Index.cshtml",
            ["Admi/WareHouse/AppMRO.html"] = "~/Areas/Inventory/Views/AppMRO.cshtml"
        };

    [HttpGet]
    public IActionResult Render(string? viewPath)
    {
        var key = viewPath?.Replace('\\', '/').TrimStart('/');
        if (key is null || !ViewPaths.TryGetValue(key, out var razorView))
        {
            return NotFound();
        }

        return View(razorView);
    }

    [HttpGet]
    public IActionResult Login() =>
        View("~/Views/Account/Login.cshtml");

    [HttpGet]
    public IActionResult Register() =>
        View("~/Areas/Administration/Views/Users/RegistrarUsuario.cshtml");

    [HttpGet]
    public IActionResult FaiTracker() =>
        View("~/Areas/FaiTracker/Views/FaiTracker.cshtml");

    [HttpGet]
    public IActionResult FaiReport(int? id) =>
        View("~/Areas/FaiTracker/Views/vistaVerreportes.cshtml");

    [HttpGet]
    public IActionResult InventoryEntries() =>
        View("~/Areas/Inventory/Views/Materials/Entries.cshtml");

    [HttpGet]
    public IActionResult InventoryExits() =>
        View("~/Areas/Inventory/Views/Materials/Exits.cshtml");
}
