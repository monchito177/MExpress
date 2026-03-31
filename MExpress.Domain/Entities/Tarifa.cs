using MExpress.Domain.Enums;

namespace MExpress.Domain.Entities;

public class Tarifa
{
    public Guid Id { get; private set; }
    public TipoServicio TipoServicio { get; private set; }
    public string DistritoOrigen { get; private set; } = string.Empty;
    public string DistritoDestino { get; private set; } = string.Empty;
    public decimal PrecioBase { get; private set; }
    public decimal PrecioPorKgAdicional { get; private set; }
    public decimal KgIncluido { get; private set; }
    public bool Activo { get; private set; }
    public DateTime CreadoEn { get; private set; }

    private Tarifa() { }

    public static Tarifa Crear(
        TipoServicio tipoServicio,
        string distritoOrigen,
        string distritoDestino,
        decimal precioBase,
        decimal precioPorKgAdicional,
        decimal kgIncluido)
    {
        return new Tarifa
        {
            Id = Guid.NewGuid(),
            TipoServicio = tipoServicio,
            DistritoOrigen = distritoOrigen.Trim().ToUpper(),
            DistritoDestino = distritoDestino.Trim().ToUpper(),
            PrecioBase = precioBase,
            PrecioPorKgAdicional = precioPorKgAdicional,
            KgIncluido = kgIncluido,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };
    }

    public decimal CalcularFlete(decimal pesoKg)
    {
        var pesoExtra = Math.Max(0, pesoKg - KgIncluido);
        return PrecioBase + (pesoExtra * PrecioPorKgAdicional);
    }

    public void Actualizar(decimal precioBase, decimal precioPorKgAdicional, decimal kgIncluido)
    {
        PrecioBase = precioBase;
        PrecioPorKgAdicional = precioPorKgAdicional;
        KgIncluido = kgIncluido;
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}