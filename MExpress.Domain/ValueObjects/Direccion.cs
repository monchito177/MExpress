namespace MExpress.Domain.ValueObjects;

public record Direccion(string Departamento,
    string Provincia,
    string Distrito,
    string DireccionDetalle,
    string? Referencia,
    double? Latitud,
    double? Longitud);