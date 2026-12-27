using CashTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;

namespace CashTrack.Tests.Api;

// WebApplicationFactory starts the real API inside the test process.
// IAsyncLifetime lets xUnit run the async setup before the first test and cleanup after the last.
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // A throwaway SQL Server in Docker. Testcontainers picks a random free port.
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    public async Task InitializeAsync()
    {
        await _sql.StartAsync();

        // Use a dedicated database name inside the container.
        var connectionString = new SqlConnectionStringBuilder(_sql.GetConnectionString())
        {
            InitialCatalog = "CashTrackTests"
        }.ConnectionString;

        // Program.cs reads ConnectionStrings:Default as soon as the app starts. An environment
        // variable (double underscore means a colon) is the most reliable way to supply it, and it
        // overrides user secrets, so these tests can never reach the dev database.
        Environment.SetEnvironmentVariable("ConnectionStrings__Default", connectionString);

        // Tests call the job classes directly, with a clock they choose. The timer stays off.
        Environment.SetEnvironmentVariable("Jobs__Enabled", "false");

        // The first use of Services builds and starts the app. Then the schema. 
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CashTrackDbContext>();
        await db.Database.MigrateAsync();
    }

    // Explicit interface implementation, because the base class has its own DisposeAsync.
    async Task IAsyncLifetime.DisposeAsync() => await _sql.DisposeAsync();
}