using CashTrack.Api.Contracts.Dashboard;

namespace CashTrack.Api.Contracts.Summaries;

public record SummaryCardResponse(Guid CardId, string Nickname, decimal Spent, decimal Cashback, int Count);

public record SummaryResponse(
    int Year,
    int Month,
    decimal? Budget,
    decimal TotalSpent,
    decimal? Remaining,
    bool IsOverBudget,
    decimal CashbackTotal,
    int ExpenseCount,
    IReadOnlyList<PaymentMethodTotal> ByPaymentMethod,
    IReadOnlyList<CategoryTotal> ByCategory,
    IReadOnlyList<SummaryCardResponse> Cards);