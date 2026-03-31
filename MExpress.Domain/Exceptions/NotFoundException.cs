namespace MExpress.Domain.Exceptions;

public class NotFoundException : DomainException
{
    public NotFoundException(string entidad, object id)
        : base($"{entidad} con ID '{id}' no fue encontrado.") { }

    public NotFoundException(string mensaje)
        : base(mensaje) { }
}