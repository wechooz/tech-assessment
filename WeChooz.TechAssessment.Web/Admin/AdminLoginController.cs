using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace WeChooz.TechAssessment.Web.Admin;

[AllowAnonymous]
public class AdminLoginController : Controller
{
    [HttpGet("/admin/login")]
    public IActionResult Show()
    {
        Response.Headers[HeaderNames.CacheControl] = "no-cache, must-revalidate";
        return View();
    }
}
