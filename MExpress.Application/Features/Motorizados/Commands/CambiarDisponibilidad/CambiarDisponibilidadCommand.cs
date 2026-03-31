using MediatR;
using MExpress.Application.Common.Wrappers;

namespace MExpress.Application.Features.Motorizados.Commands.CambiarDisponibilidad;

public class CambiarDisponibilidadCommand : IRequest<ApiResponse<bool>>
{
    public Guid MotorizadoId { get; set; }
    public bool Disponible { get; set; }
}