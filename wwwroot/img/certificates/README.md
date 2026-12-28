# Certificates

Every image or PDF in this folder is shown on /About/Certificates, in name
order. The file name becomes the caption: `01-iso-9001-2015.jpg` shows as
"ISO 9001 2015" (a leading number only sets the order and is dropped).

- Images: `.jpg`, `.jpeg`, `.png`, `.webp` — open full size in a viewer.
- PDFs: `.pdf` — shown as a card that opens the PDF in a new tab. Add an image
  of the first page with the same name (e.g. `02-gst.pdf` + `02-gst.jpg`) and
  the card shows that image as its preview.

Each card shows a round logo badge, a title and a one-line description. Set those
for a file in the `details` list at the top of `Views/About/Certificates.cshtml`,
keyed by the file name without its extension. A file not listed there still
shows, titled from its file name, with a plain award badge. Logos live in `img/certificate-marks/` (outside
this folder, so they are not listed as certificates themselves).

Only add certificates the client actually holds and has supplied.
