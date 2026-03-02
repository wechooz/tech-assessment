using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WeChooz.TechAssessment.Web.Authentication;

[AllowAnonymous]
[Route("_api/admin/login")]
public class PerformLoginEndpoint : Ardalis.ApiEndpoints.EndpointBaseAsync
    .WithRequest<PerformLoginRequest>
    .WithActionResult
{
    [HttpPost]
    public override async Task<ActionResult> HandleAsync(
        PerformLoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Login))
            return BadRequest("Login cannot be empty.");

        // if (request.Login is "formation" or "sales")
        // {
        //     // IMPORTANT: authenticationType must be set so IsAuthenticated becomes true
        //     var identity = new ClaimsIdentity(
        //         authenticationType: "Cookies",
        //         claims: new[]
        //         {
        //             new Claim(ClaimTypes.Role, request.Login),
        //             new Claim(ClaimTypes.Name, request.Login),
        //         });

        //     var principal = new ClaimsPrincipal(identity);

        //     // IMPORTANT: sign in using the same scheme name as in Program.cs
        //     await HttpContext.SignInAsync("Cookies", principal);

        //     return Ok(principal.Claims.Select(c => new { c.Type, c.Value }));
        // }
        if (request.Login is "formation" or "sales")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role, request.Login),
                new Claim(ClaimTypes.Name, request.Login),
            };

            // IMPORTANT: authType must be non-empty -> makes Identity.IsAuthenticated = true
            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            // IMPORTANT: pass scheme explicitly
            await HttpContext.SignInAsync("Cookies", principal);

            return Ok(principal.Claims.Select(c => new { c.Type, c.Value }));
        }

        return Unauthorized();
    }
}