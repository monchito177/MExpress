using MediatR;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Tracking.Queries.GetTrackingByPedido;

namespace MExpress.Web.Controllers;

public class TrackingController : Controller
{
    private readonly IMediator _mediator;

    public TrackingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> Rastrear(
        string codigoTracking,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(codigoTracking))
        {
            ModelState.AddModelError(string.Empty, "Ingresa un código de tracking.");
            return View("Index");
        }

        var result = await _mediator.Send(
            new GetTrackingByPedidoQuery { CodigoTracking = codigoTracking },
            cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View("Index");
        }

        return View("Resultado", result.Data);
    }
}