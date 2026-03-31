using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Persistence.Configurations;

public class TrackingConfiguration : IEntityTypeConfiguration<Tracking>
{
    public void Configure(EntityTypeBuilder<Tracking> builder)
    {
        builder.ToTable("Trackings");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Descripcion)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(t => t.Estado)
            .IsRequired();

        builder.Property(t => t.FechaHora)
            .IsRequired();

        builder.HasIndex(t => t.PedidoId);
    }
}