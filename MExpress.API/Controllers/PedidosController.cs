
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MExpress.Application.Features.Pedidos.Commands.ActualizarEstado;
using MExpress.Application.Features.Pedidos.Commands.CancelarPedido;
using MExpress.Application.Features.Pedidos.Commands.CrearPedido;
using MExpress.Application.Features.Pedidos.Queries.GetPedidoById;
using MExpress.Application.Features.Pedidos.Queries.GetPedidosByCliente;

namespace MExpress.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PedidosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] CrearPedidoCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPedidoByIdQuery { Id = id }, cancellationToken);
        return result.Succeeded ? Ok(result) : NotFound(result);
    }

    [HttpGet("cliente/{clienteId:guid}")]
    public async Task<IActionResult> GetByCliente(
        Guid clienteId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPedidosByClienteQuery { ClienteId = clienteId }, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}/estado")]
    [Authorize(Roles = "Motorizado")]
    public async Task<IActionResult> ActualizarEstado(
        Guid id,
        [FromBody] ActualizarEstadoCommand command,
        CancellationToken cancellationToken)
    {
        command.PedidoId = id;
        var result = await _mediator.Send(command, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(
        Guid id,
        [FromBody] CancelarPedidoCommand command,
        CancellationToken cancellationToken)
    {
        command.PedidoId = id;
        var result = await _mediator.Send(command, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}
