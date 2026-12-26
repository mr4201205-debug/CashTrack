using CashTrack.Core.Common;
using CashTrack.Core.Enums;
using CashTrack.Core.Exceptions;

namespace CashTrack.Core.Entities;

public class Expense
{
    private Expense() { } //for EF core

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }

    //only set for credit expense... ? is to allow null cardid
    public Guid? CardId { get; private set; }

    public Category Category { get; private set; }
    public string? Description { get; private set; }

   //the calendar day in the USER's timezone (sent by client)
    public DateOnly SpentOn { get; private set; }

    //snapshot of the rate and the cashback at the time of purchase
    //changing card's rate later wont rewrite history
    public decimal CashbackRatePercent { get; private set; }
    public decimal CashbackAmount {  get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    //soft delete: the row stays recoverable for a short window, then a job purges it.
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }

    public static Expense Create(
        Guid userId,
        decimal amount,
        PaymentMethod paymentMethod,
        Category category,
        DateOnly spentOn,
        string? description,
        Card? card
        
        )
    {

        Guid? cardId = null;
        decimal ratePercent = 0;

        if (userId == Guid.Empty)
            throw new DomainException("UserId is required.");

        MoneyRules.RequirePositiveAmount( amount, "Amount");

        if (paymentMethod == PaymentMethod.Credit)
        {
            if (card is null)
                throw new DomainException("A credit card expense needs a card.");

            // A user can only use their own cards. The message is vague on purpose,
            // so it does not reveal that someone else's card exists.
            if (card.UserId != userId)
                throw new DomainException("Card not found.");

            if (card.IsArchived)
                throw new DomainException("This card is archived.");

            cardId = card.Id;
            ratePercent = card.GetCardCashbackRatePercent(category);
        }
        else if (card is not null)
        {
            throw new DomainException("Only credit card expenses can have a card");
        }

        var cleanDescription = string.IsNullOrWhiteSpace(description) ? null : description;
        if (cleanDescription is { Length: > 200 })
            throw new DomainException("Description cannot be longer than 200 characters");

        return new Expense
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Amount = amount,
            PaymentMethod = paymentMethod,
            CardId = cardId,
            Category = category,
            Description = cleanDescription,
            SpentOn = spentOn,
            CashbackRatePercent = ratePercent,
            CashbackAmount = MoneyRules.RoundToCents(amount * ratePercent / 100m),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Delete(DateTime utcNow)
    {
        if (IsDeleted) return;   // deleting twice is harmless
        IsDeleted = true;
        DeletedAtUtc = utcNow;
    }

    // Undoes a soft delete. The service decides whether the recovery window has passed.
    public void Restore()
    {
        IsDeleted = false;
        DeletedAtUtc = null;
    }

}