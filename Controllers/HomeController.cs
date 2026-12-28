using System.Diagnostics;
using EliteIndustries.Models;
using EliteIndustries.Services;
using Microsoft.AspNetCore.Mvc;

namespace EliteIndustries.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // The homepage bento, tile by tile (ProductCatalog.HomeTiles). It widens
    // its last tile when a row would otherwise be left short
    // (Views/Home/_Products.cshtml).
    public IActionResult Index() => View(ProductCatalog.HomeTiles);

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    // code is the status being explained: set by UseStatusCodePagesWithReExecute
    // for a 404, or asked for directly (?code=404) by tools/export_static.py
    // when it writes dist/404.html.
    public IActionResult Error(int? code)
    {
        return View(new ErrorViewModel
        {
            RequestId = code is null ? Activity.Current?.Id ?? HttpContext.TraceIdentifier : null,
            StatusCode = code
        });
    }
}
