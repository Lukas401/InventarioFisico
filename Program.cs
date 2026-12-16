using NovoControle.Components;
using MudBlazor.Services;
using NovoControle.Data;
using Microsoft.EntityFrameworkCore;
using NovoControle.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddMudServices();

builder.Services.AddScoped<MaquinaService>();
builder.Services.AddScoped<LoginService>();

builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DetailedErrors = true;
    });

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/login";
    options.SlidingExpiration = true;
    options.Cookie.Name = "NovoControle.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


app.MapPost("/auth/login", async (
    HttpContext context,
    LoginService loginService) =>
{
    var form = await context.Request.ReadFormAsync();

    string usuario = form["usuario"].ToString();
    string senha = form["senha"].ToString();

    if (!loginService.Validar(usuario, senha))
    {
        return Results.LocalRedirect(
            $"{context.Request.PathBase}/login?erro=1");
    }

    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, usuario),
        new Claim(ClaimTypes.Role, "Administrador")
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    var principal = new ClaimsPrincipal(identity);

    await context.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal);

    return Results.LocalRedirect(
        $"{context.Request.PathBase}/cadastro");
})
.AllowAnonymous();


app.MapPost("/auth/logout", async (
    HttpContext context) =>
{
    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.LocalRedirect(
        $"{context.Request.PathBase}/login");
})
.RequireAuthorization();

app.Run();
