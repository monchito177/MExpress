using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Motorizados.Commands.AsignarPedido;
using MExpress.Application.Features.Motorizados.Commands.CambiarDisponibilidad;
using MExpress.Application.Features.Motorizados.Queries.GetMotorizadosDisponibles;

namespace MExpress.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MotorizadosController : ControllerBase
{
    private readonly IMediator _mediator;

    public MotorizadosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("disponibles")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetDisponibles(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMotorizadosDisponiblesQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPost("asignar")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AsignarPedido(
        [FromBody] AsignarPedidoCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:guid}/disponibilidad")]
    [Authorize(Roles = "Motorizado")]
    public async Task<IActionResult> CambiarDisponibilidad(
        Guid id,
        [FromBody] CambiarDisponibilidadCommand command,
        CancellationToken cancellationToken)
    {
        command.MotorizadoId = id;
        var result = await _mediator.Send(command, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}