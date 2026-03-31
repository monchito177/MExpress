using MediatR;
using MExpress.Application.Common.Wrappers;

namespace MExpress.Application.Features.Pedidos.Commands.CancelarPedido;

public class CancelarPedidoCommand : IRequest<ApiResponse<bool>>
{
    public Guid PedidoId { get; set; }
    public string Motivo { get; set; } = string.Empty;
}