using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace WeChooz.TechAssessment.Web.Controllers;

public class AdminController : Controller
{
    [HttpGet]
    [Authorize]
    public ActionResult Handle()
    {
        Response.Headers[HeaderNames.CacheControl] = "no-cache, must-revalidate";

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "index.html");
        return System.IO.File.Exists(filePath)
            ? PhysicalFile(filePath, "text/html")
            : NotFound("Admin interface not found");
    }
}