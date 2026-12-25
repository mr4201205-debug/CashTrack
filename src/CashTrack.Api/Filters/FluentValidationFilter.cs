//An MVC action filter wraps every controller action. This one looks at each argument,
//finds a matching validator in the DI container, and returns a 400 if validation fails,
//so controllers never need validation code.

using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CashTrack.Api.Filters;

public class FluentValidationFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _services;

    public FluentValidationFilter(IServiceProvider services) => _services = services;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // ActionArguments holds everything bound for this call: route values and the body.
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null) continue;

            // Build IValidator<TheArgumentType> and ask DI for it.
            // Arguments with no validator (Guid, enums, CancellationToken) are skipped.
            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (_services.GetService(validatorType) is not IValidator validator) continue;

            var result = await validator.ValidateAsync(
                new ValidationContext<object>(argument),
                context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                var problem = new ValidationProblemDetails(result.ToDictionary())
                {
                    Status = StatusCodes.Status400BadRequest
                };

                // Setting Result short-circuits: the controller action never runs.
                context.Result = new BadRequestObjectResult(problem);
                return;
            }
        }

        await next();   // all valid, run the action
    }
}