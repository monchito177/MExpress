using MediatR;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Cotizador.Queries.CotizadorEnvio;

namespace MExpress.Web.Controllers;

public class CotizadorController : Controller
{
    private readonly IMediator _mediator;

    public CotizadorController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public IActionResult Index() => View(new CotizarEnvioQuery());

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Cotizar(
        CotizarEnvioQuery query,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
                return View("Index", query);

            var result = await _mediator.Send(query, cancellationToken);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Errors.First());
                return View("Index", query);
            }

            ViewBag.Query = query;
            return View("Resultado", result.Data);
        }
        catch (Exception ex)
        {
            // Muestra el error exacto en pantalla temporalmente
            return Content($"ERROR: {ex.GetType().Name} — {ex.Message}\n\nStackTrace:\n{ex.StackTrace}");
        }
    }
}