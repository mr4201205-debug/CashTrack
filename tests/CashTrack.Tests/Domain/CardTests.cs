using CashTrack.Core.Entities;
using CashTrack.Core.Enums;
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
}