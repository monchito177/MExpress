using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Pedidos.Commands.ActualizarEstado;
using MExpress.Application.Features.Pedidos.Commands.CancelarPedido;
using MExpress.Application.Features.Pedidos.Queries.GetPedidoById;
using MExpress.Application.Features.Clientes.Queries.GetAllClientes;

namespace MExpress.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PedidosController : Controller
{
    private readonly IMediator _mediator;

    public PedidosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IActionResult Index() => View();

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
    public async Task<IActionResult> ActualizarEstado(
        ActualizarEstadoCommand command,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return RedirectToAction("Detalle", new { id = command.PedidoId });
    }

    [HttpPost]
    public async Task<IActionResult> Cancelar(
        CancelarPedidoCommand command,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return RedirectToAction("Index");
    }
}