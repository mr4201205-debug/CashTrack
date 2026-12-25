using CashTrack.Api.Contracts.Cards;
using FluentValidation;

namespace CashTrack.Api.Validators;

// One shared rule so create and rename cannot drift apart.
public static class NicknameRules
{
    public static IRuleBuilderOptions<T, string> ValidNickname<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(50);   // NotEmpty also rejects whitespace-only text
}

public class CreateCardRequestValidator : AbstractValidator<CreateCardRequest>
{
    public CreateCardRequestValidator() => RuleFor(x => x.Nickname).ValidNickname();
}

public class RenameCardRequestValidator : AbstractValidator<RenameCardRequest>
{
    public RenameCardRequestValidator() => RuleFor(x => x.Nickname).ValidNickname();
}

public class SetCashbackRuleRequestValidator : AbstractValidator<SetCashbackRuleRequest>
{
    public SetCashbackRuleRequestValidator()
    {
        RuleFor(x => x.RatePercent)
            .InclusiveBetween(0m, 100m)
            // 5 digits in total, 2 after the point, so 100.00 is the largest possible value.
            .PrecisionScale(5, 2, ignoreTrailingZeros: true)
            .WithMessage("The rate can have at most 2 decimal places.");
    }
}