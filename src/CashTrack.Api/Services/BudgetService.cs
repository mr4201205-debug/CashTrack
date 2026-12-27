using CashTrack.Api.Contracts.Budgets;
using CashTrack.Core.Abstractions;
using CashTrack.Core.Entities;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Api.Services;

//This class' job is to coordinate the workflow: it queries or saves Budget records through CashTrackDbContext,
//attaches the current UserId,and converts the internal Budget entity into a safe BudgetResponse DTO for the API.

public class BudgetService : IBudgetService
{
    private readonly CashTrackDbContext _db;
    private readonly ICurrentUser _currentUser;

    public BudgetService(CashTrackDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    private Guid UserId => _currentUser.UserId
        ?? throw new InvalidOperationException("No authenticated user.");

    public async Task<BudgetResponse?> GetAsync(int year, int month, CancellationToken ct)
    {
        var budget = await _db.Budgets.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Year == year && b.Month == month, ct);

        return budget is null ? null : ToResponse(budget);
    }

    // "Upsert": create the budget for this month, or change it if it exists.
    public async Task<BudgetResponse> SetAsync(int year, int month, decimal amount, CancellationToken ct)
    {
        var budget = await _db.Budgets.FirstOrDefaultAsync(b => b.Year == year && b.Month == month, ct);

        if (budget is null)
        {
            budget = Budget.Create(UserId, year, month, amount);
            _db.Budgets.Add(budget);
        }
        else
        {
            budget.ChangeAmount(amount);
        }

        await _db.SaveChangesAsync(ct);
        return ToResponse(budget);
    }

    private static BudgetResponse ToResponse(Budget b) => new(b.Year, b.Month, b.Amount);
}