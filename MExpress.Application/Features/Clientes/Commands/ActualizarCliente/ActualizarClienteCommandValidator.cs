using FluentValidation;

namespace MExpress.Application.Features.Clientes.Commands.ActualizarCliente;

public class ActualizarClienteCommandValidator : AbstractValidator<ActualizarClienteCommand>
{
    public ActualizarClienteCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del cliente es requerido.");

        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es requerida.")
            .MaximumLength(200).WithMessage("La razón social no puede superar 200 caracteres.");

        RuleFor(x => x.NombreContacto)
            .NotEmpty().WithMessage("El nombre de contacto es requerido.")
            .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es requerido.")
            .Length(9, 15).WithMessage("El teléfono debe tener entre 9 y 15 caracteres.");

        RuleFor(x => x.Ruc)
            .Length(11).WithMessage("El RUC debe tener 11 dígitos.")
            .When(x => !string.IsNullOrEmpty(x.Ruc));
    }
}