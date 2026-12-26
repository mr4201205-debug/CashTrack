using CashTrack.Api.Contracts.Expenses;
using CashTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CashTrack.Api.Controllers;

[ApiController]
[Route("api/expenses")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenses;

    public ExpensesController(IExpenseService expenses) => _expenses = expenses;

    [HttpPost]
    public async Task<IActionResult> Create(CreateExpenseRequest request, CancellationToken ct)
    {
        var expense = await _expenses.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = expense.Id }, expense);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var expense = await _expenses.GetAsync(id, ct);
        return expense is null ? NotFound() : Ok(expense);
    }

    // Same route style as budgets. The constraints keep invalid months out of the service.
    [HttpGet("{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
    public async Task<IActionResult> ListByMonth(int year, int month, CancellationToken ct) =>
        Ok(await _expenses.ListByMonthAsync(year, month, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        await _expenses.DeleteAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/restore")]
    public async Task<IActionResult> Restore(Guid id, CancellationToken ct)
    {
        var expense = await _expenses.RestoreAsync(id, ct);
        return expense is null ? NotFound() : Ok(expense);
    }
}