using MediatR;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Tracking.Commands.ActualizarUbicacion;
using MExpress.Application.Features.Tracking.Queries.GetTrackingByPedido;
using Microsoft.AspNetCore.Authorization;

namespace MExpress.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrackingController : ControllerBase
{
    private readonly IMediator _mediator;

    public TrackingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Público — cualquier persona puede rastrear con el código
    [HttpGet("{codigoTracking}")]
    public async Task<IActionResult> GetTracking(
        string codigoTracking,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetTrackingByPedidoQuery { CodigoTracking = codigoTracking },
            cancellationToken);
        return result.Succeeded ? Ok(result) : NotFound(result);
    }

    // Solo motorizado puede actualizar ubicación
    [HttpPost("ubicacion")]
    [Authorize(Roles = "Motorizado")]
    public async Task<IActionResult> ActualizarUbicacion(
        [FromBody] ActualizarUbicacionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}