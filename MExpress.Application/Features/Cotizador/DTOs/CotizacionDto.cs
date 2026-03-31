using MExpress.Domain.Enums;
namespace MExpress.Application.Features.Cotizador.DTOs;

public class CotizacionDto
{
    public TipoServicio TipoServicio { get; set; }
    public string TipoServicioDescripcion { get; set; } = string.Empty;
    public string DistritoOrigen { get; set; } = string.Empty;
    public string DistritoDestino { get; set; } = string.Empty;
    public decimal PesoKg { get; set; }
    public decimal PesoFacturable { get; set; }
    public decimal MontoFlete { get; set; }
    public decimal MontoSeguro { get; set; }
    public decimal MontoTotal { get; set; }
    public string TiempoEstimado { get; set; } = string.Empty;
}