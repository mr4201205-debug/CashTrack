using CashTrack.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CashTrack.Infrastructure.Identity;

namespace CashTrack.Infrastructure.Persistence.Configurations;

public class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("Cards");
        builder.HasKey(c => c.Id);

        // We create IDs in code, so EF must not try to generate them.
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Nickname).IsRequired().HasMaxLength(50);

        // Almost every query will be "this user's cards", so index UserId.
        builder.HasIndex(c => c.UserId);

        // One card has many rules. The rule holds the CardId foreign key.
        builder.HasMany(c => c.Rules)
               .WithOne()
               .HasForeignKey(r => r.CardId)
               .OnDelete(DeleteBehavior.Cascade);

        // Tell EF to fill the private _rules list directly instead of looking for a setter.
        builder.Navigation(c => c.Rules).UsePropertyAccessMode(PropertyAccessMode.Field);

        //Every row belongs to one user only.
        builder.HasOne<ApplicationUser>()
              .WithMany()
              .HasForeignKey(x => x.UserId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}