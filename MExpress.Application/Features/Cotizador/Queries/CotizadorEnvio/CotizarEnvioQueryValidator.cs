using FluentValidation;

namespace MExpress.Application.Features.Cotizador.Queries.CotizadorEnvio;

public class CotizarEnvioQueryValidator : AbstractValidator<CotizarEnvioQuery>
{
    public CotizarEnvioQueryValidator()
    {
        RuleFor(x => x.DistritoOrigen)
            .NotEmpty().WithMessage("El distrito de origen es requerido.");

        RuleFor(x => x.DistritoDestino)
            .NotEmpty().WithMessage("El distrito de destino es requerido.");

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
    }
}