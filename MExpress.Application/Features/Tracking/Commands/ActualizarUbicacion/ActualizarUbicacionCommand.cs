using MediatR;
using MExpress.Application.Common.Wrappers;

namespace MExpress.Application.Features.Tracking.Commands.ActualizarUbicacion;

public class ActualizarUbicacionCommand : IRequest<ApiResponse<bool>>
{
    public Guid MotorizadoId { get; set; }
    public Guid PedidoId { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }
}
