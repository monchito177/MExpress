namespace MExpress.Application.Features.Pedidos.Commands.CrearPedido;

public class CrearPedidoResponse
{
    public Guid Id { get; set; }
    public string CodigoTracking { get; set; } = string.Empty;
    public decimal MontoFlete { get; set; }
    public decimal MontoSeguro { get; set; }
    public decimal MontoTotal { get; set; }
    public string Estado { get; set; } = string.Empty;
}