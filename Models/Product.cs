namespace EliteIndustries.Models;

public class Product
{
    /// <summary>URL segment, e.g. /Products/vci-film — also names the SVG thumbnail.</summary>
    public string Slug { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>Short category label shown on the card.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>One line for the card and the meta description.</summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>Primary use case, used to build the SEO title.</summary>
    public string UseCase { get; set; } = string.Empty;

    /// <summary>Full description paragraphs for the detail page.</summary>
    public string[] Description { get; set; } = Array.Empty<string>();

    /// <summary>Specification rows: label → value. The first three also show
    /// as facts in the hero.</summary>
    public (string Label, string Value)[] Specifications { get; set; }
        = Array.Empty<(string, string)>();

    /// <summary>A specification table with more than two columns, as the
    /// brochure prints it (e.g. width / break load / system strength). The
    /// first column of each row is its label. Shown in place of
    /// <see cref="Specifications"/> when set.</summary>
    public string[] SpecColumns { get; set; } = Array.Empty<string>();

    public string[][] SpecRows { get; set; } = Array.Empty<string[]>();

    /// <summary>A dimension drawing shown in place of the specification table,
    /// for a product specified by a drawing (Paper Edge Board).</summary>
    public string? SpecImagePath { get; set; }

    /// <summary>The drawing's text alternative, with the sizes it prints.</summary>
    public string SpecImageAlt { get; set; } = string.Empty;

    public string[] Applications { get; set; } = Array.Empty<string>();

    /// <summary>Heading for <see cref="Features"/>, as eliteind.in words it
    /// ("Features", "Key Features").</summary>
    public string FeaturesTitle { get; set; } = "Features";

    /// <summary>The unlabelled bullet points from the product's eliteind.in page.</summary>
    public string[] Features { get; set; } = Array.Empty<string>();

    /// <summary>Stand-alone lines that follow the list on eliteind.in, such as
    /// "Buckle &amp; Tools are Available".</summary>
    public string[] Notes { get; set; } = Array.Empty<string>();

    /// <summary>The product's types, from the brochure (e.g. the six tapes under
    /// Self Adhesive Tapes). Listed beside the product's copy; a type with text
    /// of its own also gets a page at /Products/Detail/{slug}/{part slug}.</summary>
    public ProductPart[] Parts { get; set; } = Array.Empty<ProductPart>();

    /// <summary>The tools used with the product (e.g. the air guns that inflate
    /// dunnage bags). Shown full width on the detail page, under the overview.</summary>
    public ProductTool[] Tools { get; set; } = Array.Empty<ProductTool>();

    /// <summary>Where and how the product is typically used — the one line the
    /// homepage card carries under the name.</summary>
    public string WhereUsed { get; set; } = string.Empty;

    /// <summary>Picked for the curated homepage grid. Not every product is.</summary>
    public bool IsFeatured { get; set; }

    /// <summary>A real product photo exists at /img/products/{Slug}.jpg (made by
    /// tools/make_product_photos.py). Without one the SVG illustration is used.</summary>
    public bool HasPhoto { get; set; }

    public string ImagePath => HasPhoto ? $"/img/products/{Slug}.jpg" : $"/img/products/{Slug}.svg";

    /// <summary>Images for the detail-page slider, in order. Empty until real
    /// photos are supplied; the view then fills the slider with placeholders.</summary>
    public string[] Gallery { get; set; } = Array.Empty<string>();

    /// <summary>"Leading Provider of X for Y | Company" — the pattern the brief asked for.</summary>
    public string SeoTitle => $"Leading Provider of {Name} for {UseCase} | {CompanyProfile.Name}";
}

/// <summary>One sub-product: the text from its own eliteind.in page, shown on
/// its own page under the parent product.</summary>
public class ProductPart
{
    public string Name { get; set; } = string.Empty;

    /// <summary>URL segment under the parent product, derived from the name:
    /// "PP AIR DUNNAGE BAGS" -> pp-air-dunnage-bags, giving
    /// /Products/Detail/{product slug}/{part slug}.</summary>
    public string Slug => ToSlug(Name);

    /// <summary>The small photo beside the type's row on the product page,
    /// taken from the brochure, square at 400px.</summary>
    public string ImagePath => $"/img/products/parts/{Slug}.jpg";

    /// <summary>A type that is only a name and a photo (e.g. Twin Bag) is
    /// listed without a page of its own; one with text gets a page.</summary>
    public bool HasPage =>
        Description.Length > 0 || Features.Length > 0 || Specifications.Length > 0 || Notes.Length > 0;

    /// <summary>The first sentence of the description, unchanged - the short
    /// text on the sub-product's card. Empty when there is no description.</summary>
    public string Excerpt
    {
        get
        {
            var first = Description.FirstOrDefault(d => !string.IsNullOrWhiteSpace(d))?.Trim();
            if (string.IsNullOrEmpty(first))
            {
                return string.Empty;
            }

            // A sentence ends at . ! or ? followed by a space and a capital or digit.
            var end = System.Text.RegularExpressions.Regex.Match(first, @"[.!?](?=\s+[A-Z0-9])");
            return end.Success ? first[..(end.Index + 1)] : first;
        }
    }

    public string[] Description { get; set; } = Array.Empty<string>();

    public (string Label, string Value)[] Specifications { get; set; }
        = Array.Empty<(string, string)>();

    public string FeaturesTitle { get; set; } = "Features";

    public string[] Features { get; set; } = Array.Empty<string>();

    public string[] Notes { get; set; } = Array.Empty<string>();

    private static string ToSlug(string value)
    {
        var chars = value.ToLowerInvariant().Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray();
        return System.Text.RegularExpressions.Regex.Replace(new string(chars), "-{2,}", "-").Trim('-');
    }
}

/// <summary>A tool used with a product: a name and a square photo under
/// /img/products/tools/.</summary>
public class ProductTool
{
    public string Name { get; set; } = string.Empty;

    public string ImagePath { get; set; } = string.Empty;
}

/// <summary>One tile of the homepage bento: usually one product, or several
/// shown together (Security Seal &amp; Cable Ties) on one tile with one merged
/// photo, each product's half of the tile linking to its own page.</summary>
public class HomeTile
{
    public Product[] Products { get; init; } = Array.Empty<Product>();

    /// <summary>Spans two columns of the bento instead of one.</summary>
    public bool Wide { get; init; }

    /// <summary>The merged photo of a shared tile; a single product's tile
    /// uses the product's own image.</summary>
    public string? MergedImagePath { get; init; }

    public string Name => string.Join(" & ", Products.Select(p => p.Name));

    public string ImagePath => MergedImagePath ?? Products[0].ImagePath;
}

/// <summary>A sub-product's own page: the part and the product it belongs to.</summary>
public record ProductPartPage(Product Product, ProductPart Part);
