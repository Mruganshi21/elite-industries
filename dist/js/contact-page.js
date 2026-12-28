/* Elite Industries - Contact page.

   Preselects the product a visitor came from. A product page's "Request a
   quote" links to /Contact?product={slug}#enquiry. The running app already
   selects it on the server; on the static host the query string never
   reaches a server, so it is read here instead. Harmless when both run. */
(function () {
  'use strict';

  // ---- Sending state --------------------------------------------------------
  // Once a submission is on its way, the button says so and cannot be pressed
  // twice. jquery.validate cancels an invalid submit, so this only commits
  // when the form is valid (or when validation has not loaded at all).
  var form = document.querySelector('.ei-ct-form');
  var button = form && form.querySelector('[data-ct-submit]');
  // On the static host the form posts to a mail-forwarding service on another
  // origin. These tell it where to send the visitor afterwards and whose
  // address a reply to the enquiry email should go to.
  var hidden = function (name, value) {
    var input = form.querySelector('input[name="' + name + '"]');
    if (!input) {
      input = document.createElement('input');
      input.type = 'hidden';
      input.name = name;
      form.appendChild(input);
    }
    input.value = value;
  };
  var forwarded = form && new URL(form.action).origin !== window.location.origin;

  if (form && button) {
    form.addEventListener('submit', function (e) {
      if (forwarded) {
        hidden('_next', window.location.origin + '/Contact/?sent=1#enquiry');
        hidden('_replyto', form.querySelector('input[name="Email"]').value);
      }
      if (e.defaultPrevented) { return; }
      var $ = window.jQuery;
      if ($ && $.fn.valid && !$(form).valid()) { return; }
      button.setAttribute('aria-busy', 'true');
      var label = button.querySelector('[data-ct-submit-label]');
      if (label) { label.textContent = 'Sending…'; }
    });

    // Coming back to the page with the Back button restores it from the
    // cache mid-send; put the button back.
    window.addEventListener('pageshow', function () {
      button.removeAttribute('aria-busy');
      var label = button.querySelector('[data-ct-submit-label]');
      if (label) { label.textContent = 'Send enquiry'; }
    });
  }

  // ---- Thank-you message ----------------------------------------------------
  // The forwarding service returns the visitor to ?sent=1.
  if (forwarded && new URLSearchParams(window.location.search).get('sent') === '1') {
    var done = document.createElement('div');
    done.className = 'ei-ct-success';
    done.setAttribute('role', 'status');
    done.innerHTML = '<span class="ei-ct-success-icon" aria-hidden="true"><svg><use href="#i-shield" /></svg></span>' +
      '<p>Thank you. Your enquiry has been sent to our sales desk and we will get back to you shortly.</p>';
    var card = document.getElementById('enquiry');
    card.insertBefore(done, card.firstChild);
  }

  // ---- Product preselect ----------------------------------------------------
  var slug = new URLSearchParams(window.location.search).get('product');
  if (!slug) { return; }

  var select = document.querySelector('select[name="ProductInterest"]');
  if (!select || select.value) { return; }

  var option = select.querySelector('option[data-slug="' + CSS.escape(slug) + '"]');
  if (option) { select.value = option.value; }
})();
