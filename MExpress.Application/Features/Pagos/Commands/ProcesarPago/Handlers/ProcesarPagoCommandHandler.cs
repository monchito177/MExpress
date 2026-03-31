using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Pagos.Commands.ProcesarPago.Handlers;

public class ProcesarPagoCommandHandler
    : IRequestHandler<ProcesarPagoCommand, ApiResponse<ProcesarPagoResponse>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProcesarPagoCommandHandler(
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ProcesarPagoResponse>> Handle(
        ProcesarPagoCommand request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository
            .GetByIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
            throw new NotFoundException("Pedido", request.PedidoId);

        // Marcar pedido como pagado
        pedido.MarcarPagado();
        _pedidoRepository.Update(pedido);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<ProcesarPagoResponse>.Success(new ProcesarPagoResponse
        {
            PedidoId = pedido.Id,
            CodigoTransaccion = $"TXN-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            Monto = request.Monto,
            Estado = "Pagado",
            FechaPago = DateTime.UtcNow
        }, "Pago procesado exitosamente.");
    }
}