using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Home;

public class HomeController : Controller
{
    public IActionResult Handle() => View();
}