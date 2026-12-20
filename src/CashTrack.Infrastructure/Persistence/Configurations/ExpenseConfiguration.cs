using CashTrack.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CashTrack.Infrastructure.Identity;

namespace CashTrack.Infrastructure.Persistence.Configurations;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses", t =>
        {
            t.HasCheckConstraint("CK_Expenses_Amount_Positive", "[Amount] > 0");

            // Credit expenses must have a card, and all other payment methods must not.
            t.HasCheckConstraint("CK_Expenses_Card_Matches_Method",
                "([PaymentMethod] = 'Credit' AND [CardId] IS NOT NULL) OR ([PaymentMethod] <> 'Credit' AND [CardId] IS NULL)");
        });

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        // Money columns: exact decimals, never float.
        builder.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.CashbackAmount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.CashbackRatePercent).HasColumnType("decimal(5,2)");

        builder.Property(e => e.PaymentMethod).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(e => e.Category).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(200);

        // Optional link to a card. Restrict means a card with expenses can't be
        // deleted from the database; we archive cards instead.
        builder.HasOne<Card>()
               .WithMany()
               .HasForeignKey(e => e.CardId)
               .OnDelete(DeleteBehavior.Restrict);

        // The dashboard's main query is "this user's expenses in a date range".
        builder.HasIndex(e => new { e.UserId, e.SpentOn });

        //Every row belongs to one user only.
        builder.HasOne<ApplicationUser>()
              .WithMany()
              .HasForeignKey(x => x.UserId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}