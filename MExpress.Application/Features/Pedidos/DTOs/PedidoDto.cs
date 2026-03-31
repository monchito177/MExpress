namespace MExpress.Application.Features.Pedidos.DTOs;

public class PedidoDto
{
    public Guid Id { get; set; }
    public string CodigoTracking { get; set; } = string.Empty;
    public Guid ClienteId { get; set; }
    public string RazonSocialCliente { get; set; } = string.Empty;
    public string NombreRemitente { get; set; } = string.Empty;
    public string TelefonoRemitente { get; set; } = string.Empty;
    public string NombreDestinatario { get; set; } = string.Empty;
    public string TelefonoDestinatario { get; set; } = string.Empty;
    public string DepartamentoOrigen { get; set; } = string.Empty;
    public string ProvinciaOrigen { get; set; } = string.Empty;
    public string DistritoOrigen { get; set; } = string.Empty;
    public string DireccionOrigen { get; set; } = string.Empty;
    public string DepartamentoDestino { get; set; } = string.Empty;
    public string ProvinciaDestino { get; set; } = string.Empty;
    public string DistritoDestino { get; set; } = string.Empty;
    public string DireccionDestino { get; set; } = string.Empty;
    public decimal PesoKg { get; set; }
    public decimal PesoFacturable { get; set; }
    public string? DescripcionContenido { get; set; }
    public decimal ValorDeclarado { get; set; }
    public string TipoServicio { get; set; } = string.Empty;
    public decimal MontoFlete { get; set; }
    public decimal MontoSeguro { get; set; }
    public decimal MontoTotal { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string EstadoPago { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaEntregaEstimada { get; set; }
    public DateTime? FechaEntregaReal { get; set; }
    public string? Observaciones { get; set; }
}