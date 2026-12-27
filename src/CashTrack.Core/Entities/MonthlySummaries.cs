using CashTrack.Core.Exceptions;

namespace CashTrack.Core.Entities;

// A permanent snapshot of one user's month. 
public class MonthlySummary
{
    private MonthlySummary() { }   // for EF Core

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public int Year { get; private set; }
    public int Month { get; private set; }

    // The budget that was set for the month, or null if none was.
    public decimal? Budget { get; private set; }

    public decimal TotalSpent { get; private set; }
    public decimal CashbackTotal { get; private set; }
    public int ExpenseCount { get; private set; }

    // Serialized SummaryBreakdown (per payment method, category, and card).
    public string BreakdownJson { get; private set; } = "{}";

    public DateTime CreatedAtUtc { get; private set; }

    public static MonthlySummary Create(
        Guid userId, int year, int month, decimal? budget,
        decimal totalSpent, decimal cashbackTotal, int expenseCount,
        string breakdownJson, DateTime nowUtc)
    {
        if (userId == Guid.Empty) throw new DomainException("UserId is required.");
        if (month is < 1 or > 12) throw new DomainException("Month must be between 1 and 12.");
        if (year is < 2000 or > 2100) throw new DomainException("Year is out of range.");
        if (totalSpent < 0 || cashbackTotal < 0 || expenseCount < 0)
            throw new DomainException("Summary totals cannot be negative.");

        return new MonthlySummary
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Year = year,
            Month = month,
            Budget = budget,
            TotalSpent = totalSpent,
            CashbackTotal = cashbackTotal,
            ExpenseCount = expenseCount,
            BreakdownJson = breakdownJson,
            CreatedAtUtc = nowUtc
        };
    }
}