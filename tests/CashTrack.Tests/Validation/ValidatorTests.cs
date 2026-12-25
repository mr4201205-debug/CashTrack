using CashTrack.Api.Contracts.Budgets;
using CashTrack.Api.Contracts.Cards;
using CashTrack.Api.Validators;

namespace CashTrack.Tests.Validation;

public class ValidatorTests
{
    private readonly CreateCardRequestValidator _nickname = new();
    private readonly SetCashbackRuleRequestValidator _rate = new();
    private readonly SetBudgetRequestValidator _budget = new();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_card_nicknames_are_rejected(string nickname)
    {
        Assert.False(_nickname.Validate(new CreateCardRequest { Nickname = nickname }).IsValid);
    }

    [Fact]
    public void Card_nicknames_over_50_characters_are_rejected()
    {
        Assert.False(_nickname.Validate(new CreateCardRequest { Nickname = new string('x', 51) }).IsValid);
    }

    [Fact]
    public void A_normal_card_nickname_is_accepted()
    {
        Assert.True(_nickname.Validate(new CreateCardRequest { Nickname = "Chase Freedom" }).IsValid);
    }

    // Attributes cannot hold decimal values, so these tests take a double and convert it.
    [Theory]
    [InlineData(-1)]
    [InlineData(100.01)]
    [InlineData(5.123)]   // three decimal places
    public void Invalid_cashback_rates_are_rejected(double rate)
    {
        Assert.False(_rate.Validate(new SetCashbackRuleRequest { RatePercent = (decimal)rate }).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2.5)]
    [InlineData(100)]
    public void Valid_cashback_rates_are_accepted(double rate)
    {
        Assert.True(_rate.Validate(new SetCashbackRuleRequest { RatePercent = (decimal)rate }).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(10000000)]
    [InlineData(10.123)]
    public void Invalid_budget_amounts_are_rejected(double amount)
    {
        Assert.False(_budget.Validate(new SetBudgetRequest { Amount = (decimal)amount }).IsValid);
    }

    [Fact]
    public void A_normal_budget_amount_is_accepted()
    {
        Assert.True(_budget.Validate(new SetBudgetRequest { Amount = 1500.50m }).IsValid);
    }
}