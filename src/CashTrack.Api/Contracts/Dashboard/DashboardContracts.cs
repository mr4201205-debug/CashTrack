using CashTrack.Core.Enums;

namespace CashTrack.Api.Contracts.Dashboard;

public record PaymentMethodTotal(PaymentMethod PaymentMethod, decimal Spent, int Count);

// Used for the overall breakdown and for each card's breakdown.
public record CategoryTotal(Category Category, decimal Spent, decimal Cashback);

public record CardSummary(
    Guid CardId,
    string Nickname,
    bool IsArchived,
    decimal Spent,
    decimal Cashback,
    int Count,
    IReadOnlyList<CategoryTotal> Categories);

public record DashboardResponse(
    int Year,
    int Month,
    decimal? Budget,            // null when no budget is set for the month
    decimal TotalSpent,
    decimal? Remaining,         // negative when over budget
    decimal? PercentUsed,       // 24.5 means 24.5%
    bool IsOverBudget,
    decimal CashbackTotal,
    IReadOnlyList<PaymentMethodTotal> ByPaymentMethod,
    IReadOnlyList<CategoryTotal> ByCategory,
    IReadOnlyList<CardSummary> CreditCards);