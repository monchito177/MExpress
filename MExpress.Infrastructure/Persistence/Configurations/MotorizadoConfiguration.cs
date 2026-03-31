using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Persistence.Configurations;

public class MotorizadoConfiguration : IEntityTypeConfiguration<Motorizado>
{
    public void Configure(EntityTypeBuilder<Motorizado> builder)
    {
        builder.ToTable("Motorizados");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.NombreCompleto)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(m => m.Dni)
            .IsRequired()
            .HasMaxLength(8);

        builder.HasIndex(m => m.Dni)
            .IsUnique();

        builder.Property(m => m.Telefono)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(m => m.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(m => m.Email)
            .IsUnique();

        builder.Property(m => m.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(m => m.PlacaVehiculo)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasIndex(m => m.PlacaVehiculo)
            .IsUnique();
    }
}