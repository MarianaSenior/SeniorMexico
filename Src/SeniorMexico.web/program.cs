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

app.MapPost("/{**path}", () => Results.Problem(
    title: "Acción pendiente",
    detail: "No se guardó ningún cambio. Esta operación se habilitará al conectar la base SQL Server.",
    statusCode: StatusCodes.Status501NotImplemented));

app.Run();