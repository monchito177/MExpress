using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Motorizados.DTOs;

namespace MExpress.Application.Features.Motorizados.Queries.GetMotorizadosDisponibles;

public class GetMotorizadosDisponiblesQuery : IRequest<ApiResponse<List<MotorizadoDto>>>
{
}