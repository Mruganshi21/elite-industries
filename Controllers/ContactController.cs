using EliteIndustries.Models;
using EliteIndustries.Services;
using Microsoft.AspNetCore.Mvc;

namespace EliteIndustries.Controllers;

/// <summary>
/// Serves /Contact — company contact details, the enquiry form and the works
/// location map.
/// </summary>
/// <remarks>
/// NOTE: this form does NOT send email yet. A valid submission is written to
/// the application log and acknowledged via TempData; nothing leaves the
/// server. Wire an SMTP / transactional-mail client in at the marked spot in
/// <see cref="Index(ContactMessage)"/> before this goes live, or enquiries
/// will be silently lost.
/// </remarks>
public class ContactController : Controller
{
    private readonly ILogger<ContactController> _logger;

    public ContactController(ILogger<ContactController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    // ?product={slug} comes from a product page's "Request a quote" and
    // preselects that product. An unknown slug is ignored, not an error.
    public IActionResult Index(string? product) =>
        View(new ContactMessage { ProductInterest = ProductCatalog.BySlug(product)?.Name });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ContactMessage message)
    {
        if (!ModelState.IsValid)
        {
            // Re-render with the visitor's input intact so nothing is retyped.
            return View(message);
        }

        _logger.LogInformation(
            "Enquiry received from {Name} <{Email}> at {Company}. Phone: {Phone}. Product: {ProductInterest}.",
            message.Name,
            message.Email,
            string.IsNullOrWhiteSpace(message.Company) ? "(no company given)" : message.Company,
            string.IsNullOrWhiteSpace(message.Phone) ? "(none given)" : message.Phone,
            string.IsNullOrWhiteSpace(message.ProductInterest) ? "General enquiry" : message.ProductInterest);

        // ---------------------------------------------------------------
        // TODO: send the email here.

        // Post-redirect-get: a refresh after submitting must not resubmit.
        TempData["ContactSuccess"] =
            $"Thank you, {message.Name}. Your enquiry has reached our sales desk and we will get back to you shortly.";

        return RedirectToAction(nameof(Index));
    }
}
