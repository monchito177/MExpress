namespace MExpress.Application.Features.Tracking.DTOs;

public class TrackingPedidoDto
{
    public string CodigoTracking { get; set; } = string.Empty;
    public string NombreDestinatario { get; set; } = string.Empty;
    public string DistritoOrigen { get; set; } = string.Empty;
    public string DistritoDestino { get; set; } = string.Empty;
    public string EstadoActual { get; set; } = string.Empty;
    public string TipoServicio { get; set; } = string.Empty;
    public DateTime? FechaEntregaEstimada { get; set; }
    public double? MotorizadoLatitud { get; set; }
    public double? MotorizadoLongitud { get; set; }
    public List<TrackingDto> Historial { get; set; } = [];
}