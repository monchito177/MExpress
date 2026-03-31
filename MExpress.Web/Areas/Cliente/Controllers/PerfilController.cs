using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Clientes.Commands.ActualizarCliente;
using MExpress.Application.Features.Clientes.Queries.GetClienteById;

namespace MExpress.Web.Areas.Cliente.Controllers;

[Area("Cliente")]
[Authorize(Roles = "Cliente")]
public class PerfilController : Controller
{
    private readonly IMediator _mediator;

    public PerfilController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var clienteId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _mediator.Send(
            new GetClienteByIdQuery { Id = clienteId }, cancellationToken);

        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Actualizar(
        ActualizarClienteCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (!ModelState.IsValid)
            return View("Index", command);

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View("Index", command);
        }

        TempData["Success"] = "Perfil actualizado exitosamente.";
        return RedirectToAction("Index");
    }
}