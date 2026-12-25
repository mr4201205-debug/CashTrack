using CashTrack.Api.Contracts.Budgets;
using CashTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CashTrack.Api.Controllers;

[ApiController]
[Route("api/budgets")]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgets;

    public BudgetsController(IBudgetService budgets) => _budgets = budgets;

    // Route constraints: /api/budgets/2027/13 never matches, so the service
    // only ever sees valid years and months.
    [HttpGet("{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
    public async Task<IActionResult> Get(int year, int month, CancellationToken ct)
    {
        var budget = await _budgets.GetAsync(year, month, ct);
        return budget is null ? NotFound() : Ok(budget);
    }

    [HttpPut("{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
    public async Task<IActionResult> Set(int year, int month, SetBudgetRequest request, CancellationToken ct) =>
        Ok(await _budgets.SetAsync(year, month, request.Amount, ct));
}