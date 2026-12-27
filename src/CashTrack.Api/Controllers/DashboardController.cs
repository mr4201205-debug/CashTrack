using CashTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CashTrack.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard) => _dashboard = dashboard;

    // The client chooses the month, so the server never needs to know the user's time zone.
    [HttpGet("{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
    public async Task<IActionResult> Get(int year, int month, CancellationToken ct) =>
        Ok(await _dashboard.GetAsync(year, month, ct));
}