using CashTrack.Api.Contracts.Expenses;

namespace CashTrack.Api.Services;

public interface IExpenseService
{
    Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request, CancellationToken ct);
    Task<ExpenseResponse?> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<ExpenseResponse>> ListByMonthAsync(int year, int month, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
    Task<ExpenseResponse?> RestoreAsync(Guid id, CancellationToken ct);
}