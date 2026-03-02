using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace WeChooz.TechAssessment.Web.Authentication;

public static class AdminMeEndpoint
{
    public static void MapAdminMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/_api/admin/me", [Authorize] (HttpContext http) =>
        {
            var roles = http.User.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .Distinct()
                .ToArray();

            return Results.Ok(new
            {
                name = http.User.Identity?.Name ?? "user",
                roles
            });
        });
    }
}