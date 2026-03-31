namespace MExpress.Application.Features.Pagos.DTOs;

public class PagoDto
{
    public Guid Id { get; set; }
    public Guid PedidoId { get; set; }
    public string CodigoTracking { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? CodigoTransaccion { get; set; }
    public DateTime FechaPago { get; set; }
}