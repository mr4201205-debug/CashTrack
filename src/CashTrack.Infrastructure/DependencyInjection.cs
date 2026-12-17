using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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
}