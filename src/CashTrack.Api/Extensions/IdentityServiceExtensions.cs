using CashTrack.Infrastructure.Identity;
using CashTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

namespace CashTrack.Api.Extensions;

public static class IdentityServiceExtensions
{
    public static IServiceCollection AddCashTrackIdentity(this IServiceCollection services)
    {
        // AddIdentityCore registers only the user management pieces. AddIdentity would also
        // add cookie login and roles, which we do not want since we choose our own
        // session approach.
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;

                // Length over complexity. Maximum length is enforced in the request class.
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                // Lock the account for 15 minutes after 5 wrong passwords in a row.
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<CashTrackDbContext>()   // store users in SQL Server via EF Core
            .AddSignInManager();                              // gives us CheckPasswordSignInAsync

        // More iterations means each password guess costs an attacker more time.
        services.Configure<PasswordHasherOptions>(o => o.IterationCount = 210_000);

        // SignInManager needs the authentication system to exist. We configure
        // the real scheme (tokens or cookies) on Day 4.
        services.AddAuthentication();

        return services;
    }
}