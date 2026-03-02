using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Authentication;

[Authorize]
[Route("_api/admin/logout")]
public class PerformLogoutEndpoint : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        
        await HttpContext.SignOutAsync("Cookies");

        Response.Cookies.Delete("AspireAuthCookie");

        return Ok(new { ok = true });
    }
}