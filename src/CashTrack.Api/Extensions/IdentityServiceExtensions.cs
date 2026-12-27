using CashTrack.Infrastructure.Identity;
using CashTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using CashTrack.Api.Services;
using CashTrack.Core.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CashTrack.Api.Extensions;

//This class configures user accounts, password and lockout rules, hardened cookie sessions,
//and default-deny authentication for the API.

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

        // SignInManager needs the authentication system to exist.
        services
            .AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();

        // Rechecks the user's security stamp on each cookie. Changing a password changes
        // the stamp, so old sessions die within this interval. TryAdd is harmless if
        // it is already registered.
        services.TryAddScoped<ISecurityStampValidator, SecurityStampValidator<ApplicationUser>>();
        services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(5));

        services.ConfigureApplicationCookie(options =>
        {
            // "__Host-" is a browser-enforced prefix: the cookie must be Secure,
            // must apply to the whole site, and cannot be set by a subdomain.
            options.Cookie.Name = "__Host-cashtrack";
            options.Cookie.Path = "/";
            options.Cookie.HttpOnly = true;                                  // JavaScript cannot read it
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;         // HTTPS only
            options.Cookie.SameSite = SameSiteMode.Strict;                   // never sent on cross-site requests

            options.ExpireTimeSpan = TimeSpan.FromDays(7);                  // idle timeout
            options.SlidingExpiration = true;

            // An API should answer 401 or 403, not redirect to a login page.
            // We set properties on the existing Events object so we do not remove
            // the security stamp check Identity already attached.
            options.Events.OnRedirectToLogin = ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };
            options.Events.OnRedirectToAccessDenied = ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });

        // Secure by default: every endpoint requires a logged-in user unless it carries
        // [AllowAnonymous]. A forgotten attribute now fails safely instead of exposing data.
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpContextCurrentUser>();


        return services;
    }
}