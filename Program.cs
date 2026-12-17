using Microsoft.EntityFrameworkCore;
using myapp.Data;
using SeniorApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// Servicios
// ----------------------
builder.Services.AddScoped<SeniorApp.Data.EquipmentRepository>();

builder.Services.AddRazorPages(options =>
{
    options.RootDirectory = "/Components/Pages";
});

builder.Services.AddServerSideBlazor();
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MyAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<EmailSender>();

builder.Services.AddSingleton<EmployeeService>();
builder.Services.AddSingleton<DepartmentsService>();
builder.Services.AddScoped<MaterialService>();

// ----------------------
// Sesión
// ----------------------
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ----------------------
// Autenticación con expiración corta
// ----------------------
builder.Services.AddAuthentication("AppScheme")
    .AddCookie("AppScheme", options =>
    {
        options.LoginPath = "/Account/Login";   
        options.LogoutPath = "/Account/Logout"; 
        options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
        options.SlidingExpiration = false;
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;

        // Evita mantener sesiones "fantasma" con cookies antiguas o inválidas
        options.Events.OnValidatePrincipal = context =>
        {
            var roleClaim = context.Principal?.Claims
                .FirstOrDefault(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            // Si no hay rol o el principal es inválido, rechaza la cookie
            if (string.IsNullOrEmpty(roleClaim))
            {
                context.RejectPrincipal();
            }

            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ----------------------
// Middleware
// ----------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// ----------------------
// Rutas MVC personalizadas (antes del fallback Blazor)
// ----------------------
app.MapControllerRoute(
    name: "FATracker",
    pattern: "FATracker",
    defaults: new { controller = "FATracker", action = "Requests" });

app.MapControllerRoute(
    name: "Approbals",
    pattern: "Approbals",
    defaults: new { controller = "Overtime", action = "Requests" });

app.MapControllerRoute(
    name: "Equipment",
    pattern: "Equipment",
    defaults: new { controller = "Equipment" });

app.MapControllerRoute(
    name: "Operation",
    pattern: "Operation",
    defaults: new { controller = "Operation", action = "MyTickets" });

app.MapControllerRoute(
    name: "QR",
    pattern: "QR",
    defaults: new { controller = "QR", action = "GenerateQRPage" });

app.MapControllerRoute(
    name: "PendingAssignments",
    pattern: "PendingAssignments",
    defaults: new { controller = "Ticket", action = "PendingAssignments" });

app.MapControllerRoute(
    name: "WorkshopView",
    pattern: "WorkshopView",
    defaults: new { controller = "Ticket", action = "WorkshopView" });

app.MapControllerRoute(
    name: "AllTickets",
    pattern: "AllTickets",
    defaults: new { controller = "Ticket", action = "All" });

app.MapControllerRoute(
    name: "Ticket",
    pattern: "Ticket",
    defaults: new { controller = "Ticket", action = "SearchOperator" });

app.MapControllerRoute(
    name: "Ductos",
    pattern: "Ductos",
    defaults: new { controller = "Ductos", action = "Index" });

app.MapControllerRoute(
    name: "Label",
    pattern: "Label",
    defaults: new { controller = "Label", action = "Search" });

app.MapControllerRoute(
    name: "Materials",
    pattern: "Materials",
    defaults: new { controller = "Materials", action = "Index" });

// Rutas de login y default
app.MapControllerRoute(
    name: "Login",
    pattern: "Login",
    defaults: new { controller = "Account", action = "Login" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ----------------------
// Rutas Razor y Blazor
// ----------------------
app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
