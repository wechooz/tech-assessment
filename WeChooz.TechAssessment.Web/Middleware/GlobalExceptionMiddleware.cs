using System.Net;
using System.Text.Json;
using WeChooz.TechAssessment.Application.Exceptions;

namespace WeChooz.TechAssessment.Web.Middleware;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Une erreur inattendue s'est produite");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, errors) = exception switch
        {
            ValidationException validationEx => (HttpStatusCode.BadRequest, "Erreurs de validation", validationEx.Errors),
            ArgumentException argEx => (HttpStatusCode.BadRequest, argEx.Message, null),
            KeyNotFoundException => (HttpStatusCode.NotFound, "Ressource non trouvée", null),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Accès non autorisé", null),
            _ => (HttpStatusCode.InternalServerError, "Une erreur interne du serveur s'est produite", null)
        };

        context.Response.StatusCode = (int)statusCode;

        var errorResponse = new ErrorResponse
        {
            Success = false,
            Message = message,
            Errors = errors
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse, JsonOptions);
        await context.Response.WriteAsync(jsonResponse);
    }
}
public class ErrorResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public IDictionary<string, string[]>? Errors { get; set; }
}