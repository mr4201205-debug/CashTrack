using CashTrack.Api.Contracts.Expenses;
using FluentValidation;

namespace CashTrack.Api.Validators;

public class CreateExpenseRequestValidator : AbstractValidator<CreateExpenseRequest>
{
    // Data older than 2 years is purged, so there is no point accepting it.
    private const int MaxDaysInPast = 730;

    // TimeProvider is built into .NET. Production uses the real clock and tests use a frozen one.
    public CreateExpenseRequestValidator(TimeProvider time)
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0m)
            .LessThanOrEqualTo(9_999_999.99m)
            .PrecisionScale(18, 2, ignoreTrailingZeros: true)
            .WithMessage("The amount can have at most 2 decimal places.");

        // JSON binding already rejects unknown names; this is the second layer.
        RuleFor(x => x.PaymentMethod).IsInEnum();
        RuleFor(x => x.Category).IsInEnum();

        // Null is fine (the description is optional). MaximumLength skips nulls.
        RuleFor(x => x.Description).MaximumLength(200);

        RuleFor(x => x.SpentOn)
            .Must(date => IsInAllowedWindow(date, time))
            .WithMessage("The date must be within the last 2 years and no more than 1 day ahead.");
    }

    private static bool IsInAllowedWindow(DateOnly date, TimeProvider time)
    {
        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);

        // The +1 day allows for users whose local date is already "tomorrow" in UTC.
        return date >= today.AddDays(-MaxDaysInPast) && date <= today.AddDays(1);
    }
}