using CashTrack.Api.Contracts.Budgets;
using FluentValidation;

namespace CashTrack.Api.Validators;

public class SetBudgetRequestValidator : AbstractValidator<SetBudgetRequest>
{
    public SetBudgetRequestValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0m)
            .LessThanOrEqualTo(9_999_999.99m)
            .PrecisionScale(18, 2, ignoreTrailingZeros: true)
            .WithMessage("The amount can have at most 2 decimal places.");
    }
}