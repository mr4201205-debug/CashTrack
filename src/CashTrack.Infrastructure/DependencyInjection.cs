using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CashTrack.Infrastructure.Jobs;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CashTrack.Infrastructure;

public static class DependencyInjection
{
    // An extension method so the Api can write builder.Services.AddInfrastructure(...)
    // without knowing which database library we use inside.
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CashTrackDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }

    public static IServiceCollection AddCashTrackJobs(this IServiceCollection services, bool enabled, TimeSpan interval)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero);

        // The job classes are always registered, so tests and other hosts can call them directly.
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<MonthlySummaryGenerator>();
        services.AddScoped<DataPurgeService>();

        // The timer itself only runs when enabled.
        if (enabled)
        {
            services.AddSingleton(new JobSchedule(interval, StartupDelay: TimeSpan.FromSeconds(30)));
            services.AddHostedService<MaintenanceWorker>();
        }

        return services;
    }
}