namespace MExpress.Application.Features.Clientes.DTOs;

public class ClienteDto
{
    public Guid Id { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreContacto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Ruc { get; set; }
    public bool EsEmprendedor { get; set; }
    public bool EsCorporativo { get; set; }
    public bool Activo { get; set; }
    public int TotalPedidos { get; set; }
    public DateTime CreadoEn { get; set; }
}
