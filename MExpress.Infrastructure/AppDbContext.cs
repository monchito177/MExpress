using Microsoft.EntityFrameworkCore;
using MExpress.Application.Common.Interfaces;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure;

public class AppDbContext : DbContext, IUnitOfWork
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Motorizado> Motorizados => Set<Motorizado>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<Tracking> Trackings => Set<Tracking>();
    public DbSet<Tarifa> Tarifas => Set<Tarifa>();
    public DbSet<Ubigeo> Ubigeo => Set<Ubigeo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas las configuraciones Fluent API
        // de la carpeta Configurations/ automáticamente
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}