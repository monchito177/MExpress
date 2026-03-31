using AutoMapper;
using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Clientes.DTOs;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Clientes.Queries.GetClienteById.Handlers;

public class GetClienteByIdQueryHandler
    : IRequestHandler<GetClienteByIdQuery, ApiResponse<ClienteDto>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IMapper _mapper;

    public GetClienteByIdQueryHandler(
        IClienteRepository clienteRepository,
        IMapper mapper)
    {
        _clienteRepository = clienteRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<ClienteDto>> Handle(
        GetClienteByIdQuery request,
        CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository
            .GetByIdAsync(request.Id, cancellationToken);

        if (cliente is null)
            throw new NotFoundException("Cliente", request.Id);

        return ApiResponse<ClienteDto>.Success(_mapper.Map<ClienteDto>(cliente));
    }
}
