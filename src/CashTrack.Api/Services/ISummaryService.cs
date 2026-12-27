using CashTrack.Api.Contracts.Summaries;

namespace CashTrack.Api.Services;

public interface ISummaryService
{
    Task<IReadOnlyList<SummaryResponse>> ListAsync(CancellationToken ct);
    Task<SummaryResponse?> GetAsync(int year, int month, CancellationToken ct);
}