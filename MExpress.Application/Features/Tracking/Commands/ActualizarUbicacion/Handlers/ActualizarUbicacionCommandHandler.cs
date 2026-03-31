using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Tracking.Commands.ActualizarUbicacion.Handlers;

public class ActualizarUbicacionCommandHandler
    : IRequestHandler<ActualizarUbicacionCommand, ApiResponse<bool>>
{
    private readonly IMotorizadoRepository _motorizadoRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarUbicacionCommandHandler(
        IMotorizadoRepository motorizadoRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _motorizadoRepository = motorizadoRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(
        ActualizarUbicacionCommand request,
        CancellationToken cancellationToken)
    {
        var motorizado = await _motorizadoRepository
            .GetByIdAsync(request.MotorizadoId, cancellationToken);

        if (motorizado is null)
            throw new NotFoundException("Motorizado", request.MotorizadoId);

        var pedido = await _pedidoRepository
            .GetByIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
            throw new NotFoundException("Pedido", request.PedidoId);

        // Actualizar ubicación del motorizado
        motorizado.ActualizarUbicacion(request.Latitud, request.Longitud);
        _motorizadoRepository.Update(motorizado);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }
}
