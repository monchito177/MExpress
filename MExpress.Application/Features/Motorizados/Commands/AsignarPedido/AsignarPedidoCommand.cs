using MediatR;
using MExpress.Application.Common.Wrappers;

namespace MExpress.Application.Features.Motorizados.Commands.AsignarPedido;

public class AsignarPedidoCommand : IRequest<ApiResponse<bool>>
{
    public Guid MotorizadoId { get; set; }
    public Guid PedidoId { get; set; }
}