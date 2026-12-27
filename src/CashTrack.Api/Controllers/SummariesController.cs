using CashTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CashTrack.Api.Controllers;

[ApiController]
[Route("api/summaries")]
public class SummariesController : ControllerBase
{
    private readonly ISummaryService _summaries;

    public SummariesController(ISummaryService summaries) => _summaries = summaries;

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) =>
        Ok(await _summaries.ListAsync(ct));

    [HttpGet("{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
    public async Task<IActionResult> Get(int year, int month, CancellationToken ct)
    {
        var summary = await _summaries.GetAsync(year, month, ct);
        return summary is null ? NotFound() : Ok(summary);
    }
}