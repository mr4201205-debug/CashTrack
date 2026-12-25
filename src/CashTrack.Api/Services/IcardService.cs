using CashTrack.Api.Contracts.Cards;
using CashTrack.Core.Enums;

namespace CashTrack.Api.Services;

// Methods return null (or false) when the card is not found, which includes
// "the card exists but belongs to someone else". The controller turns that into a 404.
public interface ICardService
{
    Task<IReadOnlyList<CardResponse>> ListAsync(bool includeArchived, CancellationToken ct);
    Task<CardResponse?> GetAsync(Guid id, CancellationToken ct);
    Task<CardResponse> CreateAsync(string nickname, CancellationToken ct);
    Task<CardResponse?> RenameAsync(Guid id, string nickname, CancellationToken ct);
    Task<bool> ArchiveAsync(Guid id, CancellationToken ct);
    Task<CardResponse?> SetRuleAsync(Guid id, Category category, decimal ratePercent, CancellationToken ct);
    Task<CardResponse?> RemoveRuleAsync(Guid id, Category category, CancellationToken ct);
}