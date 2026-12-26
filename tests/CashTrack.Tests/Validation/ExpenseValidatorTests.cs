using CashTrack.Api.Contracts.Expenses;
using CashTrack.Api.Validators;
using CashTrack.Core.Enums;
using Xunit;

namespace CashTrack.Tests.Validation;

public class ExpenseValidatorTests
{
    // A clock frozen at one moment, so the date rules give the same answer every day.
    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static readonly DateOnly Today = new(2027, 1, 15);

    private readonly CreateExpenseRequestValidator _validator =
        new(new FixedTimeProvider(new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero)));

    private static CreateExpenseRequest Request(
        decimal amount = 10m, DateOnly? spentOn = null, string? description = null) => new()
        {
            Amount = amount,
            PaymentMethod = PaymentMethod.Cash,
            Category = Category.Other,
            SpentOn = spentOn ?? Today,
            Description = description
        };

    [Fact]
    public void A_normal_expense_is_accepted()
    {
        Assert.True(_validator.Validate(Request()).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10.123)]
    [InlineData(10000000)]
    public void Invalid_amounts_are_rejected(double amount)
    {
        Assert.False(_validator.Validate(Request(amount: (decimal)amount)).IsValid);
    }

    [Fact]
    public void Descriptions_over_200_characters_are_rejected()
    {
        Assert.False(_validator.Validate(Request(description: new string('x', 201))).IsValid);
    }

    [Theory]
    [InlineData(-730, true)]
    [InlineData(-731, false)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public void Dates_outside_the_window_are_rejected(int daysFromToday, bool expectedValid)
    {
        var result = _validator.Validate(Request(spentOn: Today.AddDays(daysFromToday)));

        Assert.Equal(expectedValid, result.IsValid);
    }
}