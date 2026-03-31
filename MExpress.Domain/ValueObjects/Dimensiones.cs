namespace MExpress.Domain.ValueObjects;

public record Dimensiones(   decimal PesoKg,
    decimal LargoCm,
    decimal AnchoCm,
    decimal AltoCm)
{

public decimal VolumenCm3 => LargoCm * AnchoCm * AltoCm;

// Estándar courier: volumen / 5000
public decimal PesoVolumetrico => VolumenCm3 / 5000;

// Se cobra el mayor entre peso real y peso volumétrico
public decimal PesoFacturable => Math.Max(PesoKg, PesoVolumetrico);
}
