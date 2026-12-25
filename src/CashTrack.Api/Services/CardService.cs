using CashTrack.Api.Contracts.Cards;
using CashTrack.Core.Abstractions;
using CashTrack.Core.Entities;
using CashTrack.Core.Enums;
using CashTrack.Core.Exceptions;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashTrack.Api.Services;

public class CardService : ICardService
{
    // Without a cap, one user could create millions of rows and fill a free-tier database.
    private const int MaxCardsPerUser = 25;

    private readonly CashTrackDbContext _db;
    private readonly ICurrentUser _currentUser;

    public CardService(CashTrackDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    // Endpoints require login, so this should never be null.
    private Guid UserId => _currentUser.UserId
        ?? throw new InvalidOperationException("No authenticated user.");

    public async Task<IReadOnlyList<CardResponse>> ListAsync(bool includeArchived, CancellationToken ct) //Without CancellationToken:
                                                                                                         //If a user clicks refresh 5
                                                                                                         //times in a row, the server
                                                                                                         //keeps running all 5 SQL
                                                                                                         //queries to completion even
                                                                                                         //though nobody is waiting for
                                                                                                         //the first 4 responses anymore.
    {
        // Reads that only display data use AsNoTracking, which skips change tracking.
        IQueryable<Card> query = _db.Cards.AsNoTracking().Include(c => c.Rules);

        if (!includeArchived)
            query = query.Where(c => !c.IsArchived);

        var cards = await query.OrderBy(c => c.Nickname).ToListAsync(ct);
        return cards.Select(CardResponse.From).ToList();
    }

    public async Task<CardResponse?> GetAsync(Guid id, CancellationToken ct)
    {
        // FirstOrDefaultAsync, never FindAsync: Find can skip the query filter.
        var card = await _db.Cards.AsNoTracking()
            .Include(c => c.Rules)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        return card is null ? null : CardResponse.From(card);
    }

    public async Task<CardResponse> CreateAsync(string nickname, CancellationToken ct)
    {
        if (await _db.Cards.CountAsync(ct) >= MaxCardsPerUser)
            throw new DomainException($"You can have at most {MaxCardsPerUser} cards.");

        var card = Card.Create(UserId, nickname);
        _db.Cards.Add(card);
        await _db.SaveChangesAsync(ct);

        return CardResponse.From(card);
    }

    public async Task<CardResponse?> RenameAsync(Guid id, string nickname, CancellationToken ct)
    {
        var card = await LoadForUpdateAsync(id, ct);
        if (card is null) return null;

        card.Rename(nickname);
        await _db.SaveChangesAsync(ct);

        return CardResponse.From(card);
    }

    public async Task<bool> ArchiveAsync(Guid id, CancellationToken ct)
    {
        var card = await LoadForUpdateAsync(id, ct);
        if (card is null) return false;

        card.Archive();   // archiving twice is harmless
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<CardResponse?> SetRuleAsync(Guid id, Category category, decimal ratePercent, CancellationToken ct)
    {
        RequireKnownCategory(category);

        var card = await LoadForUpdateAsync(id, ct);
        if (card is null) return null;

        card.SetRule(category, ratePercent);
        await _db.SaveChangesAsync(ct);

        return CardResponse.From(card);
    }

    public async Task<CardResponse?> RemoveRuleAsync(Guid id, Category category, CancellationToken ct)
    {
        RequireKnownCategory(category);

        var card = await LoadForUpdateAsync(id, ct);
        if (card is null) return null;

        // Removing a rule from the card's list makes EF delete its database row,
        // because a rule cannot exist without a card.
        card.RemoveRule(category);
        await _db.SaveChangesAsync(ct);

        return CardResponse.From(card);
    }

    // Loads a tracked card with its rules, so changes are saved by SaveChangesAsync.
    private Task<Card?> LoadForUpdateAsync(Guid id, CancellationToken ct) =>
        _db.Cards.Include(c => c.Rules).FirstOrDefaultAsync(c => c.Id == id, ct);

    // Model binding already rejects names that are not categories, but a bare number
    // like 99 can slip through as an undefined enum value. This catches it.
    private static void RequireKnownCategory(Category category)
    {
        if (!Enum.IsDefined(category))
            throw new DomainException("Unknown category.");
    }
}