using CashTrack.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashTrack.Infrastructure.Persistence.Configurations;

public class CardCashbackRuleConfiguration : IEntityTypeConfiguration<CardCashbackRule>
{
    public void Configure(EntityTypeBuilder<CardCashbackRule> builder)
    {
        // The check constraint makes the database itself refuse a 150% rate.
        builder.ToTable("CardCashbackRules", t =>
            t.HasCheckConstraint("CK_CardCashbackRules_Rate", "[RatePercent] >= 0 AND [RatePercent] <= 100"));

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        // Store the enum as text ("Gas") instead of a number.
        builder.Property(r => r.Category).HasConversion<string>().HasMaxLength(20).IsRequired();

        // 3 digits before the decimal point, 2 after: 100.00 is the maximum.
        builder.Property(r => r.RatePercent).HasColumnType("decimal(5,2)");

        // A card can have only one rule per category.
        builder.HasIndex(r => new { r.CardId, r.Category }).IsUnique();
    }
}