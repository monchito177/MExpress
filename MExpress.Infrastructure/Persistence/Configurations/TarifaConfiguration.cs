using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Persistence.Configurations;

public class TarifaConfiguration : IEntityTypeConfiguration<Tarifa>
{
    public void Configure(EntityTypeBuilder<Tarifa> builder)
    {
        builder.ToTable("Tarifas");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.DistritoOrigen)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.DistritoDestino)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.PrecioBase)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(t => t.PrecioPorKgAdicional)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(t => t.KgIncluido)
            .IsRequired()
            .HasPrecision(8, 2);

        builder.Property(t => t.TipoServicio)
            .IsRequired();

        // Índice compuesto para búsqueda rápida de tarifas
        builder.HasIndex(t => new
        {
            t.TipoServicio,
            t.DistritoOrigen,
            t.DistritoDestino
        });
    }
}