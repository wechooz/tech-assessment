using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Authentication;

[Route("_api/admin/logout")]
public class LogoutEndpoint : EndpointBaseAsync
    .WithoutRequest
    .WithActionResult
{
    [HttpPost]
    public override async Task<ActionResult> HandleAsync(CancellationToken cancellationToken = default)
    {
        await HttpContext.SignOutAsync("Cookies");
        return NoContent();
    }
}
