using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Pedidos.Commands.ActualizarEstado.Handlers;

public class ActualizarEstadoCommandHandler
    : IRequestHandler<ActualizarEstadoCommand, ApiResponse<bool>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarEstadoCommandHandler(
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(
        ActualizarEstadoCommand request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository
            .GetByIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
            throw new NotFoundException("Pedido", request.PedidoId);

        pedido.ActualizarEstado(
            request.NuevoEstado,
            request.Descripcion,
            request.Latitud,
            request.Longitud
        );

        _pedidoRepository.Update(pedido);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true, $"Estado actualizado a {request.NuevoEstado}.");
    }
}