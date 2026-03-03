using System.Reflection;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WeChooz.TechAssessment.Web.Filters;

public sealed class ValidationActionFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _serviceProvider;

    public ValidationActionFilter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
                continue;

            var type = argument.GetType();
            if (type.GetTypeInfo().IsPrimitive || type == typeof(string) || type == typeof(decimal))
                continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(type);
            var validator = _serviceProvider.GetService(validatorType);
            if (validator is null)
                continue;

            var contextType = typeof(ValidationContext<>).MakeGenericType(type);
            var validationContext = Activator.CreateInstance(contextType, argument);
            var validateMethod = validatorType.GetMethod("ValidateAsync", [contextType, typeof(CancellationToken)]);
            if (validateMethod is null)
                continue;

            var task = (Task)validateMethod.Invoke(validator, [validationContext, context.HttpContext.RequestAborted])!;
            await task.ConfigureAwait(false);
            var resultProperty = task.GetType().GetProperty("Result");
            var result = resultProperty?.GetValue(task) as ValidationResult;
            if (result is null || result.IsValid)
                continue;

            var problemDetails = BuildProblemDetails(result.Errors);
            context.Result = new BadRequestObjectResult(problemDetails);
            return;
        }

        await next();
    }

    private static ProblemDetails BuildProblemDetails(IEnumerable<ValidationFailure> errors)
    {
        var errorsDict = new Dictionary<string, string[]>();
        foreach (var failure in errors)
        {
            var name = failure.PropertyName ?? ".";
            var message = failure.ErrorMessage ?? "";
            if (!errorsDict.ContainsKey(name))
                errorsDict[name] = [];
            var list = new List<string>(errorsDict[name]) { message };
            errorsDict[name] = [.. list];
        }

        return new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "Validation Error",
            Status = 400,
            Detail = "One or more validation errors occurred.",
            Extensions = { ["errors"] = errorsDict }
        };
    }
}
