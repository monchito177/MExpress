using MExpress.Domain.Entities;

namespace MExpress.Application.Common.Interfaces;

public interface IPedidoRepository : IRepositoryBase<Pedido>
{
    Task<Pedido?> GetByCodigoTrackingAsync(string codigoTracking, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Pedido>> GetByClienteIdAsync(Guid clienteId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Pedido>> GetByMotorizadoIdAsync(Guid motorizadoId, CancellationToken cancellationToken = default);
}
