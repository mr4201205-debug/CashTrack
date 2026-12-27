using CashTrack.Core.Entities;
using CashTrack.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashTrack.Infrastructure.Persistence.Configurations;

public class MonthlySummaryConfiguration : IEntityTypeConfiguration<MonthlySummary>
{
    public void Configure(EntityTypeBuilder<MonthlySummary> builder)
    {
        builder.ToTable("MonthlySummaries", t =>
        {
            t.HasCheckConstraint("CK_MonthlySummaries_Month", "[Month] BETWEEN 1 AND 12");
            t.HasCheckConstraint("CK_MonthlySummaries_Totals",
                "[TotalSpent] >= 0 AND [CashbackTotal] >= 0 AND [ExpenseCount] >= 0");
        });

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.Budget).HasColumnType("decimal(18,2)");
        builder.Property(s => s.TotalSpent).HasColumnType("decimal(18,2)");
        builder.Property(s => s.CashbackTotal).HasColumnType("decimal(18,2)");
        builder.Property(s => s.BreakdownJson).IsRequired();   // nvarchar(max)

        // The safety net that makes the job idempotent: one summary per user per month.
        builder.HasIndex(s => new { s.UserId, s.Year, s.Month }).IsUnique();

        builder.HasOne<ApplicationUser>()
               .WithMany()
               .HasForeignKey(s => s.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}