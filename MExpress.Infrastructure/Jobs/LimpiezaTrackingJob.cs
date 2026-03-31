using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MExpress.Infrastructure.Jobs;

public class LimpiezaTrackingJob
{
    private readonly AppDbContext _context;
    private readonly ILogger<LimpiezaTrackingJob> _logger;

    public LimpiezaTrackingJob(AppDbContext context, ILogger<LimpiezaTrackingJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    [AutomaticRetry(Attempts = 2)]
    public async Task EjecutarAsync()
    {
        var limite = DateTime.UtcNow.AddDays(-90);

        var trackingsAntiguos = await _context.Trackings
            .Where(t => t.FechaHora < limite)
            .ToListAsync();

        if (trackingsAntiguos.Count > 0)
        {
            _context.Trackings.RemoveRange(trackingsAntiguos);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "LimpiezaTrackingJob: {Count} registros de tracking eliminados.",
                trackingsAntiguos.Count);
        }
    }
}