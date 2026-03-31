
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Auth.Commands.Login;
using MExpress.Application.Features.Clientes.Commands.RegistrarCliente;

namespace MExpress.Web.Controllers;

public class AuthController : Controller
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        command.TipoUsuario = "Cliente";

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View(command);
        }

        // Crear claims para la cookie
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.Data!.UserId.ToString()),
            new(ClaimTypes.Email,          result.Data.Email),
            new(ClaimTypes.Name,           result.Data.NombreCompleto),
            new(ClaimTypes.Role,           result.Data.Rol),
            new("Token",                   result.Data.Token)
        };

        var identity  = new ClaimsIdentity(claims, "MExpressCookies");
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync("MExpressCookies", principal);

        return result.Data.Rol == "Admin"
            ? RedirectToAction("Index", "Home", new { area = "Admin" })
            : RedirectToAction("Index", "Home", new { area = "Cliente" });
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("MExpressCookies");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Registro() => View(new RegistrarClienteCommand());

    [HttpPost]
    public async Task<IActionResult> Registro(
        RegistrarClienteCommand command,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(command);

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View(command);
        }

        TempData["Success"] = "Cuenta creada exitosamente. Ingresa con tus credenciales.";
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccesoDenegado() => View();
}