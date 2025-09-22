namespace WeChooz.TechAssessment.Web.Middleware;

public class SecurityHeadersMiddleware(RequestDelegate next)
{
    private static readonly string[] HeadersToRemove =
    [
        "Server", "X-Powered-By", "X-AspNet-Version", "X-AspNetMvc-Version",
        "X-SourceFiles", "X-Generator", "X-Runtime", "X-Version"
    ];

    private static readonly Dictionary<string, string> SecurityHeaders = new()
    {
        ["X-Content-Type-Options"] = "nosniff",
        ["X-Frame-Options"] = "DENY",
        ["X-XSS-Protection"] = "1; mode=block",
        ["Referrer-Policy"] = "strict-origin-when-cross-origin",
        ["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()",
        ["Content-Security-Policy"] = BuildContentSecurityPolicy()
    };

    public async Task InvokeAsync(HttpContext context)
    {

        foreach (var header in HeadersToRemove)
        {
            context.Response.Headers.Remove(header);
        }

        context.Response.OnStarting(() =>
        {
            context.Response.Headers.Remove("Server");
            return Task.CompletedTask;
        });

        foreach (var (key, value) in SecurityHeaders)
        {
            context.Response.Headers.Append(key, value);
        }

        await next(context);
    }

    private static string BuildContentSecurityPolicy() =>
        "default-src 'self' 'unsafe-inline' 'unsafe-eval'; " +
        "script-src 'self' 'unsafe-inline' 'unsafe-eval' localhost:* ws: wss:; " +
        "style-src 'self' 'unsafe-inline'; " +
        "img-src 'self' data: https: blob:; " +
        "font-src 'self' data:; " +
        "connect-src 'self' localhost:* ws: wss:; " +
        "frame-ancestors 'none'; " +
        "base-uri 'self'; " +
        "form-action 'self'";
}