using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Pedidos.DTOs;

namespace MExpress.Application.Features.Pedidos.Queries.GetPedidoById;

public class GetPedidoByIdQuery : IRequest<ApiResponse<PedidoDto>>
{
    public Guid Id { get; set; }
}
