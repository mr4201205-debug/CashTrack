using CashTrack.Core.Entities;
using CashTrack.Core.Enums;
using CashTrack.Core.Exceptions;
using Xunit;

namespace CashTrack.Tests.Domain;

public class CardTests
{
    [Fact]
    public void Rules_belong_to_the_same_user_as_their_card()
    {
        var userId = Guid.NewGuid();
        var card = Card.Create(userId, "Test Card");

        card.SetRule(Category.Gas, 5m);
        card.SetRule(Category.Other, 1m);

        // Assert.All runs the check against every rule in the collection.
        Assert.All(card.Rules, rule => Assert.Equal(userId, rule.UserId));
    }

    [Fact]
    public void Setting_a_rule_twice_updates_it_instead_of_adding_a_second_one()
    {
        var card = Card.Create(Guid.NewGuid(), "Test Card");

        card.SetRule(Category.Gas, 3m);
        card.SetRule(Category.Gas, 5m);

        // Assert.Single fails if there is not exactly one item, and returns it.
        var rule = Assert.Single(card.Rules);
        Assert.Equal(5m, rule.RatePercent);
    }

    [Fact]
    public void Removing_a_rule_makes_the_card_fall_back_to_the_Other_rate()
    {
        var card = Card.Create(Guid.NewGuid(), "Test Card");
        card.SetRule(Category.Gas, 5m);
        card.SetRule(Category.Other, 1m);

        var removed = card.RemoveRule(Category.Gas);

        Assert.True(removed);
        Assert.Equal(1m, card.GetCardCashbackRatePercent(Category.Gas));
    }

    [Fact]
    public void Rename_trims_the_name_and_rejects_blank_names()
    {
        var card = Card.Create(Guid.NewGuid(), "Old name");

        card.Rename("  New name  ");

        Assert.Equal("New name", card.Nickname);
        Assert.Throws<DomainException>(() => card.Rename("   "));
    }
}