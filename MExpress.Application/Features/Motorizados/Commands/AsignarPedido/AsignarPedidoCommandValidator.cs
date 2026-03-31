using FluentValidation;

namespace MExpress.Application.Features.Motorizados.Commands.AsignarPedido;

public class AsignarPedidoCommandValidator : AbstractValidator<AsignarPedidoCommand>
{
    public AsignarPedidoCommandValidator()
    {
        RuleFor(x => x.MotorizadoId)
            .NotEmpty().WithMessage("El ID del motorizado es requerido.");

        RuleFor(x => x.PedidoId)
            .NotEmpty().WithMessage("El ID del pedido es requerido.");
    }
}