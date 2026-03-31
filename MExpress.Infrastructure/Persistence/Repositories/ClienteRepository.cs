using Microsoft.EntityFrameworkCore;
using MExpress.Application.Common.Interfaces;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Persistence.Repositories;

public class ClienteRepository : BaseRepository<Cliente>, IClienteRepository
{
    public ClienteRepository(AppDbContext context) : base(context) { }

    public async Task<Cliente?> GetByEmailAsync(
        string email, CancellationToken cancellationToken = default)
        => await _context.Clientes
            .FirstOrDefaultAsync(c => c.Email == email.ToLower().Trim(), cancellationToken);

    public async Task<bool> ExisteEmailAsync(
        string email, CancellationToken cancellationToken = default)
        => await _context.Clientes
            .AnyAsync(c => c.Email == email.ToLower().Trim(), cancellationToken);
}