using CashTrack.Core.Entities;
using CashTrack.Core.Enums;

namespace CashTrack.Api.Contracts.Expenses;

public class CreateExpenseRequest
{
    public required decimal Amount { get; init; }
    public required PaymentMethod PaymentMethod { get; init; } //required means this property must be set.
    public required Category Category { get; init; }

    // The calendar day in the user's own time zone, sent as "2027-01-05".
    public required DateOnly SpentOn { get; init; }

    public string? Description { get; init; }

    // Required for Credit, and not allowed for Cash or Debit (the domain (Cashtrack.core) enforces this).
    public Guid? CardId { get; init; }
}

public record ExpenseResponse(
    Guid Id,
    decimal Amount,
    PaymentMethod PaymentMethod,
    Guid? CardId,
    Category Category,
    string? Description,
    DateOnly SpentOn,
    decimal CashbackRatePercent,
    decimal CashbackAmount)
{
    public static ExpenseResponse From(Expense e) => new(
        e.Id, e.Amount, e.PaymentMethod, e.CardId, e.Category,
        e.Description, e.SpentOn, e.CashbackRatePercent, e.CashbackAmount);
}