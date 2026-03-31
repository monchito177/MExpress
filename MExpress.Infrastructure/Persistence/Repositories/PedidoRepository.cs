using Microsoft.EntityFrameworkCore;
using MExpress.Application.Common.Interfaces;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Persistence.Repositories;

public class PedidoRepository : BaseRepository<Pedido>, IPedidoRepository
{
    public PedidoRepository(AppDbContext context) : base(context) { }

    public async Task<Pedido?> GetByCodigoTrackingAsync(
        string codigoTracking, CancellationToken cancellationToken = default)
        => await _context.Pedidos
            .Include(p => p.Trackings)
            .Include(p => p.Motorizado)
            .Include(p => p.Cliente)
            .FirstOrDefaultAsync(p => p.CodigoTracking == codigoTracking, cancellationToken);

    public async Task<IReadOnlyList<Pedido>> GetByClienteIdAsync(
        Guid clienteId, CancellationToken cancellationToken = default)
        => await _context.Pedidos
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.FechaRegistro)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Pedido>> GetByMotorizadoIdAsync(
        Guid motorizadoId, CancellationToken cancellationToken = default)
        => await _context.Pedidos
            .Where(p => p.MotorizadoId == motorizadoId)
            .OrderByDescending(p => p.FechaRegistro)
            .ToListAsync(cancellationToken);
}