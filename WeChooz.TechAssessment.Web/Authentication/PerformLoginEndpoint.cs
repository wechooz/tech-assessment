using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;

namespace WeChooz.TechAssessment.Web.Authentication;

[Route(RoutePrefixes.Admin + "/login")]
public class PerformLoginEndpoint : Ardalis.ApiEndpoints.EndpointBaseAsync.WithRequest<PerformLoginRequest>
    .WithActionResult
{
    [HttpPost]
    public override async Task<ActionResult> HandleAsync(PerformLoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Login))
        {
            return Problem(detail: "Veuillez indiquer un identifiant.", statusCode: StatusCodes.Status400BadRequest);
        }

        var normalizedLogin = request.Login.Trim().ToLowerInvariant();
        var resolvedRole = normalizedLogin switch
        {
            var login when string.Equals(login, Roles.Formation, StringComparison.Ordinal) => Roles.Formation,
            var login when string.Equals(login, Roles.Sales, StringComparison.Ordinal) => Roles.Sales,
            _ => null
        };

        if (resolvedRole is null)
        {
            return Problem(detail: "Identifiant inconnu. Essayez « formation » ou « sales ».", statusCode: StatusCodes.Status401Unauthorized);
        }

        var identity = new ClaimsIdentity(
            CookieAuthenticationDefaults.AuthenticationScheme,
            ClaimTypes.Name,
            ClaimTypes.Role);

        identity.AddClaim(new Claim(ClaimTypes.Name, resolvedRole));
        identity.AddClaim(new Claim(ClaimTypes.Role, resolvedRole));

        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return Ok(new { login = resolvedRole });
    }
}
