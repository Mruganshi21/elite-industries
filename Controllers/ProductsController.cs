using EliteIndustries.Models;
using EliteIndustries.Services;
using Microsoft.AspNetCore.Mvc;

namespace EliteIndustries.Controllers;

/// <summary>
/// The product catalogue listing and the per-product detail pages.
/// Routes: /Products, /Products/Detail/{slug} and, for sub-products,
/// /Products/Detail/{slug}/{partSlug} - the slug parameter name is
/// fixed, the layout footer links to it with asp-route-slug.
/// </summary>
public class ProductsController : Controller
{
    // ?q= is what the header search box submits. It is optional: /Products with
    // no query is still the full catalogue listing, so the route did not change.
    public IActionResult Index(string? q)
    {
        ViewData["Query"] = q;
        return View(ProductCatalog.Search(q));
    }

    // Attribute-routed so the URL is a clean /Products/Detail/{slug}; the
    // default conventional route names its third segment "id".
    [Route("Products/Detail/{slug}")]
    public IActionResult Detail(string slug)
    {
        var product = ProductCatalog.BySlug(slug);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    // A type's own page, e.g. /Products/Detail/self-adhesive-tapes/masking-tapes.
    // Types with no text of their own have no page.
    [Route("Products/Detail/{slug}/{partSlug}")]
    public IActionResult Part(string slug, string partSlug)
    {
        var product = ProductCatalog.BySlug(slug);
        var part = product?.Parts.FirstOrDefault(p =>
            string.Equals(p.Slug, partSlug, StringComparison.OrdinalIgnoreCase));

        if (product is null || part is null || !part.HasPage)
        {
            return NotFound();
        }

        return View(new ProductPartPage(product, part));
    }
}
