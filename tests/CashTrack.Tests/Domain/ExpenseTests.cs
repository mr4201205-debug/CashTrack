using CashTrack.Core.Entities;
using CashTrack.Core.Enums;
using CashTrack.Core.Exceptions;
using Xunit;

namespace CashTrack.Tests.Domain;

public class ExpenseTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private static readonly DateOnly Day = new(2027, 1, 5);

    // Helper that builds a card: Gas 5%, Restaurants 3%, Other 1%.
    private static Card CardWithRules()
    {
        var card = Card.Create(UserId, "Test Card");
        card.SetRule(Category.Gas, 5m);
        card.SetRule(Category.Groceries, 3m);
        card.SetRule(Category.Other, 1m);
        return card;
    }

    

    [Fact]
    public void Credit_expense_uses_the_matching_category_rate()
    {
        var expense = Expense.Create(UserId, 40.00m, PaymentMethod.Credit, Category.Gas, Day, null, CardWithRules());

        Assert.Equal(5m, expense.CashbackRatePercent);
        Assert.Equal(2.00m, expense.CashbackAmount);
    }

    

    [Fact]
    public void Cashback_is_rounded_to_cents()
    {
        // 10.99 * 3% = 0.3297, which rounds to 0.33.
        var expense = Expense.Create(UserId, 10.99m, PaymentMethod.Credit, Category.Groceries, Day, null, CardWithRules());

        Assert.Equal(0.33m, expense.CashbackAmount);
    }

    [Fact]
    public void Cash_expense_has_no_card_and_no_cashback()
    {
        var expense = Expense.Create(UserId, 25.00m, PaymentMethod.Cash, Category.Gas, Day, null, card: null);

        Assert.Null(expense.CardId);
        Assert.Equal(0m, expense.CashbackAmount);
    }

    [Fact]
    public void Credit_expense_without_a_card_is_rejected()
    {
        Assert.Throws<DomainException>(() =>
            Expense.Create(UserId, 25.00m, PaymentMethod.Credit, Category.Gas, Day, null, card: null));
    }

    [Fact]
    public void Using_another_users_card_is_rejected()
    {
        var someoneElsesCard = Card.Create(Guid.NewGuid(), "Not mine");

        Assert.Throws<DomainException>(() =>
            Expense.Create(UserId, 25.00m, PaymentMethod.Credit, Category.Gas, Day, null, someoneElsesCard));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(10.123)]   // three decimal places
    public void Invalid_amounts_are_rejected(double amount)
    {
        Assert.Throws<DomainException>(() =>
            Expense.Create(UserId, (decimal)amount, PaymentMethod.Cash, Category.Other, Day, null, card: null));
    }

    [Fact]
    public void Binary_floating_point_cannot_hold_money_exactly()
    {
        // This is why every money field in this project is decimal.
        Assert.NotEqual(0.3, 0.1 + 0.2);
        Assert.Equal(0.3m, 0.1m + 0.2m);
    }
}