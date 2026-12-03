using Microsoft.AspNetCore.Mvc;
using PortfolioApp.Data;

namespace PortfolioApp.Controllers;

// Page: About  (URL: /about-geane)
public class AboutController : Controller
{
    [HttpGet("about-geane")]
    [HttpGet("About", Order = 2)]
    public IActionResult Index()
    {
        var profile = ProfileData.Get();
        ViewData["FullName"] = profile.FullName;
        return View(profile.About);
    }
}
