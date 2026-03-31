using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Motorizados.Commands.CambiarDisponibilidad.Handlers;

public class CambiarDisponibilidadCommandHandler
    : IRequestHandler<CambiarDisponibilidadCommand, ApiResponse<bool>>
{
    private readonly IMotorizadoRepository _motorizadoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CambiarDisponibilidadCommandHandler(
        IMotorizadoRepository motorizadoRepository,
        IUnitOfWork unitOfWork)
    {
        _motorizadoRepository = motorizadoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(
        CambiarDisponibilidadCommand request,
        CancellationToken cancellationToken)
    {
        var motorizado = await _motorizadoRepository
            .GetByIdAsync(request.MotorizadoId, cancellationToken);

        if (motorizado is null)
            throw new NotFoundException("Motorizado", request.MotorizadoId);

        motorizado.CambiarDisponibilidad(request.Disponible);
        _motorizadoRepository.Update(motorizado);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var mensaje = request.Disponible ? "Motorizado marcado como disponible." : "Motorizado marcado como no disponible.";
        return ApiResponse<bool>.Success(true, mensaje);
    }
}