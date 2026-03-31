using Hangfire;

namespace MExpress.Infrastructure.Jobs;

public static class JobsRegistration
{
    public static void RegistrarJobs()
    {
        // Verificar pedidos vencidos — cada 6 horas
        RecurringJob.AddOrUpdate<PedidoVencidoJob>(
            "pedidos-vencidos",
            job => job.EjecutarAsync(),
            "0 */6 * * *"
        );

        // Limpiar trackings antiguos — cada domingo a medianoche
        RecurringJob.AddOrUpdate<LimpiezaTrackingJob>(
            "limpieza-tracking",
            job => job.EjecutarAsync(),
            "0 0 * * 0"
        );
    }
}