using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Pedidos.DTOs;

namespace MExpress.Application.Features.Pedidos.Queries.GetPedidoByTracking;

public class GetPedidoByTrackingQuery : IRequest<ApiResponse<PedidoDto>>
{
    public string CodigoTracking { get; set; } = string.Empty;
}