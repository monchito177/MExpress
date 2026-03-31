
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Persistence.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.CodigoTracking)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(p => p.CodigoTracking)
            .IsUnique();

        builder.Property(p => p.NombreRemitente)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.TelefonoRemitente)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(p => p.NombreDestinatario)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.TelefonoDestinatario)
            .IsRequired()
            .HasMaxLength(15);

        // Value Object: DireccionOrigen
        builder.OwnsOne(p => p.DireccionOrigen, d =>
        {
            d.Property(x => x.Departamento).HasColumnName("OrigenDepartamento").HasMaxLength(100);
            d.Property(x => x.Provincia).HasColumnName("OrigenProvincia").HasMaxLength(100);
            d.Property(x => x.Distrito).HasColumnName("OrigenDistrito").HasMaxLength(100);
            d.Property(x => x.DireccionDetalle).HasColumnName("OrigenDireccion").HasMaxLength(300);
            d.Property(x => x.Referencia).HasColumnName("OrigenReferencia").HasMaxLength(200);
            d.Property(x => x.Latitud).HasColumnName("OrigenLatitud");
            d.Property(x => x.Longitud).HasColumnName("OrigenLongitud");
        });

        // Value Object: DireccionDestino
        builder.OwnsOne(p => p.DireccionDestino, d =>
        {
            d.Property(x => x.Departamento).HasColumnName("DestinoDepartamento").HasMaxLength(100);
            d.Property(x => x.Provincia).HasColumnName("DestinoProvincia").HasMaxLength(100);
            d.Property(x => x.Distrito).HasColumnName("DestinoDistrito").HasMaxLength(100);
            d.Property(x => x.DireccionDetalle).HasColumnName("DestinoDireccion").HasMaxLength(300);
            d.Property(x => x.Referencia).HasColumnName("DestinoReferencia").HasMaxLength(200);
            d.Property(x => x.Latitud).HasColumnName("DestinoLatitud");
            d.Property(x => x.Longitud).HasColumnName("DestinoLongitud");
        });

        // Value Object: Dimensiones
        builder.OwnsOne(p => p.Dimensiones, d =>
        {
            d.Property(x => x.PesoKg).HasColumnName("PesoKg").HasPrecision(8, 2);
            d.Property(x => x.LargoCm).HasColumnName("LargoCm").HasPrecision(8, 2);
            d.Property(x => x.AnchoCm).HasColumnName("AnchoCm").HasPrecision(8, 2);
            d.Property(x => x.AltoCm).HasColumnName("AltoCm").HasPrecision(8, 2);
        });

        builder.Property(p => p.ValorDeclarado)
            .HasPrecision(10, 2);

        builder.Property(p => p.MontoFlete)
            .HasPrecision(10, 2);

        builder.Property(p => p.MontoSeguro)
            .HasPrecision(10, 2);

        builder.Property(p => p.MontoTotal)
            .HasPrecision(10, 2);

        builder.Property(p => p.DescripcionContenido)
            .HasMaxLength(300);

        builder.Property(p => p.Observaciones)
            .HasMaxLength(500);

        builder.Property(p => p.TipoServicio)
            .IsRequired();

        builder.Property(p => p.Estado)
            .IsRequired();

        builder.Property(p => p.EstadoPago)
            .IsRequired();

        // Relación con Motorizado
        builder.HasOne(p => p.Motorizado)
            .WithMany()
            .HasForeignKey(p => p.MotorizadoId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        // Relación con Trackings
        builder.HasMany(p => p.Trackings)
            .WithOne()
            .HasForeignKey(t => t.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}