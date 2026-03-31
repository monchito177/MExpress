namespace MExpress.Domain.Entities;

public class Cliente
{
    public Guid Id { get; private set; }
    public string RazonSocial { get; private set; } = string.Empty;
    public string? Ruc { get; private set; }
    public string NombreContacto { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Telefono { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool EsEmprendedor { get; private set; }
    public bool EsCorporativo { get; private set; }
    public bool Activo { get; private set; }
    public DateTime CreadoEn { get; private set; }

    private readonly List<Pedido> _pedidos = [];
    public IReadOnlyCollection<Pedido> Pedidos => _pedidos.AsReadOnly();

    private Cliente() { }

    public static Cliente Crear(
        string razonSocial,
        string nombreContacto,
        string email,
        string telefono,
        string passwordHash,
        string? ruc = null,
        bool esEmprendedor = false,
        bool esCorporativo = false)
    {
        return new Cliente
        {
            Id = Guid.NewGuid(),
            RazonSocial = razonSocial,
            NombreContacto = nombreContacto,
            Email = email.ToLower().Trim(),
            Telefono = telefono,
            PasswordHash = passwordHash,
            Ruc = ruc,
            EsEmprendedor = esEmprendedor,
            EsCorporativo = esCorporativo,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };
    }

    public void Actualizar(string razonSocial, string nombreContacto, string telefono, string? ruc)
    {
        RazonSocial = razonSocial;
        NombreContacto = nombreContacto;
        Telefono = telefono;
        Ruc = ruc;
    }

    public void CambiarPassword(string nuevoPasswordHash)
    {
        PasswordHash = nuevoPasswordHash;
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}