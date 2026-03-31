using MExpress.Domain.Entities;
using MExpress.Domain.Enums;

namespace MExpress.Application.Common.Interfaces;

public interface ITarifaRepository : IRepositoryBase<Tarifa>
{
    Task<Tarifa?> GetTarifaAsync(
        TipoServicio tipoServicio,
        string distritoOrigen,
        string distritoDestino,
        CancellationToken cancellationToken = default);
}
