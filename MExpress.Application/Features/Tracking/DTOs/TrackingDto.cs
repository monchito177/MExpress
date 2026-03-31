namespace MExpress.Application.Features.Tracking.DTOs;

public class TrackingDto
{
    public Guid Id { get; set; }
    public Guid PedidoId { get; set; }
    public string CodigoTracking { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    public DateTime FechaHora { get; set; }
}