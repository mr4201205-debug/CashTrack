namespace CashTrack.Core.Summaries;

// Decides when a month may be summarized. Only logic, no database, so it is easy to test.
public static class SummaryPeriod
{
    // UTC-12 is the last time zone to reach a new month, 12 hours after UTC.
    private static readonly TimeSpan LastTimeZoneLag = TimeSpan.FromHours(12);

    // Extra days for late entries before the summary is frozen.
    public const int GraceDays = 7;

    public static DateTime FinalizeAtUtc(int year, int month) =>
        new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc) //day 1, hour 0, min 0, sec 0 = Midnight of day 1. 
            .AddMonths(1)
            .Add(LastTimeZoneLag)
            .AddDays(GraceDays);

    public static bool IsFinal(int year, int month, DateTime nowUtc) =>
        nowUtc >= FinalizeAtUtc(year, month);

    // The most recent month whose summary may be created at this moment.
    public static (int Year, int Month) LatestFinalMonth(DateTime nowUtc)
    {
        // Start at last month and walk backwards until we reach one that is final.
        var candidate = new DateTime(nowUtc.Year, nowUtc.Month, 1).AddMonths(-1);
        while (!IsFinal(candidate.Year, candidate.Month, nowUtc))
            candidate = candidate.AddMonths(-1);

        return (candidate.Year, candidate.Month);
    }
}