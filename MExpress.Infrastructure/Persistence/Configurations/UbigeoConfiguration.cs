// ============================================================
// Configurations/UbigeoConfiguration.cs
// ============================================================
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Persistence.Configurations;

public class UbigeoConfiguration : IEntityTypeConfiguration<Ubigeo>
{
    public void Configure(EntityTypeBuilder<Ubigeo> builder)
    {
        builder.ToTable("Ubigeo");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.CodigoUbigeo)
            .IsRequired()
            .HasMaxLength(6);

        builder.Property(u => u.Departamento)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Provincia)
            .HasMaxLength(100);

        builder.Property(u => u.Distrito)
            .HasMaxLength(100);         

        builder.HasIndex(u => u.CodigoUbigeo).IsUnique();

        builder.HasIndex(u => u.Departamento);
        builder.HasIndex(u => new { u.Departamento, u.Provincia });
    }
}