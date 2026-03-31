using AutoMapper;
using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Tracking.DTOs;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Tracking.Queries.GetTrackingByPedido.Handlers;

public class GetTrackingByPedidoQueryHandler
    : IRequestHandler<GetTrackingByPedidoQuery, ApiResponse<TrackingPedidoDto>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;

    public GetTrackingByPedidoQueryHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<TrackingPedidoDto>> Handle(
        GetTrackingByPedidoQuery request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository
            .GetByCodigoTrackingAsync(request.CodigoTracking, cancellationToken);

        if (pedido is null)
            throw new NotFoundException(
                $"No se encontró ningún pedido con el código {request.CodigoTracking}.");

        var resultado = new TrackingPedidoDto
        {
            CodigoTracking     = pedido.CodigoTracking,
            NombreDestinatario = pedido.NombreDestinatario,
            DistritoOrigen     = pedido.DireccionOrigen.Distrito,
            DistritoDestino    = pedido.DireccionDestino.Distrito,
            EstadoActual       = pedido.Estado.ToString(),
            TipoServicio       = pedido.TipoServicio.ToString(),
            FechaEntregaEstimada = pedido.FechaEntregaEstimada,
            MotorizadoLatitud  = pedido.Motorizado?.UltimaLatitud,
            MotorizadoLongitud = pedido.Motorizado?.UltimaLongitud,
            Historial          = _mapper.Map<List<TrackingDto>>(pedido.Trackings)
        };

        return ApiResponse<TrackingPedidoDto>.Success(resultado);
    }
}