using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Pedidos.Commands.CancelarPedido.Handlers;

public class CancelarPedidoCommandHandler
    : IRequestHandler<CancelarPedidoCommand, ApiResponse<bool>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelarPedidoCommandHandler(
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(
        CancelarPedidoCommand request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository
            .GetByIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
            throw new NotFoundException("Pedido", request.PedidoId);

        pedido.Cancelar(request.Motivo);

        _pedidoRepository.Update(pedido);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true, "Pedido cancelado exitosamente.");
    }
}
