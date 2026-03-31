using Microsoft.EntityFrameworkCore;
using MExpress.Application.Common.Interfaces;
using MExpress.Domain.Entities;
using MExpress.Domain.Enums;

namespace MExpress.Infrastructure.Persistence.Repositories;

public class TarifaRepository : BaseRepository<Tarifa>, ITarifaRepository
{
    public TarifaRepository(AppDbContext context) : base(context) { }

    public async Task<Tarifa?> GetTarifaAsync(
        TipoServicio tipoServicio,
        string distritoOrigen,
        string distritoDestino,
        CancellationToken cancellationToken = default)
        => await _context.Tarifas
            .FirstOrDefaultAsync(t =>
                    t.TipoServicio == tipoServicio &&
                    t.DistritoOrigen == distritoOrigen.Trim().ToUpper() &&
                    t.DistritoDestino == distritoDestino.Trim().ToUpper() &&
                    t.Activo,
                cancellationToken);
}