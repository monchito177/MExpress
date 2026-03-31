using FluentValidation;
namespace MExpress.Application.Features.Pedidos.Commands.CrearPedido;

public class CrearPedidoCommandValidator : AbstractValidator<CrearPedidoCommand>
{
    public CrearPedidoCommandValidator()
    {
        RuleFor(x => x.NombreRemitente)
            .NotEmpty().WithMessage("El nombre del remitente es requerido.");

        RuleFor(x => x.TelefonoRemitente)
            .NotEmpty().WithMessage("El teléfono del remitente es requerido.")
            .Length(9, 15).WithMessage("El teléfono debe tener entre 9 y 15 caracteres.");

        RuleFor(x => x.DistritoOrigen)
            .NotEmpty().WithMessage("El distrito de origen es requerido.");

        RuleFor(x => x.DireccionOrigen)
            .NotEmpty().WithMessage("La dirección de origen es requerida.");

        RuleFor(x => x.NombreDestinatario)
            .NotEmpty().WithMessage("El nombre del destinatario es requerido.");

        RuleFor(x => x.TelefonoDestinatario)
            .NotEmpty().WithMessage("El teléfono del destinatario es requerido.")
            .Length(9, 15).WithMessage("El teléfono debe tener entre 9 y 15 caracteres.");

        RuleFor(x => x.DistritoDestino)
            .NotEmpty().WithMessage("El distrito de destino es requerido.");

        RuleFor(x => x.DireccionDestino)
            .NotEmpty().WithMessage("La dirección de destino es requerida.");

        RuleFor(x => x.PesoKg)
            .GreaterThan(0).WithMessage("El peso debe ser mayor a 0.")
            .LessThanOrEqualTo(50).WithMessage("El peso máximo permitido es 50 kg.");

        RuleFor(x => x.LargoCm)
            .GreaterThan(0).WithMessage("El largo debe ser mayor a 0.");

        RuleFor(x => x.AnchoCm)
            .GreaterThan(0).WithMessage("El ancho debe ser mayor a 0.");

        RuleFor(x => x.AltoCm)
            .GreaterThan(0).WithMessage("El alto debe ser mayor a 0.");

        RuleFor(x => x.ValorDeclarado)
            .GreaterThanOrEqualTo(0).WithMessage("El valor declarado no puede ser negativo.");

        RuleFor(x => x.ClienteId)
            .NotEmpty().WithMessage("El cliente es requerido.");
    }
}