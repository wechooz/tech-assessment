using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Infrastructure.Errors;

internal static class ErrorMapper
{
    public static IResult Problem(DomainException exception)
        => TypedResults.Problem(ToProblemDetails(exception));

    public static ProblemDetails ToProblemDetails(Exception? exception)
    {
        return exception switch
        {
            DomainException domainException => ToProblemDetails(domainException),
            _ => new ProblemDetails
            {
                Title = "Erreur interne",
                Detail = "Une erreur inattendue s'est produite.",
                Status = StatusCodes.Status500InternalServerError
            }
        };
    }

    private static ProblemDetails ToProblemDetails(DomainException exception)
    {
        var problem = new ProblemDetails
        {
            Title = exception.Title,
            Detail = exception.Message,
            Status = exception.StatusCode,
            Type = exception.Type
        };

        foreach (var extension in exception.Extensions)
        {
            problem.Extensions[extension.Key] = extension.Value;
        }

        return problem;
    }
}
