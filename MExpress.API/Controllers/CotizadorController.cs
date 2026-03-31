using MediatR;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Cotizador.Queries.CotizadorEnvio;

namespace MExpress.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CotizadorController : ControllerBase
{
    private readonly IMediator _mediator;

    public CotizadorController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Cotizar(
        [FromQuery] CotizarEnvioQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}