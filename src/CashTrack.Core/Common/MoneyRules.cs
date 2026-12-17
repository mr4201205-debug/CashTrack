using CashTrack.Core.Exceptions;
namespace CashTrack.Core.Common;

//internal means only core can use this class; static avoids object creation to save memory
internal static class MoneyRules
{
    private const decimal MaxAmount = 9_999_999_99m;

    //money must be positive, have at most 2 decimal places and be under max amount

    public static decimal RequirePositiveAmount(decimal amount, string fieldName = "Amount")
    {
        if (amount <= 0)
        {
            throw new DomainException($"{fieldName}must be greater than zero");
        }
        if (decimal.Round(amount, 2) != amount)
        {
            throw new DomainException($"{fieldName} cannot have more than 2 decimal places");
        }
        if (amount > MaxAmount)
        {
            throw new DomainException($"{fieldName} is too large");
        }

        return amount;
    }

    //Must round up so 0.125 becomes 0.13 instead of 0.12.
    public static decimal RoundToCents(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}