using FluentValidation;

namespace MExpress.Application.Features.Pedidos.Commands.ActualizarEstado;

public class ActualizarEstadoCommandValidator : AbstractValidator<ActualizarEstadoCommand>
{
    public ActualizarEstadoCommandValidator()
    {
        RuleFor(x => x.PedidoId)
            .NotEmpty().WithMessage("El ID del pedido es requerido.");

        RuleFor(x => x.NuevoEstado)
            .IsInEnum().WithMessage("El estado no es válido.");
    }
}