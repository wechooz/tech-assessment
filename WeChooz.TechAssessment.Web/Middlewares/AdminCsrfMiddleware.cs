using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;

namespace WeChooz.TechAssessment.Web.Middlewares;

internal sealed class AdminCsrfMiddleware
{
    private readonly RequestDelegate _next;

    public AdminCsrfMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!RequiresProtection(context) || HasValidAntiCsrfHeaders(context))
        {
            await _next(context);
            return;
        }

        var problem = new ProblemDetails
        {
            Title = "Requête interdite",
            Detail = "Protection CSRF déclenchée.",
            Status = StatusCodes.Status403Forbidden,
            Type = "https://errors.wechooz/csrf"
        };

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem);
    }

    private static bool RequiresProtection(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments(RoutePrefixes.Admin, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var method = context.Request.Method;
        return HttpMethods.IsPost(method)
               || HttpMethods.IsPut(method)
               || HttpMethods.IsPatch(method)
               || HttpMethods.IsDelete(method);
    }

    private static bool HasValidAntiCsrfHeaders(HttpContext context)
    {
        if (HasRequestedWithHeader(context.Request.Headers))
        {
            return true;
        }

        return HasMatchingOriginOrReferer(context);
    }

    private static bool HasRequestedWithHeader(IHeaderDictionary headers)
    {
        if (!headers.TryGetValue("X-Requested-With", out var requestedWith))
        {
            return false;
        }

        foreach (var value in requestedWith)
        {
            if (string.Equals(value, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasMatchingOriginOrReferer(HttpContext context)
    {
        var host = context.Request.Host.Host;
        if (string.IsNullOrWhiteSpace(host))
        {
            return false;
        }

        var headers = context.Request.Headers;
        if (HeaderMatchesHost(headers.TryGetValue("Origin", out var origin) ? origin : StringValues.Empty, host))
        {
            return true;
        }

        if (HeaderMatchesHost(headers.TryGetValue("Referer", out var referer) ? referer : StringValues.Empty, host))
        {
            return true;
        }

        return false;
    }

    private static bool HeaderMatchesHost(StringValues headerValues, string expectedHost)
    {
        foreach (var value in headerValues)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            if (Uri.TryCreate(value, UriKind.Absolute, out var uri))
            {
                if (string.Equals(uri.Host, expectedHost, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
