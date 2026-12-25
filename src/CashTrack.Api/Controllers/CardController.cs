using CashTrack.Api.Contracts.Cards;
using CashTrack.Api.Services;
using CashTrack.Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CashTrack.Api.Controllers;

// Controllers stay thin: they translate HTTP into a service call and a service result into
// a status code. Business rules live in Core, data access in the service.
[ApiController]
[Route("api/cards")]
public class CardsController : ControllerBase
{
    private readonly ICardService _cards;

    public CardsController(ICardService cards) => _cards = cards;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] bool includeArchived, CancellationToken ct) =>
        Ok(await _cards.ListAsync(includeArchived, ct));

    // {id:guid} is a route constraint: a non-GUID path never reaches this method (404).
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var card = await _cards.GetAsync(id, ct);
        return card is null ? NotFound() : Ok(card);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCardRequest request, CancellationToken ct)
    {
        var card = await _cards.CreateAsync(request.Nickname, ct);

        // 201 plus a Location header pointing at the new resource.
        return CreatedAtAction(nameof(Get), new { id = card.Id }, card);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Rename(Guid id, RenameCardRequest request, CancellationToken ct)
    {
        var card = await _cards.RenameAsync(id, request.Nickname, ct);
        return card is null ? NotFound() : Ok(card);
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct) =>
        await _cards.ArchiveAsync(id, ct) ? NoContent() : NotFound();

    [HttpPut("{id:guid}/rules/{category}")]
    public async Task<IActionResult> SetRule(
        Guid id, Category category, SetCashbackRuleRequest request, CancellationToken ct)
    {
        var card = await _cards.SetRuleAsync(id, category, request.RatePercent, ct);
        return card is null ? NotFound() : Ok(card);
    }

    [HttpDelete("{id:guid}/rules/{category}")]
    public async Task<IActionResult> RemoveRule(Guid id, Category category, CancellationToken ct)
    {
        var card = await _cards.RemoveRuleAsync(id, category, ct);
        return card is null ? NotFound() : Ok(card);
    }
}