using AutoMapper;
using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Clientes.DTOs;

namespace MExpress.Application.Features.Clientes.Queries.GetAllClientes.Handlers;

public class GetAllClientesQueryHandler
    : IRequestHandler<GetAllClientesQuery, ApiResponse<List<ClienteDto>>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IMapper _mapper;

    public GetAllClientesQueryHandler(
        IClienteRepository clienteRepository,
        IMapper mapper)
    {
        _clienteRepository = clienteRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<ClienteDto>>> Handle(
        GetAllClientesQuery request,
        CancellationToken cancellationToken)
    {
        var clientes = await _clienteRepository.GetAllAsync(cancellationToken);

        var resultado = clientes
            .Where(c => request.SoloActivos == null || c.Activo == request.SoloActivos)
            .ToList();

        return ApiResponse<List<ClienteDto>>.Success(
            _mapper.Map<List<ClienteDto>>(resultado));
    }
}