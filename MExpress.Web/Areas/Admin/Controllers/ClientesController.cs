using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Clientes.Queries.GetAllClientes;
using MExpress.Application.Features.Clientes.Queries.GetClienteById;

namespace MExpress.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ClientesController : Controller
{
    private readonly IMediator _mediator;

    public ClientesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllClientesQuery(), cancellationToken);
        return View(result.Data);
    }

    public async Task<IActionResult> Detalle(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetClienteByIdQuery { Id = id }, cancellationToken);

        if (!result.Succeeded)
            return RedirectToAction("Index");

        return View(result.Data);
    }
}