namespace MExpress.Application.Features.Pagos.Commands.ProcesarPago;

public class ProcesarPagoResponse
{
    public Guid PedidoId { get; set; }
    public string CodigoTransaccion { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaPago { get; set; }
}