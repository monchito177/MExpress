// ============================================================
// Entities/Ubigeo.cs
// ============================================================
namespace MExpress.Domain.Entities;

public class Ubigeo
{
    public int Id { get; private set; }
    public string CodigoUbigeo { get; private set; } = string.Empty; // "150000", "150100", "150101"
    public string Departamento { get; private set; } = string.Empty;
    public string? Provincia { get; private set; }                    // null si es solo departamento
    public string? Distrito { get; private set; }                     // null si es solo departamento o provincia

    private Ubigeo() { }
}