using MExpress.Domain.Enums;

namespace MExpress.Domain.Entities;

public class Tracking
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public EstadoPedido Estado { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;
    public double? Latitud { get; private set; }
    public double? Longitud { get; private set; }
    public DateTime FechaHora { get; private set; }

    private Tracking() { }

    public static Tracking Crear(
        Guid pedidoId,
        EstadoPedido estado,
        string descripcion,
        double? latitud = null,
        double? longitud = null)
    {
        return new Tracking
        {
            Id = Guid.NewGuid(),
            PedidoId = pedidoId,
            Estado = estado,
            Descripcion = descripcion,
            Latitud = latitud,
            Longitud = longitud,
            FechaHora = DateTime.UtcNow
        };
    }
}
