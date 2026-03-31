
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Pedidos.Commands.CrearPedido;
using MExpress.Application.Features.Pedidos.Commands.CancelarPedido;
using MExpress.Application.Features.Pedidos.Queries.GetPedidoById;
using MExpress.Application.Features.Pedidos.Queries.GetPedidosByCliente;

namespace MExpress.Web.Areas.Cliente.Controllers;

[Area("Cliente")]
[Authorize(Roles = "Cliente")]
public class PedidosController : Controller
{
    private readonly IMediator _mediator;

    public PedidosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var clienteId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _mediator.Send(
            new GetPedidosByClienteQuery { ClienteId = clienteId },
            cancellationToken);

        return View(result.Data);
    }

    [HttpGet]
    public IActionResult Crear() => View(new CrearPedidoCommand());

    [HttpPost]
    public async Task<IActionResult> Crear(
        CrearPedidoCommand command,
        CancellationToken cancellationToken)
    {
        command.ClienteId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (!ModelState.IsValid)
            return View(command);

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View(command);
        }

        TempData["Success"] =
            $"Pedido creado. Tu código de tracking es: {result.Data!.CodigoTracking}";

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPedidoByIdQuery { Id = id }, cancellationToken);

        if (!result.Succeeded)
            return RedirectToAction("Index");

        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Cancelar(
        CancelarPedidoCommand command,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        TempData["Success"] = "Pedido cancelado exitosamente.";
        return RedirectToAction("Index");
    }
}
