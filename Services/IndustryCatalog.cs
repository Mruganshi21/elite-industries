using EliteIndustries.Models;

namespace EliteIndustries.Services;

/// <summary>
/// The sectors shown on the Use Cases page, in the order the client asked for.
/// Held in code for the same reason <see cref="ProductCatalog"/> is: it changes
/// rarely, and it keeps the site deployable as a single artefact.
/// </summary>
/// <remarks>
/// <para>
/// Product pairings were transcribed from the client's own Used Cases pages on
/// eliteind.in, never inferred. The page itself shows photos only, so the
/// pairings are kept for reference rather than rendered.
/// </para>
/// <para>
/// Agrochemical and Home Appliances were added at the client's request and have
/// no page on eliteind.in, so they carry no products. Tyre and Rubber Industries
/// keeps the pairing from the client's former "Rubber and Miscellaneous Plastic"
/// page. Ask the client before filling the gaps.
/// </para>
/// </remarks>
public static class IndustryCatalog
{
    public static IReadOnlyList<Industry> All { get; } = new List<Industry>
    {
        new Industry
        {
            Slug = "agrochemical",
            Name = "Agrochemical",
            ProductSlugs = Array.Empty<string>()
        },
        new Industry
        {
            Slug = "healthcare-and-pharmaceuticals",
            Name = "Healthcare and Pharmaceuticals",
            ProductSlugs = new[]
            {
                "pp-box-strapping", "pet-strap", "stretch-wrapping-film"
            }
        },
        new Industry
        {
            Slug = "chemical",
            Name = "Chemical",
            ProductSlugs = new[]
            {
                "pet-strap", "pp-box-strapping", "polyester-composite-strap", "stretch-wrapping-film"
            }
        },
        new Industry
        {
            Slug = "solar-industries",
            Name = "Solar Industries",
            ProductSlugs = new[]
            {
                "pet-strap", "pp-corrugated-sheet", "stretch-wrapping-film"
            }
        },
        new Industry
        {
            Slug = "home-appliances",
            Name = "Home Appliances",
            ProductSlugs = Array.Empty<string>()
        },
        new Industry
        {
            Slug = "glass-industries",
            Name = "Glass Industries",
            ProductSlugs = new[]
            {
                "pet-strap", "pp-box-strapping", "polyester-composite-strap"
            }
        },
        new Industry
        {
            Slug = "textile-industries",
            Name = "Textile Industries",
            ProductSlugs = new[] { "self-adhesive-tapes", "stretch-wrapping-film" }
        },
        new Industry
        {
            Slug = "food-and-beverage",
            Name = "Food and Beverage",
            ProductSlugs = new[] { "stretch-wrapping-film" }
        },
        new Industry
        {
            Slug = "automobiles",
            Name = "Automobiles",
            ProductSlugs = new[] { "pp-corrugated-sheet" }
        },
        new Industry
        {
            Slug = "tyre-and-rubber-industries",
            Name = "Tyre and Rubber Industries",
            ProductSlugs = new[] { "pet-strap" }
        },
        new Industry
        {
            Slug = "transport-and-logistics",
            Name = "Transport and Logistics",
            ProductSlugs = new[] { "polyester-composite-strap" }
        }
    };

    /// <summary>
    /// The products a sector is served by, resolved against
    /// <see cref="ProductCatalog"/> and de-duplicated. A slug with no matching
    /// product is dropped rather than throwing: a broken link on a listing is
    /// worse than a short list.
    /// </summary>
    public static IReadOnlyList<Product> ProductsFor(Industry industry) =>
        industry.ProductSlugs
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(slug => ProductCatalog.All.FirstOrDefault(p =>
                string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase)))
            .Where(p => p is not null)
            .Select(p => p!)
            .ToList();
}
