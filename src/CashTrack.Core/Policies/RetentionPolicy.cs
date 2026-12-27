namespace CashTrack.Core.Policies;

// One home for the data-lifetime rules, so the API and the jobs cannot disagree.
public static class RetentionPolicy
{
    // How long after deleting an expense the user can still restore it.
    public static readonly TimeSpan SoftDeleteRestoreWindow = TimeSpan.FromDays(7);

    // Raw expenses older than this are removed (their monthly summary stays).
    public const int ExpenseRetentionYears = 2;
}