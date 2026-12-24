using CashTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Api.Controllers;

// TEMPORARY. Replace by real card endpoints.
[ApiController]
[Route("api/cards")]
public class CardsController : ControllerBase
{
    private readonly CashTrackDbContext _db;

    public CardsController(CashTrackDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> List()
    {
        
        var cards = await _db.Cards
            .OrderBy(c => c.Nickname)
            .Select(c => new { c.Id, c.Nickname })
            .ToListAsync();

        return Ok(cards);
    }
}