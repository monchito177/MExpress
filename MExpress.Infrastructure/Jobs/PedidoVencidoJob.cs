using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MExpress.Domain.Enums;

namespace MExpress.Infrastructure.Jobs;

public class PedidoVencidoJob
{
    private readonly AppDbContext _context;
    private readonly ILogger<PedidoVencidoJob> _logger;

    public PedidoVencidoJob(AppDbContext context, ILogger<PedidoVencidoJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    [AutomaticRetry(Attempts = 3)]
    public async Task EjecutarAsync()
    {
        var limite = DateTime.UtcNow.AddHours(-48);

        var pedidosVencidos = await _context.Pedidos
            .Where(p =>
                p.Estado == EstadoPedido.Registrado &&
                p.FechaRegistro < limite)
            .ToListAsync();

        foreach (var pedido in pedidosVencidos)
        {
            pedido.ActualizarEstado(
                EstadoPedido.Devuelto,
                "Pedido devuelto automáticamente por falta de recojo en 48 horas."
            );
        }

        if (pedidosVencidos.Count > 0)
        {
            await _context.SaveChangesAsync();
            _logger.LogInformation(
                "PedidoVencidoJob: {Count} pedidos marcados como devueltos.",
                pedidosVencidos.Count);
        }
    }
}