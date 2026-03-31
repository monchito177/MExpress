using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MExpress.Web.Controllers;

public class HomeController : Controller
{
    private readonly IMediator _mediator;

    public HomeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IActionResult Index() => View();

    public IActionResult Error(string? mensaje)
    {
        ViewBag.Mensaje = mensaje ?? "Ocurrió un error inesperado.";
        return View();
    }

    public IActionResult NotFound() => View();
}