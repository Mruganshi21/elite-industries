/* Elite Industries - product detail image deck.
   Two cards: the white one in front shows the photo, the orange one behind
   holds the next photo. Every 5.5 seconds they trade places - the back card
   comes up over the top and the front one sinks behind it - and the card
   now at the back is loaded with the photo after that. Clicking the image
   swaps straight away and restarts the timer. The motion is in
   product-detail.css (.is-swap). */
(function () {
  'use strict';

  var INTERVAL = 5500;
  /* Must match the swap duration in product-detail.css. */
  var SWAP = 450;
  var reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  Array.prototype.forEach.call(document.querySelectorAll('[data-ei-deck]'), function (deck) {
    var images = (deck.getAttribute('data-images') || '').split('|');
    if (images.length < 2) { return; }

    var name = deck.getAttribute('data-name') || '';
    var front = deck.querySelector('.ei-pd-card.is-front');
    var back = deck.querySelector('.ei-pd-card.is-back');
    var current = 0;
    var timer = null;
    var busy = false;

    deck.setAttribute('data-ei-deck-live', '');

    /* Warm the cache so a card never comes up empty. */
    images.forEach(function (src) { new Image().src = src; });

    function load(card, i) {
      var img = card.querySelector('img');
      img.src = images[i];
      img.alt = name + ', image ' + (i + 1) + ' of ' + images.length;
    }

    function settle() {
      front.classList.remove('is-front', 'is-swap');
      back.classList.remove('is-back', 'is-swap');
      front.classList.add('is-back');
      back.classList.add('is-front');
      front.setAttribute('aria-hidden', 'true');
      back.removeAttribute('aria-hidden');

      var t = front; front = back; back = t;
      current = (current + 1) % images.length;
      load(back, (current + 1) % images.length);
      busy = false;
    }

    function next() {
      if (busy) { return; }
      busy = true;

      if (reduceMotion) { settle(); return; }

      front.classList.add('is-swap');
      back.classList.add('is-swap');
      setTimeout(settle, SWAP);
    }

    function restart() {
      clearInterval(timer);
      timer = setInterval(next, INTERVAL);
    }

    deck.addEventListener('click', function () {
      next();
      restart();
    });

    restart();
  });
})();
