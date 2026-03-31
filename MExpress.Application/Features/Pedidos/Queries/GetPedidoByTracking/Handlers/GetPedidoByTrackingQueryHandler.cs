using AutoMapper;
using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Pedidos.DTOs;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Pedidos.Queries.GetPedidoByTracking.Handlers;

public class GetPedidoByTrackingQueryHandler
    : IRequestHandler<GetPedidoByTrackingQuery, ApiResponse<PedidoDto>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;

    public GetPedidoByTrackingQueryHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PedidoDto>> Handle(
        GetPedidoByTrackingQuery request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository
            .GetByCodigoTrackingAsync(request.CodigoTracking, cancellationToken);

        if (pedido is null)
            throw new NotFoundException($"No se encontró ningún pedido con el código {request.CodigoTracking}.");

        return ApiResponse<PedidoDto>.Success(_mapper.Map<PedidoDto>(pedido));
    }
}