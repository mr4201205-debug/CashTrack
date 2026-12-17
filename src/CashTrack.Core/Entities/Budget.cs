using CashTrack.Core.Common;
using CashTrack.Core.Exceptions;

namespace CashTrack.Core.Entities;

// One budget amount per user per calendar month.
public class Budget
{
    private Budget() { }   // for EF Core

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public int Year { get; private set; }
    public int Month { get; private set; }
    public decimal Amount { get; private set; }

    public static Budget Create(Guid userId, int year, int month, decimal amount)
    {
        if (userId == Guid.Empty)
            throw new DomainException("UserId is required.");
        if (month is < 1 or > 12)
            throw new DomainException("Month must be between 1 and 12.");
        if (year is < 2000 or > 2100)
            throw new DomainException("Year is out of range.");

        return new Budget
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Year = year,
            Month = month,
            Amount = MoneyRules.RequirePositiveAmount(amount, "Budget")
        };
    }

    public void ChangeAmount(decimal amount) =>
        Amount = MoneyRules.RequirePositiveAmount(amount, "Budget");
}