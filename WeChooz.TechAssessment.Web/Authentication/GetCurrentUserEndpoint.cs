using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WeChooz.TechAssessment.Web.Authentication;

[Route("_api/admin/me")]
[Authorize(Policy = "FormationOrSales")]
public class GetCurrentUserEndpoint : EndpointBaseAsync
    .WithoutRequest
    .WithActionResult
{
    [HttpGet]
    public override Task<ActionResult> HandleAsync(CancellationToken cancellationToken = default)
    {
        var login = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        return Task.FromResult<ActionResult>(Ok(new { login, role }));
    }
}
