using CashTrack.Core.Policies;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Infrastructure.Jobs;

public record PurgeResult(int SoftDeletedRemoved, int ExpiredRemoved);

// Permanently removes data that has outlived its purpose. Like the summary generator, it
// works across all users and lifts the query filters on purpose because it must
// see soft-deleted rows.
public class DataPurgeService
{
    private readonly CashTrackDbContext _db;

    public DataPurgeService(CashTrackDbContext db) => _db = db;

    public async Task<PurgeResult> PurgeAsync(DateTime nowUtc, CancellationToken ct)
    {
        // 1. Expenses deleted longer ago than the undo window can no longer be restored.
        //    ExecuteDeleteAsync runs one DELETE statement in SQL, without loading rows.
        var deletedCutoff = nowUtc - RetentionPolicy.SoftDeleteRestoreWindow;
        var softDeleted = await _db.Expenses
            .IgnoreQueryFilters()
            .Where(e => e.IsDeleted && e.DeletedAtUtc < deletedCutoff)
            .ExecuteDeleteAsync(ct);

        // 2. Expenses older than the retention period, but ONLY if their month has a summary.
        //    If a summary is missing (for example it failed), the raw data stays. We never
        //    destroy data before the thing that replaces it exists.
        var retentionCutoff = DateOnly.FromDateTime(nowUtc).AddYears(-RetentionPolicy.ExpenseRetentionYears);
        var expired = await _db.Expenses
            .IgnoreQueryFilters()
            .Where(e => e.SpentOn < retentionCutoff)
            .Where(e => _db.MonthlySummaries.IgnoreQueryFilters().Any(s =>
                s.UserId == e.UserId && s.Year == e.SpentOn.Year && s.Month == e.SpentOn.Month))
            .ExecuteDeleteAsync(ct);

        return new PurgeResult(softDeleted, expired);
    }
}