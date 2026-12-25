using CashTrack.Core.Entities;
using CashTrack.Core.Enums;

namespace CashTrack.Api.Contracts.Cards;

// "required" makes JSON binding return a 400 if the client leaves the field out,
// instead of silently using a default (a missing rate would otherwise become 0).
// "init" means the value can be set only while the object is being created. Afterwards it can't be changed
//unless creating another object to change it.
public class CreateCardRequest
{
    public required string Nickname { get; init; }
}

public class RenameCardRequest
{
    public required string Nickname { get; init; }
}

public class SetCashbackRuleRequest
{
    public required decimal RatePercent { get; init; }
}

//"record" creates a lightweight, read-only data object (DTO) with auto-generated constructor and properties.
//the compiler auto-generates the constructor, read-only { get; init; } properties, and Equals/ToString.
public record CashbackRuleResponse(Category Category, decimal RatePercent);

public record CardResponse(Guid Id, string Nickname, bool IsArchived, IReadOnlyList<CashbackRuleResponse> Rules)
{
    public static CardResponse From(Card card) => new(
        card.Id,
        card.Nickname,
        card.IsArchived,
        card.Rules
            .OrderBy(r => r.Category)
            .Select(r => new CashbackRuleResponse(r.Category, r.RatePercent))
            .ToList());
}