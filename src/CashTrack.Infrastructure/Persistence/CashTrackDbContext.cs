using CashTrack.Core.Entities;
using CashTrack.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Infrastructure.Persistence;

// The DbContext is the session with the database (per https request).
// Each DbSet is a table we can query.
public class CashTrackDbContext : IdentityUserContext<ApplicationUser, Guid>
{
    public CashTrackDbContext(DbContextOptions<CashTrackDbContext> options) : base(options) { }

    public DbSet<Card> Cards => Set<Card>();
    public DbSet<CardCashbackRule> CardCashbackRules => Set<CardCashbackRule>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Budget> Budgets => Set<Budget>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);
        // Finds every IEntityTypeConfiguration class in this project (the files below)
        // and applies it, so mapping details stay out of this method.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CashTrackDbContext).Assembly);
    }
}