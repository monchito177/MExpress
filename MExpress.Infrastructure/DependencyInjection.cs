using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MExpress.Application.Common.Interfaces;
using MExpress.Infrastructure.Persistence.Repositories;
using MExpress.Infrastructure.Services;
using MExpress.Infrastructure.Jobs;

namespace MExpress.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Entity Framework Core ────────────────────────────
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
            )
        );

        // UnitOfWork
        services.AddScoped<IUnitOfWork>(sp =>
            sp.GetRequiredService<AppDbContext>());

        // ── Repositorios ─────────────────────────────────────
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IMotorizadoRepository, MotorizadoRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<ITarifaRepository, TarifaRepository>();

        // ── Servicios ────────────────────────────────────────
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<PedidoVencidoJob>();
        services.AddScoped<LimpiezaTrackingJob>();
        services.AddHttpContextAccessor();

        // ── SignalR ──────────────────────────────────────────
        services.AddSignalR();

        // ── Hangfire ─────────────────────────────────────────
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection"),
                new SqlServerStorageOptions
                {
                    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true
                }
            )
        );

        services.AddHangfireServer();

        return services;
    }
}