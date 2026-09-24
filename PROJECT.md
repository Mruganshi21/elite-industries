# PROJECT.md — Elite Industries

Orientation file. Read this first in a fresh session; it is the map, and it
says which of the other docs still tell the truth.

Written 2026-09-04 against commit `72a5e58` ("Update website design and
assets"), working tree clean.

---

## 1. What this is

A B2B marketing website for **Elite Industries**, a manufacturer and wholesaler
of export packaging and material-handling products (strapping, stretch film,
dunnage bags, edge boards, seals) in Bharuch, Gujarat, India. Real client, real
site being mirrored: **eliteind.in**.

- **Stack:** ASP.NET Core 8 MVC (`net8.0`), C#, Razor views. No database, no
  external runtime services, no NuGet packages beyond the SDK.
- **Data:** the whole catalogue and every company fact are hardcoded C# static
  classes. That is deliberate — it makes the site a single deployable artefact
  and lets it be exported to flat HTML.
- **Path:** `D:\elite-industries`. Namespace `EliteIndustries`.
- **Live hosting:** static HTML on Cloudflare Pages, served out of `dist/`.
  A Docker/Render path also exists but is not what is live.

## 2. Run it

```
cd D:\elite-industries
dotnet run                                                    # launchSettings: http://localhost:5210
dotnet run --no-launch-profile --urls http://localhost:5199   # fixed port
dotnet build
```

Static export (rebuild `dist/` after ANY content change, then commit `dist/`):

```
python tools/export_static.py --form-endpoint https://formspree.io/f/XXXXXXXX
```

---

## 3. The one thing to understand before editing: the CSS rebuild is half done

There are **two parallel stylesheet systems on this site**, and which one a page
gets is decided by a single ViewData flag.

| | New system | Legacy system |
| --- | --- | --- |
| Files | `theme.css` + `shell.css` + per-band files | `site.css` |
| Tokens | prefixed `--ei-*` | unprefixed `--orange`, `--navy`, `--cream` |
| JS | `shell.js`, `reveal.js` | `site.js` |
| Brand colour | red `#E4181F` (from eliteind.in) | orange `#ee6a1e` / navy `#16202e` |
| Pages | **Home only** | everything else |

`Views/Shared/_Layout.cshtml` loads `theme.css` then `shell.css` for every page,
then adds `site.css` **and** `site.js` only when the view sets:

```csharp
ViewData["Legacy"] = true;
```

Views still carrying that flag (i.e. **not yet rebuilt**):

```
Views/About/Index.cshtml
Views/Contact/Index.cshtml
Views/Home/Privacy.cshtml
Views/Pages/Stub.cshtml
Views/Products/Detail.cshtml
Views/Products/Index.cshtml
Views/Shared/Error.cshtml
Views/UsedCases/Index.cshtml
```

The homepage deliberately does **not** set it. When a page is rebuilt onto
`theme.css`, delete its `Legacy` line. When the last one goes, delete the flag,
the conditional `<link>`/`<script>` in `_Layout`, `site.css` and `site.js`.

Stylesheet load order is a contract: **tokens → shell → page section files**.
Section files are linked from the view's `@section Head`, so they land last and
win. Every new-system class is prefixed `ei-`.

## 4. Project structure

```
D:\elite-industries\
│
├─ Program.cs                     minimal host: AddControllersWithViews, static files,
│                                 default {controller=Home}/{action=Index}/{id?} route
├─ EliteIndustries.csproj         net8.0 web SDK. Explicitly REMOVES artifacts/** and
│                                 dist/** from every glob — without that, publish
│                                 recursively copies its own output (MSB3030). Do not touch.
│
├─ Models/
│  ├─ CompanyProfile.cs           ★ SINGLE SOURCE OF TRUTH — static class. Name, legal name,
│  │                              tagline, product category, FoundedYear (2010), works +
│  │                              office addresses, phones (display + E.164 href), email,
│  │                              lat/long, socials, trust counters, brochure + hero video
│  │                              paths, business hours. NEVER hard-code these in a view.
│  ├─ Product.cs                  Slug, Name, Category, Summary, UseCase, WhereUsed,
│  │                              Description[], Specifications[(Label,Value)], Applications[],
│  │                              IsFeatured, derived ImagePath + SeoTitle
│  ├─ Industry.cs                 Slug, Name, Expansion?, ProductSlugs[]
│  ├─ ContactMessage.cs           enquiry form model, DataAnnotations validation
│  └─ ErrorViewModel.cs
│
├─ Services/
│  ├─ ProductCatalog.cs   (390 L) All (10 products), BySlug, Featured(n), Search(q),
│  │                              ForNav. Search is substring, all-terms-must-match.
│  └─ IndustryCatalog.cs  (179 L) All (17 sectors), ProductsFor(industry)
│
├─ Controllers/
│  ├─ HomeController.cs           Index → ProductCatalog.Featured(6); Privacy; Error
│  ├─ AboutController.cs          Index only
│  ├─ ProductsController.cs       Index(q?) listing; Detail(slug) at [Route("Products/Detail/{slug}")]
│  ├─ UsedCasesController.cs      Index → IndustryCatalog.All
│  ├─ ContactController.cs        GET form, POST validate+log+PRG. ⚠ SENDS NO EMAIL
│  └─ PagesController.cs          ~45 holding pages at /page/{slug} for nav sections
│                                 not yet written. Unknown slug = 404 by design.
│
├─ Views/
│  ├─ _ViewImports.cshtml, _ViewStart.cshtml
│  ├─ Shared/
│  │  ├─ _Layout.cshtml           SEO (Title / SeoTitle / Description), fonts, the
│  │  │                           Legacy switch, header/footer partials, deferred scripts
│  │  ├─ _Header.cshtml           masthead: brand, 5 tabs (Home, About▾, Products▾,
│  │  │                           Used Cases, Contact), phone, burger
│  │  ├─ _Footer.cshtml           addresses, nav columns, socials, legal
│  │  ├─ _Icons.cshtml            inline SVG sprite, used as <use href="#i-..."/>
│  │  ├─ _ProductCard.cshtml      shared card, styled by product-card.css
│  │  ├─ _LocalBusinessSchema.cshtml  schema.org JSON-LD, serialised (not literal JSON —
│  │  │                           product names contain "&")
│  │  ├─ _ValidationScriptsPartial.cshtml
│  │  └─ Error.cshtml
│  ├─ Home/  Index (running order only) + _Hero, _About, _Stats, _Products, Privacy
│  ├─ About/Index.cshtml          overview / ideology / achievements as tab panels,
│  │                              deep-linkable: /About#overview etc.
│  ├─ Products/  Index (listing + ?q= search), Detail
│  ├─ UsedCases/Index.cshtml      17 sectors × their product slugs
│  ├─ Contact/Index.cshtml        details, enquiry form, map
│  └─ Pages/Stub.cshtml           the holding-page template
│
├─ wwwroot/
│  ├─ css/  theme.css (437 L, tokens + controls + the contrast rules)
│  │        shell.css (704 L, masthead + footer)
│  │        hero.css / about.css / stats.css / products.css   homepage bands
│  │        product-card.css   SHARED component (homepage + listing both link it)
│  │        site.css  (1056 L)  ⚠ LEGACY, deleted when the rebuild finishes
│  ├─ js/   shell.js (nav state, dropdowns, mobile panel, scroll lock)
│  │        reveal.js (.ei-reveal fade-in + [data-count-to] count-up, fire once)
│  │        site.js  ⚠ LEGACY, pairs with site.css
│  ├─ img/  logo.png, logo-light.png (DERIVED — see wwwroot/img/README.md),
│  │        hero-export-packaging.jpeg (homepage hero infographic, 1280x596),
│  │        products/*.svg (10, named by slug), about-facility.svg,
│  │        process-line.svg, world-reach.svg
│  ├─ video/ elite-industries-intro.mp4 (482 KB, UNUSED — was the hero background)
│  │         hero.mp4 (20.5 MB, UNUSED — a screen recording of signode.com that
│  │         came with the brief as a style reference, not footage)
│  ├─ downloads/elite-industries-brochure.pdf   ⚠ generated placeholder
│  ├─ lib/   jquery + jquery-validation only (bootstrap was removed)
│  └─ favicon.ico
│
├─ tools/                         Python utilities, run from repo root
│  ├─ export_static.py            builds, starts on :5199, crawls, writes dist/
│  ├─ make_logo.py                elite-logo.jpeg → logo.png + logo-light.png
│  ├─ make_product_art.py         generates all 10 product SVGs from one spec
│  ├─ gen_hero_scene.py           ⚠ ORPHANED — its output view no longer exists
│  └─ faststart.py                moves an MP4 moov atom to the front
│
├─ docs/
│  ├─ build-contract.md           CSS class contract, ViewData keys, icon ids, tone.
│  │                              ⚠ describes the LEGACY site.css contract.
│  └─ homepage.md                 ⚠ describes the PREVIOUS homepage. Stale.
│
├─ dist/                          ★ COMMITTED static export — this is what is deployed
├─ artifacts/static-publish/      dotnet publish output used by export_static.py (gitignored)
├─ bin/, obj/                     gitignored
├─ Dockerfile, render.yaml        the Render/container path
├─ elite-logo.jpeg                client-supplied logo source
├─ just a prompt.txt              the original brief
└─ README.md                      ⚠ partly stale — see §8
```

## 5. Routes

| Route | Controller/Action | Notes |
| --- | --- | --- |
| `/` | Home/Index | hero, about, stats, featured-6 product grid |
| `/About` | About/Index | `#overview`, `#ideology`, `#achievements` |
| `/Products` | Products/Index | full listing; `?q=` searches |
| `/Products/Detail/{slug}` | Products/Detail | attribute-routed; param is `slug`, not `id` |
| `/UsedCases` | UsedCases/Index | 17 sectors |
| `/Contact` | Contact/Index | GET + POST |
| `/Home/Privacy` | Home/Privacy | |
| `/page/{slug}` | Pages/Stub | ~45 holding pages |

## 6. Content data

**10 products** (slug = SVG filename = URL segment; renaming one means renaming
the artwork too):

`dunnage-air-bags`, `polyester-composite-strap`, `pp-corrugated-sheet`,
`pet-strap`, `stretch-wrapping-film`, `paper-edge-boards`, `security-seal`
— these seven are `IsFeatured` — plus `cable-ties`, `pp-box-strapping`,
`self-adhesive-tapes`.

`HomeController` asks for `Featured(6)`: the grid is three across, and the
seventh featured product would sit alone on a third row. The count is decided in
the controller; `_Products` renders exactly what it is handed.

**17 industries**, taken from the client's own used-cases pages — agriculture,
education, ports, textile, chemical, rubber/plastic, automobiles, printing,
construction, machinery, solar, transport, glass, ceramic/marble, food &
beverage, healthcare, HVAC. Every sector→product pairing is the client's, not
inferred. A slug not in `ProductCatalog` renders nothing, so the two must stay
in step.

## 7. Conventions

- **Never hard-code company details in a view** — read `CompanyProfile`.
- **Never hard-code a URL** — use tag helpers (`asp-controller`, `asp-action`,
  `asp-route-slug`, `asp-fragment`).
- SEO titles follow `Leading Provider of {Category} for {UseCase} | {Company}`,
  set per page via `ViewData["SeoTitle"]`.
- `_Layout` reads: `Title`, `SeoTitle`, `Description`, `ActiveNav`
  (`home`/`about`/`products`/`usedcases`/`contact`, or `""` for none), `Legacy`.
- Icon sprite ids available today: `i-chevron-down`, `i-chevron-right`,
  `i-arrow-right`, `i-arrow-down`, `i-arrow-up`, `i-close`, `i-menu`, `i-plus`,
  `i-phone`, `i-mail`, `i-pin`, `i-clock`, `i-download`, `i-play`,
  `i-container`, `i-pallet`, `i-crate`, `i-works`, `i-truck`, `i-shield`,
  `i-users`, `i-award`, `i-globe`, `i-linkedin`, `i-facebook`, `i-twitter`,
  `i-youtube`.
- **The brand red is `#E4181F` and it is exact.** Verified 2026-09-04 against
  `https://eliteind.in/assets/css/color.css`, whose only declaration is
  `--theme-color: #e4181f`. Both stylesheet systems already carry it (`--ei-red`
  in `theme.css`, `--orange` in legacy `site.css` — same value under the old
  name), as do the `<meta name="theme-color">`, every in-use SVG, and `dist/`.
  Do not "correct" it. The other reds in eliteind.in's `style.css` (`#dd4b39`,
  `#cd201f`, `#bd081c`, `#e4405f`) are social-brand colours from its template,
  not the palette.
- **Contrast rules for the red are documented at the top of `theme.css`. Read
  them before using a colour.** `--ei-red` on white is 4.72:1 and on
  `--ei-shell` 4.52:1 — which is why `--ei-shell` is `#FAFAFA` and must not be
  darkened without rechecking. Never put dark type on the red; on dark grounds
  the accent becomes `--ei-red-lift`.
- All motion respects `prefers-reduced-motion`; reveals and counters fire once.
- The site is honest by policy: nothing states a claim the client has not made.
  Placeholder figures and unverified inferences are flagged in comments where
  they exist — keep that up.

## 8. Docs that are stale — do not trust these bits

`README.md` and `docs/homepage.md` were written for the **previous** homepage
and still describe files that were deleted in the redesign:

`Views/Home/_HeroScene.cshtml`, `Views/Home/_WorldReach.cshtml`,
`Views/Shared/_IconsHome.cshtml`, `wwwroot/css/home.css`, `wwwroot/js/home.js`,
`wwwroot/img/hero/slide-*.svg`, `wwwroot/lib/bootstrap` — **all gone.**

Also wrong in README: it says 8 products (there are 10), and describes the hero
as a generated isometric packing line (it is now a video-ground band with a
rotating shipping mark). `tools/gen_hero_scene.py` still sits in `tools/` but
writes a view that no longer exists — it is orphaned.

`docs/build-contract.md` documents the **legacy** `site.css` class contract
(`.shell`, `.section`, `.eyebrow`, `.split`) and its icon list. It is still
correct for the eight `Legacy = true` pages and wrong for the homepage, which
uses `ei-`-prefixed classes from `theme.css`/`shell.css`.

**Everything the docs say about `CompanyProfile`, `ProductCatalog`, tag
helpers, SEO, deployment and the static export is still accurate.**

## 9. Deployment

**Live: Cloudflare Pages, static.** `tools/export_static.py` builds the app,
starts it on :5199, crawls every page, copies `wwwroot` in at the root, writes
`404.html` from the error view, and stops the app. Routes are written as
`About/index.html` so every generated link keeps working untouched.

| Cloudflare Pages setting | Value |
| --- | --- |
| Build command | *(empty)* |
| Build output directory | `dist` |
| Framework preset | None |

`dist/` **is committed**. Re-run the export and commit it after any content
change, or the deployed site keeps showing the old copy.

The contact form: a static host cannot take a POST, so `--form-endpoint`
repoints the form at Formspree and strips the antiforgery field. This is the one
place the static build beats the running app — `ContactController` never sent
mail anyway.

**Alternative: Render, containerised.** `render.yaml` + root `Dockerfile`
(SDK stage compiles, `aspnet:8.0` stage ships). Two container facts:
Render injects `$PORT` at start-up so the `ENTRYPOINT` expands it into
`ASPNETCORE_URLS` in a shell; and TLS terminates at Render's proxy, so
`UseHttpsRedirection()` logs "Failed to determine the https port" once and
no-ops — that is correct. **Do not set `ASPNETCORE_HTTPS_PORTS` to silence it**;
it causes a redirect loop. Render's free tier sleeps after 15 min and now wants
a card, which is why static is what runs.

## 10. Known gaps / TODO

1. **The CSS rebuild is unfinished** — 8 views still on legacy `site.css`. §3.
2. **The contact form sends no email.** It validates, logs and PRGs. Wire SMTP
   at the marked `TODO` in `Controllers/ContactController.cs`.
3. **~45 nav destinations are holding pages** under `/page/{slug}`
   (`PagesController`). Copy for those sections does not exist yet. As each is
   written, delete its row from the `Pages` dictionary and give it a real
   controller and view.
4. **The brochure PDF is a generated placeholder** — correct details, not
   designed artwork.
5. **All imagery is SVG illustration, not photography.** No photos were
   supplied. Real product shots would drop straight in at the same paths.
6. **Social links are placeholders** (`.../company/example`) in
   `CompanyProfile`.
7. **The map coordinates are the Bharuch town centroid, not the works.** Right
   town, wrong building — worth correcting by hand.
8. **The office address is labelled "Office" by inference** from its form; worth
   confirming with the client before launch.
9. **`LegalName` deliberately omits "Pvt. Ltd."** — restore it only against the
   certificate of incorporation; it feeds schema.org `legalName`.
10. **Trust counters** (340 projects / 45 employees / 112 clients) are the
    client's own from eliteind.in and are unaudited. `YearsOfExperience` is
    derived from `FoundedYear` so it cannot go stale.
11. **`tools/gen_hero_scene.py` is orphaned** and `wwwroot/video/hero.mp4`
    (20.5 MB) is unreferenced — both are candidates for deletion.
