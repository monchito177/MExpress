using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Tracking.DTOs;

namespace MExpress.Application.Features.Tracking.Queries.GetTrackingByPedido;

public class GetTrackingByPedidoQuery : IRequest<ApiResponse<TrackingPedidoDto>>
{
    public string CodigoTracking { get; set; } = string.Empty;
}