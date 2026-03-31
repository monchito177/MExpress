using FluentValidation;

namespace MExpress.Application.Features.Tracking.Commands.ActualizarUbicacion;

public class ActualizarUbicacionCommandValidator
    : AbstractValidator<ActualizarUbicacionCommand>
{
    public ActualizarUbicacionCommandValidator()
    {
        RuleFor(x => x.MotorizadoId)
            .NotEmpty().WithMessage("El ID del motorizado es requerido.");

        RuleFor(x => x.PedidoId)
            .NotEmpty().WithMessage("El ID del pedido es requerido.");

        RuleFor(x => x.Latitud)
            .InclusiveBetween(-90, 90).WithMessage("La latitud debe estar entre -90 y 90.");

        RuleFor(x => x.Longitud)
            .InclusiveBetween(-180, 180).WithMessage("La longitud debe estar entre -180 y 180.");
    }
}
