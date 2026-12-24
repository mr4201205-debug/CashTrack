using CashTrack.Core.Enums;
using CashTrack.Core.Exceptions;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace CashTrack.Core.Entities;


public class CardCashbackRule
{
    private CardCashbackRule() { }
    public Guid Id { get; private set; } //Guid = unique identifier unlike id = 1, id = 2...
    
    // The owner. Copied from the card so the tenant filter can protect this table directly.
    public Guid UserId { get; private set; }
    public Guid CardId { get; private set; }
    public Category Category { get; private set; } 

    //5.00 means 5 percent and not 0.05
    public decimal RatePercent { get; private set; }

    private static decimal ValidateRate(decimal ratePercent)
    {
        if (ratePercent < 0 || ratePercent > 100)
            throw new DomainException("Cashback rate must be between 0 and 100");

        if (decimal.Round(ratePercent, 2) != ratePercent)
            throw new DomainException("Cashback rate cannot have more than 2 decimal places");

        return ratePercent;
    }

    internal static CardCashbackRule Create(Guid userId, Guid cardId, Category category, decimal ratePercent)
    {
        return new CardCashbackRule
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            CardId = cardId,
            Category = category,
            RatePercent = ValidateRate(ratePercent)
        };
    }

    internal void UpdateRate(decimal ratePercent)
    {
        RatePercent = ValidateRate(ratePercent);
    }

}