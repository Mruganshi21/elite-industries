using Microsoft.AspNetCore.Mvc;

namespace EliteIndustries.Controllers;

/// <summary>
/// Serves /About — company overview and ideology on one page
/// the header dropdown deep-links into — and /About/Certificates.
/// </summary>
public class AboutController : Controller
{
    public IActionResult Index() => View();

    /// <summary>
    /// The certificates gallery. It lists whatever scans are in
    /// wwwroot/img/certificates, so adding a certificate needs no code change.
    /// </summary>
    public IActionResult Certificates() => View();
}
