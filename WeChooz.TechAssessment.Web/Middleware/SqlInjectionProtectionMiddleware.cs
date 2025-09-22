using WeChooz.TechAssessment.Application.Services;
using System.Text;

namespace WeChooz.TechAssessment.Web.Middleware;

public class SqlInjectionProtectionMiddleware(
    RequestDelegate next,
    ISqlInjectionProtectionService sqlProtectionService,
    ILogger<SqlInjectionProtectionMiddleware> logger)
{
    private static readonly string[] StaticAssetPaths = ["/css/", "/js/", "/images/", "/fonts/", "/favicon", "/health", "/swagger"];
    private static readonly string[] StaticAssetExtensions = [".css", ".js", ".png", ".jpg", ".jpeg", ".gif", ".ico", ".svg", ".woff", ".woff2", ".ttf", ".eot"];

    public async Task InvokeAsync(HttpContext context)
    {
        if (ShouldSkipValidation(context.Request.Path))
        {
            await next(context);
            return;
        }

        var parametersToValidate = await CollectParametersAsync(context);

        if (!sqlProtectionService.ValidateParameters(parametersToValidate))
        {
            logger.LogWarning(
                "SQL injection attempt blocked from IP: {RemoteIpAddress}, Path: {Path}, UserAgent: {UserAgent}",
                context.Connection.RemoteIpAddress,
                context.Request.Path,
                context.Request.Headers.UserAgent.FirstOrDefault());

            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("Invalid request parameters detected.");
            return;
        }

        await next(context);
    }

    private static async Task<Dictionary<string, string>> CollectParametersAsync(HttpContext context)
    {
        var parameters = new Dictionary<string, string>();

        AddParameters(parameters, context.Request.Query, "Query");

        if (context.Request.HasFormContentType && context.Request.Form != null)
        {
            AddParameters(parameters, context.Request.Form, "Form");
        }

        foreach (var (key, value) in context.Request.RouteValues)
        {
            if (value != null)
                parameters.Add($"Route.{key}", value.ToString()!);
        }

        if (context.Request.ContentType?.Contains("application/json") == true && context.Request.ContentLength > 0)
        {
            await AddJsonBodyAsync(context, parameters);
        }

        return parameters;
    }

    private static void AddParameters(Dictionary<string, string> parameters, IEnumerable<KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues>> collection, string prefix)
    {
        foreach (var (key, values) in collection)
        {
            foreach (var value in values.Where(v => !string.IsNullOrEmpty(v)))
            {
                parameters.Add($"{prefix}.{key}", value!);
            }
        }
    }

    private static async Task AddJsonBodyAsync(HttpContext context, Dictionary<string, string> parameters)
    {
        try
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (!string.IsNullOrEmpty(body))
                parameters.Add("JsonBody", body);
        }
        catch (Exception ex)
        {

        }
    }

    private static bool ShouldSkipValidation(PathString path)
    {
        var pathValue = path.Value?.ToLowerInvariant();
        if (string.IsNullOrEmpty(pathValue)) return false;

        return StaticAssetPaths.Any(pathValue.StartsWith) ||
               StaticAssetExtensions.Any(pathValue.EndsWith);
    }
}