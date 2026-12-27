using CashTrack.Api.Contracts.Expenses;
using CashTrack.Core.Abstractions;
using CashTrack.Core.Entities;
using CashTrack.Core.Exceptions;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using CashTrack.Core.Policies;

namespace CashTrack.Api.Services;

public class ExpenseService : IExpenseService
{
    // Abuse limit, counted per user per calendar month.
    private const int MaxExpensesPerMonth = 1000;

    

    private readonly CashTrackDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;

    public ExpenseService(CashTrackDbContext db, ICurrentUser currentUser, TimeProvider time)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
    }

    private Guid UserId => _currentUser.UserId
        ?? throw new InvalidOperationException("No authenticated user.");

    public async Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request, CancellationToken ct)
    {
        await EnsureMonthIsOpenAsync(request.SpentOn, ct);

        // 1. Abuse limit. We count soft-deleted rows too, otherwise an add-and-delete loop
        //    could grow the table without bound. Only the SoftDelete filter is lifted:
        //    the Tenant filter still limits the count to this user's rows.
        var monthStart = new DateOnly(request.SpentOn.Year, request.SpentOn.Month, 1);
        var nextMonthStart = monthStart.AddMonths(1);

        var usedThisMonth = await _db.Expenses
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .CountAsync(e => e.SpentOn >= monthStart && e.SpentOn < nextMonthStart, ct);

        if (usedThisMonth >= MaxExpensesPerMonth)
            throw new DomainException($"You can add at most {MaxExpensesPerMonth} expenses per month.");

        // 2. Load the card, if one was named. The tenant filter means another user's
        //    card is simply not found, with the same message as a card that never existed.
        Card? card = null;
        if (request.CardId is Guid cardId)
        {
            card = await _db.Cards.Include(c => c.Rules).FirstOrDefaultAsync(c => c.Id == cardId, ct)
                   ?? throw new DomainException("Card not found.");
        }

        // 3. The domain method checks the rules (credit needs a card, cash must not have one)
        //    and calculates the cashback from the card's rules.
        var expense = Expense.Create(
            UserId,
            request.Amount,
            request.PaymentMethod,
            request.Category,
            request.SpentOn,
            request.Description,
            card);

        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync(ct);

        return ExpenseResponse.From(expense);
    }

    public async Task<ExpenseResponse?> GetAsync(Guid id, CancellationToken ct)
    {
        var expense = await _db.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);
        return expense is null ? null : ExpenseResponse.From(expense);
    }

    public async Task<IReadOnlyList<ExpenseResponse>> ListByMonthAsync(int year, int month, CancellationToken ct)
    {
        var monthStart = new DateOnly(year, month, 1);
        var nextMonthStart = monthStart.AddMonths(1);

        // Uses the (UserId, SpentOn) index. Deleted rows are hidden by the SoftDelete filter.
        var expenses = await _db.Expenses.AsNoTracking()
            .Where(e => e.SpentOn >= monthStart && e.SpentOn < nextMonthStart)
            .OrderByDescending(e => e.SpentOn)
            .ThenByDescending(e => e.CreatedAtUtc)
            .ToListAsync(ct);

        return expenses.Select(ExpenseResponse.From).ToList();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        // A deleted expense is invisible here, so deleting twice returns "not found".
        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (expense is null) return false;

        await EnsureMonthIsOpenAsync(expense.SpentOn, ct);

        expense.Delete(_time.GetUtcNow().UtcDateTime);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<ExpenseResponse?> RestoreAsync(Guid id, CancellationToken ct)
    {
        // Lift ONLY the soft-delete filter so deleted rows are visible.
        // A bare IgnoreQueryFilters() here would also lift the Tenant filter
        // and let users restore other people's expenses.
        var expense = await _db.Expenses
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .FirstOrDefaultAsync(e => e.Id == id && e.IsDeleted, ct);

        if (expense is null) return null;

        var deletedAt = expense.DeletedAtUtc ?? DateTime.MinValue;
        if (_time.GetUtcNow().UtcDateTime - deletedAt > RetentionPolicy.SoftDeleteRestoreWindow)
            return null;   // too late: treated as "not found"

        await EnsureMonthIsOpenAsync(expense.SpentOn, ct);

        expense.Restore();
        await _db.SaveChangesAsync(ct);

        return ExpenseResponse.From(expense);
    }

    // A month that already has a saved summary is final. Changing its expenses would make
    // the summary wrong, so we refuse. The tenant filter limits the check to this user.
    private async Task EnsureMonthIsOpenAsync(DateOnly date, CancellationToken ct)
    {
        var closed = await _db.MonthlySummaries
            .AnyAsync(s => s.Year == date.Year && s.Month == date.Month, ct);

        if (closed)
            throw new DomainException("That month is closed. Its summary has been saved and can no longer change.");
    }
}