using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Enums;

namespace MExpress.Application.Features.Pedidos.Commands.ActualizarEstado;

public class ActualizarEstadoCommand : IRequest<ApiResponse<bool>>
{
    public Guid PedidoId { get; set; }
    public EstadoPedido NuevoEstado { get; set; }
    public string? Descripcion { get; set; }
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
}