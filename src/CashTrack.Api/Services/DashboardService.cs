using CashTrack.Api.Contracts.Dashboard;
using CashTrack.Core.Enums;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly CashTrackDbContext _db;

    public DashboardService(CashTrackDbContext db) => _db = db;

    // One row of the SQL result: the totals for one (payment method, card, category) combination.
    private sealed record SpendRow(
        PaymentMethod PaymentMethod, Guid? CardId, Category Category,
        decimal Spent, decimal Cashback, int Count);

    public async Task<DashboardResponse> GetAsync(int year, int month, CancellationToken ct)
    {
        var monthStart = new DateOnly(year, month, 1);
        var nextMonthStart = monthStart.AddMonths(1);

        // Query 1: let SQL Server do the adding. The tenant and soft-delete filters
        // are applied automatically, so only this user's live expenses are counted.
        var rows = await _db.Expenses.AsNoTracking()
            .Where(e => e.SpentOn >= monthStart && e.SpentOn < nextMonthStart)
            .GroupBy(e => new { e.PaymentMethod, e.CardId, e.Category })
            .Select(g => new SpendRow(
                g.Key.PaymentMethod,
                g.Key.CardId,
                g.Key.Category,
                g.Sum(e => e.Amount),
                g.Sum(e => e.CashbackAmount),
                g.Count()))
            .ToListAsync(ct);

        // Query 2: the budget for this month, or null if none was set.
        var budget = await _db.Budgets.AsNoTracking()
            .Where(b => b.Year == year && b.Month == month)
            .Select(b => (decimal?)b.Amount)
            .FirstOrDefaultAsync(ct);

        // Query 3: this user's cards (at most 25).
        var cards = await _db.Cards.AsNoTracking().OrderBy(c => c.Nickname).ToListAsync(ct);

        var totalSpent = rows.Sum(r => r.Spent);
        var cashbackTotal = rows.Sum(r => r.Cashback);

        decimal? remaining = budget - totalSpent;   // stays null when budget is null
        decimal? percentUsed = budget is null
            ? null
            : Math.Round(totalSpent / budget.Value * 100m, 1, MidpointRounding.AwayFromZero);

        // Always return all three payment methods, with zeros, so the UI never sees a gap.
        var byPaymentMethod = Enum.GetValues<PaymentMethod>()
            .Select(method =>
            {
                var matching = rows.Where(r => r.PaymentMethod == method).ToList();
                return new PaymentMethodTotal(method, matching.Sum(r => r.Spent), matching.Sum(r => r.Count));
            })
            .ToList();

        // Credit cards: every active card, plus archived cards that still had spending this month.
        var creditCards = new List<CardSummary>();
        foreach (var card in cards)
        {
            var mine = rows.Where(r => r.CardId == card.Id).ToList();
            if (card.IsArchived && mine.Count == 0) continue;

            creditCards.Add(new CardSummary(
                card.Id,
                card.Nickname,
                card.IsArchived,
                mine.Sum(r => r.Spent),
                mine.Sum(r => r.Cashback),
                mine.Sum(r => r.Count),
                ToCategoryTotals(mine)));
        }

        return new DashboardResponse(
            year,
            month,
            budget,
            totalSpent,
            remaining,
            percentUsed,
            IsOverBudget: budget is not null && totalSpent > budget,
            cashbackTotal,
            byPaymentMethod,
            ToCategoryTotals(rows),
            creditCards);
    }

    // Groups rows by category, adds them up, and puts the biggest category first.
    private static List<CategoryTotal> ToCategoryTotals(IEnumerable<SpendRow> rows) =>
        rows.GroupBy(r => r.Category)
            .Select(g => new CategoryTotal(g.Key, g.Sum(r => r.Spent), g.Sum(r => r.Cashback)))
            .OrderByDescending(c => c.Spent)
            .ThenBy(c => c.Category)
            .ToList();
}