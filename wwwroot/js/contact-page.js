/* Elite Industries - Contact page.

   Preselects the product a visitor came from. A product page's "Request a
   quote" links to /Contact?product={slug}#enquiry. The running app already
   selects it on the server; on the static host the query string never
   reaches a server, so it is read here instead. Harmless when both run. */
(function () {
  'use strict';

  var slug = new URLSearchParams(window.location.search).get('product');
  if (!slug) { return; }

  var select = document.querySelector('select[name="ProductInterest"]');
  if (!select || select.value) { return; }

  var option = select.querySelector('option[data-slug="' + CSS.escape(slug) + '"]');
  if (option) { select.value = option.value; }
})();
