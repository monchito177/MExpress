namespace MExpress.Application.Features.Pedidos.DTOs;

public class PedidoListDto
{
    public Guid Id { get; set; }
    public string CodigoTracking { get; set; } = string.Empty;
    public string NombreDestinatario { get; set; } = string.Empty;
    public string DistritoDestino { get; set; } = string.Empty;
    public string TipoServicio { get; set; } = string.Empty;
    public decimal MontoTotal { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string EstadoPago { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}