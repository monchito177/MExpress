using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Motorizados.Commands.AsignarPedido.Handlers;

public class AsignarPedidoCommandHandler
    : IRequestHandler<AsignarPedidoCommand, ApiResponse<bool>>
{
    private readonly IMotorizadoRepository _motorizadoRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AsignarPedidoCommandHandler(
        IMotorizadoRepository motorizadoRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _motorizadoRepository = motorizadoRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(
        AsignarPedidoCommand request,
        CancellationToken cancellationToken)
    {
        var motorizado = await _motorizadoRepository
            .GetByIdAsync(request.MotorizadoId, cancellationToken);

        if (motorizado is null)
            throw new NotFoundException("Motorizado", request.MotorizadoId);

        if (!motorizado.Disponible)
            return ApiResponse<bool>.Failure("El motorizado no está disponible.");

        var pedido = await _pedidoRepository
            .GetByIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
            throw new NotFoundException("Pedido", request.PedidoId);

        pedido.AsignarMotorizado(request.MotorizadoId);
        motorizado.CambiarDisponibilidad(false);

        _pedidoRepository.Update(pedido);
        _motorizadoRepository.Update(motorizado);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true, "Motorizado asignado exitosamente.");
    }
}