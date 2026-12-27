using CashTrack.Api.Contracts.Dashboard;

namespace CashTrack.Api.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetAsync(int year, int month, CancellationToken ct);
}