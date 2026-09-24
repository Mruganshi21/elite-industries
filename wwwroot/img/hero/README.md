# wwwroot/img/hero — the four homepage hero tiles

The hero band (`Views/Home/_Hero.cshtml`, styled by `wwwroot/css/hero.css`)
shows a row of four product photographs, each captioned with the product's
name. A tile with no photograph renders a dashed placeholder instead.

## Dropping a photograph in

1. Put the file in this folder.
2. Open `Views/Home/_Hero.cshtml` and fill the matching row of the `tiles`
   array — the file name and real alt text:

   ```csharp
   new Tile("works-floor.jpeg", "The extrusion line at the Bharuch works", "Manufacturing"),
   ```

   An empty `Src` keeps the placeholder, so the four can land one at a time.
3. Re-run the static export (`python tools/export_static.py ...`) and commit
   `dist/`.

## What the images should be

- **Portrait-ish.** The tiles are taller than they are wide and the image is
  `object-fit: cover`, so a landscape photo loses its sides. Roughly 3:4.
- **About 640x860** is the size the markup declares. Anything at or above that
  is fine; much larger is wasted bytes.
- All four tiles are the **same size**; the row just alternates them up and
  down. No slot is more prominent than another, so order them to read left to
  right rather than saving a "best" one for the middle.
