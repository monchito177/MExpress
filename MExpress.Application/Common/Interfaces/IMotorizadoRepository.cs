using MExpress.Domain.Entities;
namespace MExpress.Application.Common.Interfaces;

public interface IMotorizadoRepository : IRepositoryBase<Motorizado>
{
    Task<Motorizado?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Motorizado>> GetDisponiblesAsync(CancellationToken cancellationToken = default);
}
