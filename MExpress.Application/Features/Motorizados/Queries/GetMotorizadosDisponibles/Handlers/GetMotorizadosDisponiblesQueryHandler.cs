using AutoMapper;
using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Motorizados.DTOs;

namespace MExpress.Application.Features.Motorizados.Queries.GetMotorizadosDisponibles.Handlers;

public class GetMotorizadosDisponiblesQueryHandler
    : IRequestHandler<GetMotorizadosDisponiblesQuery, ApiResponse<List<MotorizadoDto>>>
{
    private readonly IMotorizadoRepository _motorizadoRepository;
    private readonly IMapper _mapper;

    public GetMotorizadosDisponiblesQueryHandler(
        IMotorizadoRepository motorizadoRepository,
        IMapper mapper)
    {
        _motorizadoRepository = motorizadoRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<MotorizadoDto>>> Handle(
        GetMotorizadosDisponiblesQuery request,
        CancellationToken cancellationToken)
    {
        var motorizados = await _motorizadoRepository
            .GetDisponiblesAsync(cancellationToken);

        return ApiResponse<List<MotorizadoDto>>.Success(
            _mapper.Map<List<MotorizadoDto>>(motorizados));
    }
}