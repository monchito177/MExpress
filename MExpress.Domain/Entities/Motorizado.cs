namespace MExpress.Domain.Entities;

public class Motorizado
{
    public Guid Id { get; private set; }
    public string NombreCompleto { get; private set; } = string.Empty;
    public string Dni { get; private set; } = string.Empty;
    public string Telefono { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string PlacaVehiculo { get; private set; } = string.Empty;
    public bool Disponible { get; private set; }
    public double? UltimaLatitud { get; private set; }
    public double? UltimaLongitud { get; private set; }
    public DateTime? UltimaUbicacionEn { get; private set; }
    public bool Activo { get; private set; }
    public DateTime CreadoEn { get; private set; }

    private Motorizado() { }

    public static Motorizado Crear(
        string nombreCompleto,
        string dni,
        string telefono,
        string email,
        string passwordHash,
        string placaVehiculo)
    {
        return new Motorizado
        {
            Id = Guid.NewGuid(),
            NombreCompleto = nombreCompleto,
            Dni = dni,
            Telefono = telefono,
            Email = email.ToLower().Trim(),
            PasswordHash = passwordHash,
            PlacaVehiculo = placaVehiculo,
            Disponible = false,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };
    }

    public void ActualizarUbicacion(double latitud, double longitud)
    {
        UltimaLatitud = latitud;
        UltimaLongitud = longitud;
        UltimaUbicacionEn = DateTime.UtcNow;
    }

    public void CambiarDisponibilidad(bool disponible) => Disponible = disponible;
    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}
