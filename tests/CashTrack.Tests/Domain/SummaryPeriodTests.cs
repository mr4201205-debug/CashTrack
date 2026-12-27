using CashTrack.Core.Summaries;

namespace CashTrack.Tests.Domain;

public class SummaryPeriodTests
{
    private static DateTime Utc(int y, int m, int d, int h = 0, int min = 0, int s = 0) =>
        new(y, m, d, h, min, s, DateTimeKind.Utc);

    [Fact]
    public void A_month_is_finalized_12_hours_plus_7_days_after_it_ends()
    {
        Assert.Equal(Utc(2027, 2, 8, 12), SummaryPeriod.FinalizeAtUtc(2027, 1));
    }

    [Fact]
    public void A_month_is_not_final_one_second_before_its_finalize_time()
    {
        Assert.False(SummaryPeriod.IsFinal(2027, 1, Utc(2027, 2, 8, 11, 59, 59)));
        Assert.True(SummaryPeriod.IsFinal(2027, 1, Utc(2027, 2, 8, 12)));
    }

    [Fact]
    public void Mid_month_the_latest_final_month_is_last_month()
    {
        Assert.Equal((2027, 1), SummaryPeriod.LatestFinalMonth(Utc(2027, 2, 20)));
    }

    [Fact]
    public void Early_in_a_month_last_month_is_still_in_its_grace_period()
    {
        // Feb 3 is before Feb 8 12:00, so January is not final yet. December is.
        Assert.Equal((2026, 12), SummaryPeriod.LatestFinalMonth(Utc(2027, 2, 3)));
    }
}