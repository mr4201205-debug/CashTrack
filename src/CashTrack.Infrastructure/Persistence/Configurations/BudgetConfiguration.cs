using CashTrack.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CashTrack.Infrastructure.Identity;

namespace CashTrack.Infrastructure.Persistence.Configurations;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("Budgets", t =>
        {
            t.HasCheckConstraint("CK_Budgets_Month", "[Month] BETWEEN 1 AND 12");
            t.HasCheckConstraint("CK_Budgets_Amount_Positive", "[Amount] > 0");
        });

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        builder.Property(b => b.Amount).HasColumnType("decimal(18,2)");

        // One budget per user per month.
        builder.HasIndex(b => new { b.UserId, b.Year, b.Month }).IsUnique();

        //Every row belongs to one user only.
        builder.HasOne<ApplicationUser>()
              .WithMany()
              .HasForeignKey(x => x.UserId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}