using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CashTrack.Infrastructure.Jobs;

//Runs continuously in the background while the app is up, waking up on a timer to generate
//final monthly summaries and purge expired expenses in isolated DI (Dependency Injection) scopes.


public record JobSchedule(TimeSpan Interval, TimeSpan StartupDelay);

// A BackgroundService starts with the application and stops when it shuts down.
public class MaintenanceWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly JobSchedule _schedule;
    private readonly TimeProvider _time;
    private readonly ILogger<MaintenanceWorker> _logger;

    public MaintenanceWorker(
        IServiceScopeFactory scopes, JobSchedule schedule, TimeProvider time, ILogger<MaintenanceWorker> logger)
    {
        _scopes = scopes;
        _schedule = schedule;
        _time = time;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            // The first await hands control back, so application startup is never blocked by us.
            await Task.Delay(_schedule.StartupDelay, stoppingToken);

            using var timer = new PeriodicTimer(_schedule.Interval);
            do
            {
                await RunOnceAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown. Nothing to do.
        }
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        try
        {
            // DbContext is scoped, so each run gets its own scope and its own DbContext.
            using var scope = _scopes.CreateScope();
            var now = _time.GetUtcNow().UtcDateTime;

            var created = await scope.ServiceProvider
                .GetRequiredService<MonthlySummaryGenerator>().GenerateAsync(now, ct);
            var purge = await scope.ServiceProvider
                .GetRequiredService<DataPurgeService>().PurgeAsync(now, ct);

            // Counts only. We never log amounts, descriptions, or user details.
            _logger.LogInformation(
                "Maintenance run finished. Summaries created: {Created}. Expired deletes removed: {SoftDeleted}. Old expenses removed: {Expired}.",
                created, purge.SoftDeletedRemoved, purge.ExpiredRemoved);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;   // shutting down
        }
        catch (Exception ex)
        {
            // One failed run must not stop the worker. Every step is idempotent, so the next run just retries.
            _logger.LogError(ex, "Maintenance run failed. It will be retried on the next run.");
        }
    }
}