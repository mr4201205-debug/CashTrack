using CashTrack.Api.Contracts.Dashboard;
using CashTrack.Api.Contracts.Summaries;
using CashTrack.Core.Entities;
using CashTrack.Core.Summaries;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Api.Services;

public class SummaryService : ISummaryService
{
    private readonly CashTrackDbContext _db;

    public SummaryService(CashTrackDbContext db) => _db = db;

    public async Task<IReadOnlyList<SummaryResponse>> ListAsync(CancellationToken ct)
    {
        // The tenant filter limits this to the logged-in user's summaries.
        var summaries = await _db.MonthlySummaries.AsNoTracking()
            .OrderByDescending(s => s.Year).ThenByDescending(s => s.Month)
            .ToListAsync(ct);

        return summaries.Select(ToResponse).ToList();
    }

    public async Task<SummaryResponse?> GetAsync(int year, int month, CancellationToken ct)
    {
        var summary = await _db.MonthlySummaries.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Year == year && s.Month == month, ct);

        return summary is null ? null : ToResponse(summary);
    }

    private static SummaryResponse ToResponse(MonthlySummary s)
    {
        var breakdown = SummaryBreakdown.FromJson(s.BreakdownJson);

        return new SummaryResponse(
            s.Year,
            s.Month,
            s.Budget,
            s.TotalSpent,
            s.Budget - s.TotalSpent,                              // Remaining, null without a budget
            s.Budget is not null && s.TotalSpent > s.Budget,      // IsOverBudget
            s.CashbackTotal,
            s.ExpenseCount,
            breakdown.ByPaymentMethod.Select(p => new PaymentMethodTotal(p.PaymentMethod, p.Spent, p.Count)).ToList(),
            breakdown.ByCategory.Select(c => new CategoryTotal(c.Category, c.Spent, c.Cashback)).ToList(),
            breakdown.Cards.Select(c => new SummaryCardResponse(c.CardId, c.Nickname, c.Spent, c.Cashback, c.Count)).ToList());
    }
}