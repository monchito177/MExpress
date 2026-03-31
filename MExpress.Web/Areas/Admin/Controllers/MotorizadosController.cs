using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Motorizados.Commands.AsignarPedido;
using MExpress.Application.Features.Motorizados.Queries.GetMotorizadosDisponibles;

namespace MExpress.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class MotorizadosController : Controller
{
    private readonly IMediator _mediator;

    public MotorizadosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMotorizadosDisponiblesQuery(), cancellationToken);
        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> AsignarPedido(
        AsignarPedidoCommand command,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return RedirectToAction("Index");
    }
}