using MExpress.Application;
using MExpress.Infrastructure;
using MExpress.Web.Middlewares;
using Microsoft.AspNetCore.Localization;
using Serilog;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// ── Serilog ──────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// ── Capas Clean Architecture ─────────────────────────────────
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ── MVC + Razor Views + Areas ────────────────────────────────
builder.Services.AddControllersWithViews();

// ── Cultura invariante para decimales ────────────────────────
builder.Services.Configure<RequestLocalizationOptions>(opts =>
{
    var culture = new CultureInfo("en-US");
    opts.DefaultRequestCulture = new RequestCulture(culture);
    opts.SupportedCultures     = new[] { culture };
    opts.SupportedUICultures   = new[] { culture };
});

// ── Autenticación por Cookies ────────────────────────────────
builder.Services.AddAuthentication("MExpressCookies")
    .AddCookie("MExpressCookies", options =>
    {
        options.LoginPath         = "/Auth/Login";
        options.LogoutPath        = "/Auth/Logout";
        options.AccessDeniedPath  = "/Auth/Acceso-Denegado";
        options.ExpireTimeSpan    = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name       = "MExpress.Auth";
        options.Cookie.HttpOnly   = true;
        options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAuthorization();

// ── Session ──────────────────────────────────────────────────
builder.Services.AddSession(options =>
{
    options.IdleTimeout        = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly    = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────────────────────
app.UseMiddleware<WebExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRequestLocalization();   // <── aquí, antes de UseRouting
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// ── Rutas de Areas ───────────────────────────────────────────
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// ── Ruta por defecto ─────────────────────────────────────────
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();