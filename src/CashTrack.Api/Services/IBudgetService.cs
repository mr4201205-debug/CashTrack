using CashTrack.Api.Contracts.Budgets;

namespace CashTrack.Api.Services;

public interface IBudgetService
{
    Task<BudgetResponse?> GetAsync(int year, int month, CancellationToken ct);
    Task<BudgetResponse> SetAsync(int year, int month, decimal amount, CancellationToken ct);
}