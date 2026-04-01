using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WeChooz.TechAssessment.Web.Authentication;

[ApiController]
[Route("_api/admin")]
public class PerformLoginEndpoint : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult> HandleAsync([FromBody] PerformLoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Login))
        {
            return BadRequest("Login cannot be empty.");
        }

        if (request.Login is "formation" or "sales")
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.Login),
                new Claim(ClaimTypes.Role, request.Login)
            };

            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(new ClaimsIdentity(claims, "Cookies")));
            return NoContent();
        }

        return Unauthorized();
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult GetMe()
    {
        var name = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        return Ok(new { name, role });
    }

    [HttpPost("logout")]
    public async Task<ActionResult> LogoutAsync(CancellationToken cancellationToken = default)
    {
        await HttpContext.SignOutAsync("Cookies");
        return NoContent();
    }
}
