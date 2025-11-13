using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace WeChooz.TechAssessment.Web.Features.Admin.Auth;

internal static class LogoutEndpoint
{
    public static RouteHandlerBuilder MapLogoutEndpoint(this RouteGroupBuilder admin)
    {
        return admin.MapPost("/logout", (Delegate)HandleAsync)
            .WithName("Admin_Logout")
            .Produces(StatusCodes.Status204NoContent)
            .RequireAuthorization();
    }

    [Authorize]
    private static async Task<IResult> HandleAsync(HttpContext context)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Results.NoContent();
    }
}
