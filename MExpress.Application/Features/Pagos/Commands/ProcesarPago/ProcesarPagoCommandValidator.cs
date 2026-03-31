using FluentValidation;

namespace MExpress.Application.Features.Pagos.Commands.ProcesarPago;

public class ProcesarPagoCommandValidator : AbstractValidator<ProcesarPagoCommand>
{
    public ProcesarPagoCommandValidator()
    {
        RuleFor(x => x.PedidoId)
            .NotEmpty().WithMessage("El ID del pedido es requerido.");

        RuleFor(x => x.MetodoPago)
            .NotEmpty().WithMessage("El método de pago es requerido.")
            .Must(m => m == "Tarjeta" || m == "PagoEfectivo")
            .WithMessage("El método de pago debe ser 'Tarjeta' o 'PagoEfectivo'.");

        RuleFor(x => x.TokenTarjeta)
            .NotEmpty().WithMessage("El token de la tarjeta es requerido.")
            .When(x => x.MetodoPago == "Tarjeta");

        RuleFor(x => x.Monto)
            .GreaterThan(0).WithMessage("El monto debe ser mayor a 0.");
    }
}