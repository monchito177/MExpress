using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MExpress.Web.Areas.Cliente.Controllers;

[Area("Cliente")]
[Authorize(Roles = "Cliente")]
public class HomeController : Controller
{
    private readonly IMediator _mediator;

    public HomeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IActionResult Index() => View();
}