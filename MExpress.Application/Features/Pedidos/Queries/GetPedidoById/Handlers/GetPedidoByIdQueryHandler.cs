using AutoMapper;
using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Pedidos.DTOs;
using MExpress.Domain.Exceptions;
namespace MExpress.Application.Features.Pedidos.Queries.GetPedidoById.Handlers;

public class GetPedidoByIdQueryHandler
    : IRequestHandler<GetPedidoByIdQuery, ApiResponse<PedidoDto>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;

    public GetPedidoByIdQueryHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PedidoDto>> Handle(
        GetPedidoByIdQuery request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository
            .GetByIdAsync(request.Id, cancellationToken);

        if (pedido is null)
            throw new NotFoundException("Pedido", request.Id);

        return ApiResponse<PedidoDto>.Success(_mapper.Map<PedidoDto>(pedido));
    }
}
