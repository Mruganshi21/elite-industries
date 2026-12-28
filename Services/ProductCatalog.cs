using EliteIndustries.Models;

namespace EliteIndustries.Services;

/// <summary>
/// The product catalogue. Held in code rather than a database — the range
/// changes rarely, and this keeps the site deployable as a single artefact.
/// Swap this class for a repository if the catalogue ever moves to a CMS.
/// </summary>
/// <remarks>
/// Every <see cref="Product.Slug"/> also names the image that represents it:
/// <c>wwwroot/img/products/{slug}.jpg</c> when <see cref="Product.HasPhoto"/> is
/// set, otherwise the illustration <c>{slug}.svg</c>. Rename a slug and the
/// artwork has to be renamed with it, or the card renders a broken image.
/// </remarks>
public static class ProductCatalog
{
    /// <summary>
    /// Free-text lookup over the fields a buyer actually types: name, category,
    /// use case, summary and applications. Deliberately a substring match rather
    /// than an index — a dozen products do not warrant one, and every term must
    /// match so that narrowing a search narrows the result.
    /// An empty query returns the whole catalogue, which is what the listing
    /// page shows when nobody has searched.
    /// </summary>
    public static IReadOnlyList<Product> Search(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return All;
        }

        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return All
            .Where(p => terms.All(t =>
                p.Name.Contains(t, StringComparison.OrdinalIgnoreCase)
                || p.Category.Contains(t, StringComparison.OrdinalIgnoreCase)
                || p.UseCase.Contains(t, StringComparison.OrdinalIgnoreCase)
                || p.Summary.Contains(t, StringComparison.OrdinalIgnoreCase)
                || p.Applications.Any(a => a.Contains(t, StringComparison.OrdinalIgnoreCase))))
            .ToList();
    }

    // All product text, features, types and specification tables below are
    // taken from the company brochure (wwwroot/downloads/elite-industries-brochure-2026.pdf),
    // with obvious typing slips corrected. Photos are the brochure's own, in
    // wwwroot/img/products/ (card), gallery/ (slider) and parts/ (types).
    public static IReadOnlyList<Product> All { get; } = new List<Product>
    {
        new Product
        {
            Slug = "dunnage-air-bags",
            HasPhoto = true,
            Name = "Dunnage Air Bags",
            Category = "Void Fill & Bracing",
            UseCase = "Container Void Filling",
            Summary = "Air dunnage bags that fill the empty spaces between cargo in trucks, trailers and sea containers, keeping the load stable and safe in transit.",
            WhereUsed = "Fills empty voids in containers, trucks and trailers",
            IsFeatured = true,
            Gallery = Photos("dunnage-air-bags", 5),
            Description = new[]
            {
                "Air Dunnage Bags are a protective packaging solution designed to keep your cargo safe & secure during the transit. It provides load stability and support. Air Dunnage Bags are inflated with compressed air to serve as padding and placed in the spaces between the cargo and the empty spaces.",
                "Dunnage Airbags ensure that your products will reach their destination safely. It is the most efficient and trustworthy technique for securing your cargo in a truck, trailer, or sea container.",
                "The purpose of using a Dunnage Air Bag is to decrease load shifting during transit, which increases the risk of product damage and has a negative impact on customer satisfaction. You can prevent accidents during the unloading at your customer's end.",
                "If the empty void and/or unattended space in an export container / containerized vehicles is the cause of your worry, be rest assured! With Dunnage Air Bags with auto-shut-off and fastest-filling valve (within few seconds) we can confidently not only secure your cargo but in a way secure your customer too. Each bag is made up of virgin PE bladder and extensible kraft paper, offering you a highly dependable dunnage system which, along with filling the void, also provides cushioning to your cargo during its entire journey worldwide."
            },
            FeaturesTitle = "Features & Benefits",
            Features = new[]
            {
                "Comprehensive range of accessories to guarantee the best solution for every application",
                "Ease of inflation due to edge valve",
                "Unique lamination for superior performance in durability, moisture and puncture resistance",
                "Made from 100% recyclable materials"
            },
            Parts = new[]
            {
                new ProductPart { Name = "Twin Bag" },
                new ProductPart { Name = "Gusseted" },
                new ProductPart { Name = "Regular" }
            },
            // The three inflation tools, with the names and photos the client
            // supplied on 2026-12-28.
            Tools = new[]
            {
                new ProductTool { Name = "Pneumatic Air Inflator Tool", ImagePath = "/img/products/tools/pneumatic-air-inflator-tool.jpg" },
                new ProductTool { Name = "Electric Blower With Attachment", ImagePath = "/img/products/tools/electric-blower-with-attachment.jpg" },
                new ProductTool { Name = "Battery Operated Blower With Attachment", ImagePath = "/img/products/tools/battery-operated-blower-with-attachment.jpg" }
            },
            Applications = new[]
            {
                "Sea container stuffing",
                "Truck and trailer loads",
                "Void filling between pallets",
                "Cargo cushioning"
            }
        },

        new Product
        {
            Slug = "polyester-composite-strap",
            HasPhoto = true,
            Name = "Poly Composite Strap",
            Category = "Strapping Systems",
            UseCase = "Heavy Load Securing",
            Summary = "Polyester-fibre strap coated in polypropylene that secures cargo on flat racks, in containers and on pallets for international shipping.",
            WhereUsed = "Secures cargo on flat racks, in containers and on pallets",
            IsFeatured = true,
            Gallery = Photos("polyester-composite-strap", 5),
            Description = new[]
            {
                "Poly Composite strap is the most effective & easiest way to secure cargo for international shipping on any mode of transport unit like flat racks, Container, or for Palletization. Our lashing system eliminates any kind of damages & incidents to your cargo during transit.",
                "Poly Composite strap is made up of strands of polyester fibres, all travelling vertically and coated together by clear polypropylene. The Polypropylene coating increases its resistance to abrasion, yet still allows for slight elongation during transit. Poly Composite straps come in a variety of widths and tensile strengths.",
                "Flexible composite strapping can be utilised for a variety of packing purposes. It has an impact resistance seven times higher than steel strapping, and is extremely resistant to extreme weather."
            },
            FeaturesTitle = "Key Features",
            Features = new[]
            {
                "Safe for Your People",
                "Shock Absorbent",
                "Elongation Recovery",
                "High Cross Directional Strength",
                "Environment Friendly & Easily Disposable",
                "Good Weather Resistance & U.V. Stabilized",
                "Reduce In-Transit Damages"
            },
            Notes = new[]
            {
                "Buckle & Tensioner Tools Are Available"
            },
            Parts = new[]
            {
                new ProductPart { Name = "Straight" },
                new ProductPart { Name = "Twisted" }
            },
            SpecColumns = new[] { "Width", "Break Load (Kg)", "System Strength (Kg)", "Meter per Coil" },
            SpecRows = new[]
            {
                new[] { "13 mm", "215", "360", "1100" },
                new[] { "16 mm", "300", "490", "850" },
                new[] { "19 mm", "360", "520", "650" },
                new[] { "19 mm (Twisted)", "385", "680", "650" },
                new[] { "25 mm", "730", "1280", "450" },
                new[] { "25 mm (Twisted)", "830", "1495", "450" },
                new[] { "32 mm", "1000", "1750", "300" },
                new[] { "32 mm (Twisted)", "1420", "2350", "300" }
            },
            Applications = new[]
            {
                "Flat rack cargo",
                "Container lashing",
                "Palletization",
                "International shipping"
            }
        },

        new Product
        {
            Slug = "woven-lashing-strap",
            HasPhoto = true,
            Name = "Woven Lashing Strap",
            Category = "Strapping Systems",
            UseCase = "Container Cargo Lashing",
            Summary = "Woven filament-yarn lashing straps that secure export cargo in containers and on open trucks, without wooden choking or lashing.",
            WhereUsed = "Lashes cargo in containers and on open trucks",
            IsFeatured = false,
            Gallery = Photos("woven-lashing-strap", 4),
            Description = new[]
            {
                "Woven Lashing Strap solutions have many advantages over conventional lashing products. They are safe, easy to apply and eliminate cargo damage. Woven Lashing Straps are manufactured from high quality filament yarn. They are used for tightening the products on an open container or open trucks. They have very high strength and are fixed with wire buckles or hooks.",
                "If your organization is affected by fumigation certification and ISPM 15 compliances every time you secure your export containers with wooden choking, wooden lashing and so on, our original and proven Woven Lashing Strap is the solution, just a phone call away from all your certification/documentation worries. With more than 2.0 lakh export containers leaving Indian ports with our one-way lashing system every year, we protect not only your export cargo but save a lot of sleepless nights for Corporate India.",
                "It is available in various widths and strengths; tailor-made straps are also possible (32mm to 50mm)."
            },
            FeaturesTitle = "Features",
            Features = new[]
            {
                "Easy to apply",
                "Protective",
                "Shock absorbent",
                "High retained tension"
            },
            Specifications = new[]
            {
                ("Width", "32mm to 50mm (tailor-made)"),
                ("Material", "High quality filament yarn"),
                ("Fixing", "Wire buckles or hooks")
            },
            Applications = new[]
            {
                "Export container lashing",
                "Open truck loads",
                "ISPM 15 / fumigation-free securing",
                "One-way lashing system"
            }
        },

        new Product
        {
            Slug = "paper-edge-boards",
            HasPhoto = true,
            Name = "Paper Edge Board",
            Category = "Protective Packaging",
            UseCase = "Edge & Corner Protection",
            Summary = "Kraft paper edge boards that protect the edges and corners of packed goods and add load-bearing strength, with ID & OD protectors and slip sheets.",
            WhereUsed = "Protects the edges and corners of pallets and packed goods",
            IsFeatured = true,
            Gallery = Photos("paper-edge-boards", 5),
            Description = new[]
            {
                "We feel proud to introduce ourselves as one of the well-known suppliers and exporters of Paper Edge Board. The offered paper edge board is widely used for providing load bearing capacity to packaging containers. Our paper edge board is acclaimed for protecting the edges and corners of packaging containers and shipment goods, and is available at very affordable and reasonable market rates.",
                "The smart slip sheet is used as a pallet support device in vehicle delivery and transportation of products. When slip sheets are supported by a pallet board, flat load carrying surface, or a cart or fork lift truck, the structural strength of the slip sheet supports the product load's weight. With the slip sheet supported by one of these transportation devices, the unit load can easily be transported both internally within a facility and externally between two facility locations."
            },
            Parts = new[]
            {
                new ProductPart { Name = "Angle Board" },
                new ProductPart { Name = "ID & OD Protector" },
                new ProductPart { Name = "Slip Sheet" }
            },
            // No Specifications: the page shows the dimension drawing where the
            // specification table would be, and no facts in its hero.
            SpecImagePath = "/img/products/diagrams/angle-board-dimensions.jpg",
            SpecImageAlt = "Angle board dimension drawing. A, width: 20 to 100 mm. B, length: 20 to 100 mm. C, thickness: 2 to 10 mm. D, height: customised.",
            Applications = new[]
            {
                "Pallet edge and corner protection",
                "Load bearing for packaging containers",
                "Coil ID and OD protection",
                "Slip sheet pallet support"
            }
        },

        new Product
        {
            Slug = "pet-strap",
            HasPhoto = true,
            Name = "PET Strap",
            Category = "Strapping Systems",
            UseCase = "Pallet & Bundle Strapping",
            Summary = "PET strap for stacked and packaged products such as sawn timber, plywood, paper, tile and glass, for manual and automatic strapping machines.",
            WhereUsed = "Straps timber, plywood, paper, tile and glass",
            IsFeatured = true,
            Gallery = Photos("pet-strap", 4),
            Description = new[]
            {
                "The PET strap is well-suited to the strapping of stacked and packaged products, such as sawn timber, cardboard, chipboard, plywood, paper, tile and glass. All of our PET strap can be used with manual and automatic strapping machines. Our strap has stable geometric and mechanical characteristics throughout the length of the strap.",
                "PET Strap Rolls are preferred by industries for heavy load applications. PET straps can sustain high tension for a longer duration of time and have high stretch recovery."
            },
            Notes = new[]
            {
                "Clips & Strapping Tools Are Available"
            },
            Parts = new[]
            {
                new ProductPart { Name = "Plain" },
                new ProductPart { Name = "Embossed" }
            },
            Specifications = new[]
            {
                ("Core Size", "8\" (203) / 16\" (406)"),
                ("Elongation", "Up to 18%"),
                ("Packing", "One roll per pack"),
                ("Standard Colours", "Dark Green & Light Green. Other colours on request, subject to minimum required quantity.")
            },
            Applications = new[]
            {
                "Sawn timber, chipboard and plywood",
                "Cardboard and paper",
                "Tile and glass",
                "Heavy load strapping"
            }
        },

        new Product
        {
            Slug = "stretch-wrapping-film",
            HasPhoto = true,
            Name = "Stretch Wrapping Film",
            Category = "Protective Packaging",
            UseCase = "Pallet Unitising",
            Summary = "Stretch (pallet) wrap film that pulls the boxes and items on a pallet tightly together, from 13 to 200 microns and 100 to 3000 mm wide.",
            WhereUsed = "Wraps boxes and items together on a pallet",
            IsFeatured = true,
            Gallery = Photos("stretch-wrapping-film", 6),
            Description = new[]
            {
                "Elite Industries is your source for all quality grades of stretch wrap (pallet wrap) film. Stretch wrap, also known as pallet wrap, is a simple process of wrapping boxes or items that have been accumulated on a pallet, which are then pulled tightly together by the force of the film wrapped around them. Our line of stretch films is made for performance and value."
            },
            Specifications = new[]
            {
                ("Thickness", "13 microns to 200 microns"),
                ("Width", "100mm to 3000mm"),
                ("Yield", "Up to 200% - 300%")
            },
            Applications = new[]
            {
                "Pallet wrapping",
                "Machine and hand wrapping",
                "Unitising boxes on a pallet"
            }
        },

        new Product
        {
            Slug = "pp-corrugated-sheet",
            HasPhoto = true,
            Name = "PP Corrugated Sheet",
            Category = "Protective Packaging",
            UseCase = "Reusable Protective Packaging",
            Summary = "Hollow polypropylene sheet in twin wall (3 ply) and multi wall (5 ply) grades for protective packaging, boxes and returnable shipping containers.",
            WhereUsed = "Boxes, cases, partitions and returnable containers",
            IsFeatured = true,
            Gallery = Photos("pp-corrugated-sheet", 6),
            Description = new[]
            {
                "PP corrugated sheet is a hollow plastic sheet consisting of parallel plates connected by vertical ribs, made of polypropylene - copolymer which meets environmental protection requirements. It is environment friendly and can be recycled.",
                "It comes in two grades: Twin Wall / 3 Ply, an advanced sheet created specifically for protective packaging, and Multi Wall / 5 Ply, with a double flute for heavy-duty applications."
            },
            FeaturesTitle = "Features & Benefits",
            Features = new[]
            {
                "Extremely light and long-lasting",
                "Highly resistant to weather, oil, and chemicals",
                "Impact and scratch resistance",
                "Ecofriendly and 100% recyclable",
                "Simple to use and convert",
                "Excellent for graphics and printing jobs"
            },
            Parts = new[]
            {
                new ProductPart
                {
                    Name = "Twin Wall / 3 Ply",
                    Description = new[]
                    {
                        "PP corrugated 3 Ply sheet is a hollow plastic sheet consisting of two parallel plates connected by vertical ribs. Twin wall / 3 ply is made of polypropylene - copolymer which meets environmental protection requirements. PP corrugated sheet is environment friendly and can be recycled. Elite Industries created Twin wall / 3 ply, an advanced PP corrugated sheet, specifically for protective packaging."
                    },
                    Specifications = new[]
                    {
                        ("Material", "Polypropylene"),
                        ("Thickness", "2mm-10mm"),
                        ("Width", "Up to 1400mm"),
                        ("GSM", "250-2200 GSM"),
                        ("Color", "Multiple"),
                        ("Fire", "Fire-retardant customisation available"),
                        ("UV", "UV resistance customisation available"),
                        ("Chemical", "Non-reactive to majority of chemicals"),
                        ("Recycle", "100% recyclable"),
                        ("Electrostatic Discharge", "Anti-static")
                    }
                },
                new ProductPart
                {
                    Name = "Multi Wall / 5 Ply",
                    Description = new[]
                    {
                        "PP corrugated 5 Ply sheet is designed to cater to heavy-duty applications. Multiwall / 5 ply is a patented product with double flute giving additional strength. It was designed to meet the rising demand for packaging materials with greater strength. Staggered sheets, which have a variety of extraordinary qualities, can be easily transformed into boxes, cases, and returnable shipping containers."
                    },
                    Specifications = new[]
                    {
                        ("Material", "Polypropylene"),
                        ("Thickness", "5mm-12mm"),
                        ("Width", "Up to 1600mm"),
                        ("GSM", "750-4500 GSM"),
                        ("Color", "Multiple"),
                        ("Fire", "Fire-retardant customisation available"),
                        ("UV", "UV resistance customisation available"),
                        ("Chemical", "Non-reactive to majority of chemicals"),
                        ("Recycle", "100% recyclable"),
                        ("Electrostatic Discharge", "Anti-static")
                    }
                }
            },
            SpecColumns = new[] { "Product Name", "Twin Wall / 3 Ply", "Multi Wall / 5 Ply" },
            SpecRows = new[]
            {
                new[] { "Material", "Polypropylene", "Polypropylene" },
                new[] { "Thickness", "2mm-10mm", "5mm-12mm" },
                new[] { "Width", "Up to 1400mm", "Up to 1600mm" },
                new[] { "GSM", "250-2200 GSM", "750-4500 GSM" },
                new[] { "Color", "Multiple", "Multiple" },
                new[] { "Fire", "Fire-retardant customisation available", "Fire-retardant customisation available" },
                new[] { "UV", "UV resistance customisation available", "UV resistance customisation available" },
                new[] { "Chemical", "Non-reactive to majority of chemicals", "Non-reactive to majority of chemicals" },
                new[] { "Recycle", "100% recyclable", "100% recyclable" },
                new[] { "Electrostatic Discharge", "Anti-static", "Anti-static" }
            },
            Applications = new[]
            {
                "Boxes and cases",
                "Returnable shipping containers",
                "Layer pads and partitions",
                "Graphics and printing"
            }
        },

        new Product
        {
            Slug = "security-seal",
            HasPhoto = true,
            Name = "Security Seal",
            Category = "Security & Identification",
            UseCase = "Tamper-Evident Sealing",
            Summary = "Self-locking, tamper-evident light duty and heavy duty security seals in nylon, PP and HDPE, with a tag for logos and 7 digit numbers.",
            WhereUsed = "Vehicle doors, courier bags, drums and ATM cassettes",
            IsFeatured = true,
            Gallery = Photos("security-seal", 1),
            Description = new[]
            {
                "Security seals in light duty and heavy duty grades. Their self locking, single point locking design makes every seal tamper evident: the serrated strap is simply inserted inside the locking head, and no tool is needed."
            },
            FeaturesTitle = "Features",
            Features = new[]
            {
                "It's Self Locking application conventional and Single Point Locking design ensures Tamper evident application just by inserting serrated strap (length) inside the locking head.",
                "Length can be adjusted to required Diameter",
                "Identification (marking) Tag offers enough space for hot-stamped / laser printed Logos and 7 digit numbers",
                "No Tool required for installation"
            },
            Specifications = new[]
            {
                ("Type", "Light Duty / Heavy Duty"),
                ("Material", "Nylon, PP, HDPE (based on Application)"),
                ("Application", "Ship Cabin Door, Transport Vehicle doors, ATM currency cassettes, Inter Branch Zipper Bags, Airline Baggage, Postal Dept. & Courier bags, Currency bags, Pharmaceutical - Chemical bags and drums, Fire extinguishers, Quality control, Brand Identification")
            },
            Applications = new[]
            {
                "Ship cabin and vehicle doors",
                "ATM currency cassettes",
                "Courier, postal and currency bags",
                "Chemical bags, drums and fire extinguishers"
            }
        },

        new Product
        {
            Slug = "cable-ties",
            HasPhoto = true,
            Name = "Cable Ties",
            Category = "Security & Identification",
            UseCase = "Bundling & Fastening",
            Summary = "Nylon 66 cable ties in non-releasable and releasable types, an economical and versatile way to bunch cables and wires.",
            WhereUsed = "Bunches cables and wires, indoors and out",
            IsFeatured = true,
            Gallery = Photos("cable-ties", 2),
            Description = new[]
            {
                "Cable Tie is an economical and versatile method of Cable/Wire bunching system. Its self locking, one piece construction ensures fast and easy installation.",
                "Available as non-releasable ties, and as releasable ties that can be released and reused."
            },
            Parts = new[]
            {
                new ProductPart
                {
                    Name = "Non Releasable Cable Ties",
                    Specifications = new[]
                    {
                        ("Material", "UL Approved Nylon - 66, 94 V - 2"),
                        ("Application", "Indoor, Outdoor (U.V Stabilised), Heat Stabilised, Fire Retardant.")
                    },
                    FeaturesTitle = "Features",
                    Features = new[]
                    {
                        "Cable Tie is an economical and versatile method of Cable/Wire bunching system",
                        "Cable Tie has a self locking, one piece construction ensures the fast and easy installation"
                    }
                },
                new ProductPart
                {
                    Name = "Releasable Cable Ties",
                    Specifications = new[]
                    {
                        ("Material", "Nylon - 66")
                    },
                    FeaturesTitle = "Features",
                    Features = new[]
                    {
                        "The Releasable Cable Tie permits easy release and reuse even after the tie has been snugged by hand.",
                        "These are useful in harnessing where changes are anticipated during development, production or in the field."
                    }
                }
            },
            SpecColumns = new[] { "Type", "Material", "Application" },
            SpecRows = new[]
            {
                new[] { "Non Releasable Cable Ties", "UL Approved Nylon - 66, 94 V - 2", "Indoor, Outdoor (U.V Stabilised), Heat Stabilised, Fire Retardant" },
                new[] { "Releasable Cable Ties", "Nylon - 66", "Harnessing where changes are anticipated" }
            },
            Applications = new[]
            {
                "Cable and wire bunching",
                "Harnessing",
                "Indoor and outdoor use"
            }
        },

        new Product
        {
            Slug = "pp-box-strapping",
            HasPhoto = true,
            Name = "PP Box Strapping",
            Category = "Strapping Systems",
            UseCase = "Carton & Light Bundling",
            Summary = "PP strapping rolls with the highest strength and a high length to weight ratio, for economical and efficient box strapping.",
            WhereUsed = "Closes cartons and bundles light goods",
            IsFeatured = false,
            Gallery = Photos("pp-box-strapping", 5),
            Description = new[]
            {
                "Strapping rolls are made from PP materials. These strapping rolls have more shine and strength, so they are widely used in various industries as well as home applications.",
                "These box strapping rolls have the highest strength and a high length to weight ratio, giving an economical and efficient binder cord."
            },
            Notes = new[]
            {
                "Clips & Strapping Tools Are Available"
            },
            Specifications = new[]
            {
                ("Width", "6mm to 19mm"),
                ("Thickness", "0.5mm to 1mm"),
                ("Length", "As per requirement"),
                ("Available", "Fully automatic, semi-automatic, manual natural, coloured and printed")
            },
            Applications = new[]
            {
                "Carton strapping",
                "Industrial and home use",
                "Automatic strapping machines"
            }
        },

        new Product
        {
            Slug = "self-adhesive-tapes",
            HasPhoto = true,
            Name = "Self Adhesive Tapes",
            Category = "Security & Identification",
            UseCase = "Sealing, Masking & Packing",
            Summary = "Masking, kraft paper, filament, duct & book binding, aluminium foil and double sided tissue tapes for packing, sealing and insulation work.",
            WhereUsed = "Sealing, masking, packing and duct work",
            IsFeatured = false,
            Gallery = Photos("self-adhesive-tapes", 5),
            Description = new[]
            {
                "Six self adhesive tapes for export packing, sealing, masking and insulation: masking tapes, kraft paper tape, filament tapes, duct & book binding tapes, aluminium foil tapes and double sided tissue tapes. Open a type for its full details."
            },
            Parts = new[]
            {
                new ProductPart
                {
                    Name = "Masking Tapes",
                    FeaturesTitle = "Features",
                    Features = new[]
                    {
                        "Resistant to strong solvents and paints.",
                        "Good holding power.",
                        "Excellent for many industrial applications.",
                        "Will not tear while removing.",
                        "No adhesive transfer after removal."
                    }
                },
                new ProductPart
                {
                    Name = "Kraft Paper Tape",
                    FeaturesTitle = "Features",
                    Features = new[]
                    {
                        "Strong adhesive ability",
                        "Good performance in re-stripping & packaging",
                        "Recommended for export packing",
                        "Environment friendly"
                    }
                },
                new ProductPart
                {
                    Name = "Filament Tapes",
                    Description = new[]
                    {
                        "A self adhesive tape which has been specially designed for applications requiring a high breaking strength. This tape has a film backing and rubber adhesive. Woven glass fibres reinforce the backing, making this product extremely strong when used for heavy packing, where it can replace metal and polypropylene strapping to great advantage."
                    }
                },
                new ProductPart
                {
                    Name = "Duct & Book Binding Tapes",
                    Specifications = new[]
                    {
                        ("Colors available", "Black, Red, Pink, Silver Grey & many more")
                    },
                    FeaturesTitle = "Features",
                    Features = new[]
                    {
                        "Ideal for insulation, underground pipeline, corrosion & abrasion protection.",
                        "Good resistance to moisture and humidity.",
                        "Possessing outstanding conformity.",
                        "It is designed for industrial or pipe wrapping."
                    }
                },
                new ProductPart
                {
                    Name = "Aluminium Foil Tapes",
                    Specifications = new[]
                    {
                        ("Width", "25mm / 50mm / 75mm / 100mm, customized length"),
                        ("Thickness", "25, 30, 40, 50 and 100 micron"),
                        ("Product Application", "HVAC duct wrap, protective masking and electroplating")
                    },
                    FeaturesTitle = "Features",
                    Features = new[]
                    {
                        "For general purpose seaming, patching and sealing.",
                        "Highly suitable for sealing off air conditioning and cool/warm air flow ducting.",
                        "For sealing joints in ducting, providing a flame retardant & vapour-proof barrier.",
                        "Excellent adhesion on dry/clean surfaces on metal and other surfaces."
                    }
                },
                new ProductPart
                {
                    Name = "Double Sided Tissue Tapes",
                    FeaturesTitle = "Features",
                    Features = new[]
                    {
                        "Excellent quick double-stick. Strong adhesion, hand tear-able. A perfect substitute to replace glue for bonding.",
                        "Non-deteriorating. Applicable for decoration, postal service & laminating.",
                        "Ideal for holding and joining light weight items in office and household applications.",
                        "Various sizes and grades available."
                    }
                }
            },
            Applications = new[]
            {
                "Masking and painting",
                "Export carton packing",
                "Heavy packing reinforcement",
                "HVAC duct and pipe wrapping",
                "Bonding and mounting"
            }
        },

        // Not in the brochure. The photos are the client's own
        // (product_images/flexi_board_and_container_bolt.jpg);
        // the copy is a holding text until the client supplies theirs.
        new Product
        {
            Slug = "reefer-bolts-flexi-board",
            HasPhoto = true,
            Name = "Reefer Bolts & Flexi Board",
            Category = "Container Securing",
            UseCase = "Reefer Container Securing",
            Summary = "Reefer bolts and flexi boards for securing and bracing cargo inside refrigerated (reefer) containers.",
            WhereUsed = "Secures and braces cargo in reefer containers",
            IsFeatured = false,
            Gallery = Photos("reefer-bolts-flexi-board", 3),
            Description = new[]
            {
                "Reefer bolts give a firm lashing point inside refrigerated containers: a forged eye bolt on a steel bracket that is bolted in place, so straps and lashings can be anchored where the cargo needs them.",
                "Flexi boards are folding corrugated plastic boards with slotted edges, used with the bolts and lashings to brace and protect the load inside the container."
            },
            Parts = new[]
            {
                new ProductPart { Name = "Reefer Bolt" },
                new ProductPart { Name = "Flexi Board" }
            },
            Applications = new[]
            {
                "Reefer container lashing points",
                "Bracing cargo in reefer containers",
                "Load protection in transit"
            }
        }
    };

    /// <summary>
    /// The homepage bento, tile by tile, in a fixed order rather than catalogue
    /// order. The first tile is the large one; Paper Edge Board spans two
    /// columns; Security Seal and Cable Ties share one tile and one merged photo.
    /// With three columns the rows close evenly:
    /// [ 1 1 ][ 2 ]  [ 1 1 ][ 3 ]  [ 4 4 ][ 5 ]  [ 6 ][ 7 ][ 8 ]  [ 9 ][ 10 ][ 11 ]
    /// A product left out here is simply not on the homepage.
    /// </summary>
    public static IReadOnlyList<HomeTile> HomeTiles { get; } = new List<HomeTile>
    {
        Tile("dunnage-air-bags"),
        Tile("polyester-composite-strap"),
        Tile("pp-corrugated-sheet"),
        Tile("paper-edge-boards", wide: true),
        Tile("pet-strap"),
        Tile("stretch-wrapping-film"),
        Tile("woven-lashing-strap"),
        new HomeTile
        {
            Products = new[] { BySlug("security-seal")!, BySlug("cable-ties")! },
            MergedImagePath = "/img/products/security-seal-cable-ties.jpg"
        },
        Tile("pp-box-strapping"),
        Tile("self-adhesive-tapes"),
        Tile("reefer-bolts-flexi-board")
    };

    private static HomeTile Tile(string slug, bool wide = false) =>
        new() { Products = new[] { BySlug(slug)! }, Wide = wide };

    /// <summary>The slider photos for a product: /img/products/gallery/{slug}-1.jpg
    /// up to -{count}.jpg, the first being the product's own card photo.</summary>
    private static string[] Photos(string slug, int count) =>
        Enumerable.Range(1, count).Select(i => $"/img/products/gallery/{slug}-{i}.jpg").ToArray();

    public static Product? BySlug(string? slug) =>
        All.FirstOrDefault(p => string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The curated set for the homepage grid — the products flagged
    /// <see cref="Product.IsFeatured"/>, not simply the first few in the list.
    /// The homepage bento closes its rows evenly at any count; see Views/Home/_Products.cshtml.
    /// </summary>
    public static IEnumerable<Product> Featured(int count = 6) =>
        All.Where(p => p.IsFeatured).Take(count);

    /// <summary>Every product, in catalogue order, for the header dropdown.</summary>
    public static IReadOnlyList<Product> ForNav => All;
}
