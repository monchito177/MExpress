using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Pedidos.DTOs;

namespace MExpress.Application.Features.Pedidos.Queries.GetPedidosByCliente;

public class GetPedidosByClienteQuery : IRequest<ApiResponse<List<PedidoListDto>>>
{
    public Guid ClienteId { get; set; }
}
