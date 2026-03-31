using MediatR;
using MExpress.Application.Common.Wrappers;

namespace MExpress.Application.Features.Pagos.Commands.ProcesarPago;

public class ProcesarPagoCommand : IRequest<ApiResponse<ProcesarPagoResponse>>
{
    public Guid PedidoId { get; set; }
    public string MetodoPago { get; set; } = string.Empty; // "Tarjeta", "PagoEfectivo"
    public string? TokenTarjeta { get; set; }              // Token generado por Izipay
    public decimal Monto { get; set; }
}