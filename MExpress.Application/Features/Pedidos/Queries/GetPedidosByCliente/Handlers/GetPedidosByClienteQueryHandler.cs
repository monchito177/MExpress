using AutoMapper;
using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Pedidos.DTOs;

namespace MExpress.Application.Features.Pedidos.Queries.GetPedidosByCliente.Handlers;

public class GetPedidosByClienteQueryHandler
    : IRequestHandler<GetPedidosByClienteQuery, ApiResponse<List<PedidoListDto>>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;

    public GetPedidosByClienteQueryHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<PedidoListDto>>> Handle(
        GetPedidosByClienteQuery request,
        CancellationToken cancellationToken)
    {
        var pedidos = await _pedidoRepository
            .GetByClienteIdAsync(request.ClienteId, cancellationToken);

        return ApiResponse<List<PedidoListDto>>.Success(
            _mapper.Map<List<PedidoListDto>>(pedidos));
    }
}