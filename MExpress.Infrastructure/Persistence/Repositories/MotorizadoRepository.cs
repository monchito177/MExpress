using Microsoft.EntityFrameworkCore;
using MExpress.Application.Common.Interfaces;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Persistence.Repositories;

public class MotorizadoRepository : BaseRepository<Motorizado>, IMotorizadoRepository
{
    public MotorizadoRepository(AppDbContext context) : base(context) { }

    public async Task<Motorizado?> GetByEmailAsync(
        string email, CancellationToken cancellationToken = default)
        => await _context.Motorizados
            .FirstOrDefaultAsync(m => m.Email == email.ToLower().Trim(), cancellationToken);

    public async Task<IReadOnlyList<Motorizado>> GetDisponiblesAsync(
        CancellationToken cancellationToken = default)
        => await _context.Motorizados
            .Where(m => m.Disponible && m.Activo)
            .ToListAsync(cancellationToken);
}