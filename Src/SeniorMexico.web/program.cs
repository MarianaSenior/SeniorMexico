var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "workshop-view",
    pattern: "WorkshopView",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Maintenance/TallerView.html" });

app.MapControllerRoute(
    name: "pending-assignments",
    pattern: "PendingAssignments",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Maintenance/PendingAssignments.html" });

app.MapControllerRoute(
    name: "equipment",
    pattern: "Equipment",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Maintenance/Equipoments.html" });

app.MapControllerRoute(
    name: "technicians",
    pattern: "Technician",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Maintenance/GestiondeTecnicos.html" });

app.MapControllerRoute(
    name: "tickets",
    pattern: "Ticket",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Maintenance/Tickets.html" });

app.MapControllerRoute(
    name: "qr",
    pattern: "QR",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Maintenance/QRS.html" });

app.MapControllerRoute(
    name: "operation",
    pattern: "Operation",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Maintenance/Operations.html" });

app.MapControllerRoute(
    name: "human-resources",
    pattern: "HR",
    defaults: new { area = "HumanResources", controller = "Evaluations", action = "Index" });

app.MapControllerRoute(
    name: "overtime-approvals",
    pattern: "Approbals",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Extratime_Taxi/Approbals.html" });

app.MapControllerRoute(
    name: "warehouse-materials",
    pattern: "warehouse/materials",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/WareHouse/AppMRO.html" });

app.MapControllerRoute(
    name: "warehouse-ducts",
    pattern: "warehouse/ductos",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Others/Ducts.html" });

app.MapControllerRoute(
    name: "warehouse-label-search",
    pattern: "warehouse/label/search",
    defaults: new { controller = "LegacyPages", action = "Render", viewPath = "Admi/Others/Labels.html" });

app.MapControllerRoute(
    name: "account-login",
    pattern: "Account/Login",
    defaults: new { controller = "LegacyPages", action = "Login" });

app.MapControllerRoute(
    name: "login",
    pattern: "Login",
    defaults: new { controller = "LegacyPages", action = "Login" });

app.MapControllerRoute(
    name: "account-register",
    pattern: "Account/Register",
    defaults: new { controller = "LegacyPages", action = "Register" });

app.MapControllerRoute(
    name: "fai-report",
    pattern: "FATracker/ViewReport/{id?}",
    defaults: new { controller = "LegacyPages", action = "FaiReport" });

app.MapControllerRoute(
    name: "fai-tracker",
    pattern: "FATracker",
    defaults: new { controller = "LegacyPages", action = "FaiTracker" });

app.MapControllerRoute(
    name: "inventory-entries",
    pattern: "warehouse/materials/entries",
    defaults: new { controller = "LegacyPages", action = "InventoryEntries" });

app.MapControllerRoute(
    name: "inventory-exits",
    pattern: "warehouse/materials/exits",
    defaults: new { controller = "LegacyPages", action = "InventoryExits" });

app.MapControllerRoute(
    name: "legacy-pages",
    pattern: "Frontend/Pages/{**viewPath}",
    defaults: new { controller = "LegacyPages", action = "Render" });

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapGet("/favicon.ico", () => Results.File(
    Path.Combine(app.Environment.WebRootPath, "images", "user-192.png"),
    "image/png"));

app.MapPost("/{**path}", () => Results.Problem(
    title: "Acción pendiente",
    detail: "No se guardó ningún cambio. Esta operación se habilitará al conectar la base SQL Server.",
    statusCode: StatusCodes.Status501NotImplemented));

app.Run();