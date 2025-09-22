using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace WeChooz.TechAssessment.Web.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public ActionResult Handle()
    {
        Response.Headers[HeaderNames.CacheControl] = "no-cache, must-revalidate";

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "index.html");
        return System.IO.File.Exists(filePath)
            ? PhysicalFile(filePath, "text/html")
            : NotFound("Public interface not found");
    }
}