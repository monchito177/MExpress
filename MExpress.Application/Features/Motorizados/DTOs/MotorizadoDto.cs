namespace MExpress.Application.Features.Motorizados.DTOs;

public class MotorizadoDto
{
    public Guid Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PlacaVehiculo { get; set; } = string.Empty;
    public bool Disponible { get; set; }
    public double? UltimaLatitud { get; set; }
    public double? UltimaLongitud { get; set; }
    public DateTime? UltimaUbicacionEn { get; set; }
    public bool Activo { get; set; }
}
