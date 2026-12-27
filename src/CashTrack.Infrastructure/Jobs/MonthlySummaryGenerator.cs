using CashTrack.Core.Entities;
using CashTrack.Core.Enums;
using CashTrack.Core.Summaries;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Infrastructure.Jobs;

// Creates the permanent summary for every (user, month) that is final and does not have one yet.
// This is the ONLY kind of code allowed to lift the Tenant filter: it works across all
// users and has no logged-in user. It lifts ONLY the Tenant filter, so soft-deleted
// expenses stay hidden and are not counted.
public class MonthlySummaryGenerator
{
    private readonly CashTrackDbContext _db;

    public MonthlySummaryGenerator(CashTrackDbContext db) => _db = db;

    // One row of the SQL result: totals for one (payment method, card, category) combination.
    private sealed record SpendRow(
        PaymentMethod PaymentMethod, Guid? CardId, Category Category,
        decimal Spent, decimal Cashback, int Count);

    // "nowUtc" is passed in, so tests can pretend it is any date. Returns how many summaries were created.
    public async Task<int> GenerateAsync(DateTime nowUtc, CancellationToken ct)
    {
        var (year, month) = SummaryPeriod.LatestFinalMonth(nowUtc);
        var cutoff = new DateOnly(year, month, 1).AddMonths(1);   

        // Catch-up style: find EVERY (user, month) with live expenses in a final month.
        var withExpenses = await _db.Expenses
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .Where(e => e.SpentOn < cutoff)
            .Select(e => new { e.UserId, e.SpentOn.Year, e.SpentOn.Month })
            .Distinct()
            .ToListAsync(ct);

        var alreadyDone = (await _db.MonthlySummaries
                .IgnoreQueryFilters([QueryFilterNames.Tenant])
                .Select(s => new { s.UserId, s.Year, s.Month })
                .ToListAsync(ct))
            .Select(s => (s.UserId, s.Year, s.Month))
            .ToHashSet();

        var created = 0;
        foreach (var item in withExpenses.OrderBy(x => x.Year).ThenBy(x => x.Month))
        {
            if (alreadyDone.Contains((item.UserId, item.Year, item.Month))) continue;

            ct.ThrowIfCancellationRequested();
            if (await CreateOneAsync(item.UserId, item.Year, item.Month, nowUtc, ct))
                created++;
        }

        return created;
    }

    private async Task<bool> CreateOneAsync(Guid userId, int year, int month, DateTime nowUtc, CancellationToken ct)
    {
        var start = new DateOnly(year, month, 1);
        var next = start.AddMonths(1);

        // The Tenant filter is lifted, so we do the filtering.
        var rows = await _db.Expenses.AsNoTracking()
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .Where(e => e.UserId == userId && e.SpentOn >= start && e.SpentOn < next)
            .GroupBy(e => new { e.PaymentMethod, e.CardId, e.Category })
            .Select(g => new SpendRow(
                g.Key.PaymentMethod, g.Key.CardId, g.Key.Category,
                g.Sum(e => e.Amount), g.Sum(e => e.CashbackAmount), g.Count()))
            .ToListAsync(ct);

        if (rows.Count == 0) return false;

        // Card names are copied into the summary, because the card may be archived later.
        var cardIds = rows.Where(r => r.CardId != null).Select(r => r.CardId!.Value).Distinct().ToList();
        var nicknames = await _db.Cards.AsNoTracking()
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .Where(c => c.UserId == userId && cardIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Nickname, ct);

        var budget = await _db.Budgets.AsNoTracking()
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .Where(b => b.UserId == userId && b.Year == year && b.Month == month)
            .Select(b => (decimal?)b.Amount)
            .FirstOrDefaultAsync(ct);

        var breakdown = new SummaryBreakdown(
            ByPaymentMethod: Enum.GetValues<PaymentMethod>()
                .Select(m => new PaymentMethodBreakdown(
                    m,
                    rows.Where(r => r.PaymentMethod == m).Sum(r => r.Spent),
                    rows.Where(r => r.PaymentMethod == m).Sum(r => r.Count)))
                .ToList(),
            ByCategory: rows.GroupBy(r => r.Category)
                .Select(g => new CategoryBreakdown(g.Key, g.Sum(r => r.Spent), g.Sum(r => r.Cashback)))
                .OrderByDescending(c => c.Spent)
                .ToList(),
            Cards: rows.Where(r => r.CardId != null)
                .GroupBy(r => r.CardId!.Value)
                .Select(g => new CardBreakdown(
                    g.Key,
                    nicknames.GetValueOrDefault(g.Key, "Unknown card"),
                    g.Sum(r => r.Spent), g.Sum(r => r.Cashback), g.Sum(r => r.Count)))
                .OrderByDescending(c => c.Spent)
                .ToList());

        var summary = MonthlySummary.Create(
            userId, year, month, budget,
            rows.Sum(r => r.Spent), rows.Sum(r => r.Cashback), rows.Sum(r => r.Count),
            breakdown.ToJson(), nowUtc);

        _db.MonthlySummaries.Add(summary);

        try
        {
            await _db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            // Another instance may have created this summary a moment ago. The unique index
            // rejected our duplicate, which is exactly what it is there for.
            _db.ChangeTracker.Clear();
            var exists = await _db.MonthlySummaries
                .IgnoreQueryFilters([QueryFilterNames.Tenant])
                .AnyAsync(s => s.UserId == userId && s.Year == year && s.Month == month, ct);

            if (exists) return false;
            throw;  
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }
}