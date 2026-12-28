/* Elite Industries - certificates viewer. A click on a certificate opens it
   full size in a native <dialog>; Esc, the close button or a click on the
   backdrop closes it, and focus returns to the card. */
(function () {
  'use strict';

  var viewer = document.querySelector('[data-ct-viewer]');
  if (!viewer || typeof viewer.showModal !== 'function') { return; }

  var img = viewer.querySelector('[data-ct-viewer-img]');
  var name = viewer.querySelector('[data-ct-viewer-name]');

  Array.prototype.forEach.call(document.querySelectorAll('[data-ct-open]'), function (card) {
    card.addEventListener('click', function () {
      img.src = card.getAttribute('data-ct-src');
      img.alt = card.getAttribute('data-ct-name');
      name.textContent = card.getAttribute('data-ct-name');
      viewer.showModal();
    });
  });

  viewer.addEventListener('click', function (e) {
    if (e.target === viewer) { viewer.close(); }
  });
})();
