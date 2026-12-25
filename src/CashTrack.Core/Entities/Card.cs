using CashTrack.Core.Enums;
using CashTrack.Core.Exceptions;

namespace CashTrack.Core.Entities;

//A card should be identified by a nickname
public class Card
{
    //cashback rules are private so outside code can only read but not write
    private readonly List<CardCashbackRule> _rules = new(); //empty list

    private Card() { } //for EF core

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Nickname { get; private set; } = "";

    //cards with expenses cant be deleted (expenses with no card to point to) so we've to archive (soft delete)
    public bool IsArchived { get; private set; } 
    public DateTime CreatedAtUtc { get; private set; }

    public IReadOnlyCollection<CardCashbackRule> Rules => _rules; //lets us see rules
    
    public static Card Create(Guid userId, string nickname)
    {
        if (userId == Guid.Empty)
            throw new DomainException("UserId is required.");

        nickname = (nickname ?? "").Trim();
        if (nickname.Length is 0 or > 50)
            throw new DomainException("Nickname must be between 1 and 50 characters.");

        return new Card
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Nickname = ValidateNickname(nickname),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    private static string ValidateNickname(string nickname)
    {
        nickname = (nickname ?? "").Trim(); //if null use ""
        if (nickname.Length is 0 or > 50)
            throw new DomainException("Nickname must be between 1 and 50 characters.");

        return nickname;
    }

    public void Rename(string nickname) => Nickname = ValidateNickname(nickname);


    public void SetRule(Category category, decimal ratePercent)
    {
        //checks if rule already exists
        var existing = _rules.FirstOrDefault(r => r.Category == category);
        if (existing is not null)
            existing.UpdateRate(ratePercent);
        else
            _rules.Add(CardCashbackRule.Create(UserId, Id, category, ratePercent));
    }

    // Returns false when there was no rule to remove.
    public bool RemoveRule(Category category)
    {
        var rule = _rules.FirstOrDefault(r => r.Category == category);
        if (rule is null) return false;

        _rules.Remove(rule);
        return true;
    }

    //the business rule: use the category's rate, else the "Other" rate, else 0%.
    public decimal GetCardCashbackRatePercent(Category category)
    {
        var rule  = _rules.FirstOrDefault(r =>r.Category == category) 
            ?? _rules.FirstOrDefault(r =>r.Category == Category.Other);

        return rule?.RatePercent ?? 0m;
    }

    public void Archive() => IsArchived = true;
}