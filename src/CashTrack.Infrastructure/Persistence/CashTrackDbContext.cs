using CashTrack.Core.Entities;
using CashTrack.Core.Abstractions;
using CashTrack.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Infrastructure.Persistence;

// The DbContext is the session with the database (per https request).
// Each DbSet is a table we can query.
public class CashTrackDbContext : IdentityUserContext<ApplicationUser, Guid>
{
    private readonly ICurrentUser _currentUser;

    // EF Core reads this property on every query to get the logged-in user's ID
    private Guid? CurrentUserId => _currentUser.UserId;


    // A new DbContext is created per request, and ICurrentUser is resolved for that request (after every https request
    // it throws them away)

    public CashTrackDbContext(DbContextOptions<CashTrackDbContext> options, ICurrentUser currentUser)
            : base(options)
    {
        _currentUser = currentUser;
    }
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<CardCashbackRule> CardCashbackRules => Set<CardCashbackRule>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<MonthlySummary> MonthlySummaries => Set<MonthlySummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);
        // Finds every IEntityTypeConfiguration class in this project (the files below)
        // and applies it, so mapping details stay out of this method.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CashTrackDbContext).Assembly);

        // Every user-owned table gets the tenant filter. If you add a new
        // user-owned table, add its filter here (Day 7 adds a test that checks this).
        modelBuilder.Entity<Card>()
            .HasQueryFilter(QueryFilterNames.Tenant, c => c.UserId == CurrentUserId);

        modelBuilder.Entity<CardCashbackRule>()
            .HasQueryFilter(QueryFilterNames.Tenant, r => r.UserId == CurrentUserId);

        modelBuilder.Entity<Budget>()
            .HasQueryFilter(QueryFilterNames.Tenant, b => b.UserId == CurrentUserId);

        modelBuilder.Entity<Expense>()
            .HasQueryFilter(QueryFilterNames.Tenant, e => e.UserId == CurrentUserId)
            .HasQueryFilter(QueryFilterNames.SoftDelete, e => !e.IsDeleted);

        modelBuilder.Entity<MonthlySummary>()
            .HasQueryFilter(QueryFilterNames.Tenant, s => s.UserId == CurrentUserId);
    }
}