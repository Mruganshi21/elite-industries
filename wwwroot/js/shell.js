/* Elite Industries - site shell behaviour. */
(function () {
  'use strict';

  var header = document.querySelector('[data-hd]');
  if (!header) { return; }

  var nav = header.querySelector('[data-hd-nav]');
  var burger = header.querySelector('[data-hd-burger]');
  var scrim = header.querySelector('[data-hd-scrim]');

  var triggers = Array.prototype.slice.call(header.querySelectorAll('[data-hd-trigger]'));
  var tabLinks = Array.prototype.slice.call(header.querySelectorAll('[data-hd-tab]'));

  /* The breakpoint lives in shell.css too. */
  var mobileQuery = window.matchMedia('(max-width: 999.98px)');

  /* Hover-to-open is a pointer affordance. A touch device reports (hover:none)
     and would otherwise fire a synthetic mouseenter on tap, opening the panel
     and immediately toggling it shut again on the click that follows. */
  var pointerQuery = window.matchMedia('(hover: hover) and (pointer: fine)');


  /* ====================================================================== */
  /* Scroll lock                                                            */
  /* ====================================================================== */
  /* A counter, not a flag. */

  var lockDepth = 0;

  var scrollLock = window.eiScrollLock || {
    lock: function () {
      lockDepth += 1;
      document.documentElement.classList.add('ei-noscroll');
      document.body.classList.add('ei-noscroll');
    },
    release: function () {
      lockDepth = Math.max(0, lockDepth - 1);
      if (lockDepth === 0) {
        document.documentElement.classList.remove('ei-noscroll');
        document.body.classList.remove('ei-noscroll');
      }
    }
  };
  window.eiScrollLock = scrollLock;


  /* ====================================================================== */
  /* Scrolled and folded states                                             */
  /* ====================================================================== */
  /* Two thresholds. */

  var SCROLLED_AT = 10;
  var CONDENSE_AT = 96;
  var scrolled = false;
  var condensed = false;
  var ticking = false;

  function readScroll() {
    var y = window.pageYOffset;
    var nextScrolled = y > SCROLLED_AT;
    var nextCondensed = y > CONDENSE_AT;
    if (nextScrolled !== scrolled) {
      scrolled = nextScrolled;
      header.classList.toggle('is-scrolled', scrolled);
    }
    if (nextCondensed !== condensed) {
      condensed = nextCondensed;
      header.classList.toggle('is-condensed', condensed);
    }
    ticking = false;
  }

  window.addEventListener('scroll', function () {
    /* Passive, and coalesced into one rAF - the listener fires far more often
       than the class can meaningfully change. */
    if (!ticking) {
      ticking = true;
      window.requestAnimationFrame(readScroll);
    }
  }, { passive: true });

  readScroll();


  /* ====================================================================== */
  /* Dropdowns                                                              */
  /* ====================================================================== */

  function panelFor(trigger) {
    return document.getElementById(trigger.getAttribute('aria-controls'));
  }

  function isOpen(trigger) {
    return trigger.getAttribute('aria-expanded') === 'true';
  }

  /* A panel opened by a click is pinned: it stays open when the pointer
     leaves and only closes on another click (the trigger again, or anywhere
     outside the header) or Escape. Hover-opened panels are not pinned. */
  function isPinned(trigger) {
    return trigger.hasAttribute('data-hd-pinned');
  }

  function setPanel(trigger, open, pinned) {
    var panel = panelFor(trigger);
    trigger.toggleAttribute('data-hd-pinned', !!(open && pinned));
    trigger.setAttribute('aria-expanded', open ? 'true' : 'false');
    if (panel) { panel.classList.toggle('is-open', open); }
  }

  /* `except` keeps the caller from closing the panel it is about to open -
     otherwise moving between two triggers would close and reopen the same one
     when the pointer crosses it. */
  function closeAllPanels(except) {
    triggers.forEach(function (t) {
      if (t !== except) { setPanel(t, false); }
    });
  }

  function openPanel(trigger, pinned) {
    closeAllPanels(trigger);
    setPanel(trigger, true, pinned);
  }

  triggers.forEach(function (trigger) {
    var tab = trigger.closest('.ei-hd-tab');

    /* A <button> already fires click on Enter and Space, so there is no
       separate key handler here: adding one would double-toggle the panel. */
    trigger.addEventListener('click', function (event) {
      /* A trigger that is a link (About Us, Products) goes to its page on desktop; the
         dropdown is reached by hover there. In the mobile menu the tap opens
         the accordion instead, which holds a link to the page. */
      if (trigger.tagName === 'A' && !mobileQuery.matches) { return; }
      if (trigger.tagName === 'A') { event.preventDefault(); }

      /* Clicking a panel that hover opened pins it rather than closing it. */
      if (isOpen(trigger) && isPinned(trigger)) { setPanel(trigger, false); } else { openPanel(trigger, true); }
    });

    if (!tab) { return; }

    tab.addEventListener('mouseenter', function () {
      /* A pinned panel stays put while the pointer wanders over other tabs. */
      if (triggers.some(isPinned)) { return; }
      if (pointerQuery.matches && !mobileQuery.matches && !isOpen(trigger)) { openPanel(trigger, false); }
    });

    tab.addEventListener('mouseleave', function () {
      if (pointerQuery.matches && !mobileQuery.matches && !isPinned(trigger)) { setPanel(trigger, false); }
    });

    /* Tabbing off the last link in a panel should close it. Checking the
       related target rather than a timer means a click that moves focus
       elsewhere in the panel does not trip it. */
    tab.addEventListener('focusout', function (event) {
      if (mobileQuery.matches) { return; }
      /* No related target means focus left the page (another window) or a
         click landed on nothing focusable; the document click handler
         covers the latter, and the former should not close a pinned panel. */
      if (event.relatedTarget && !tab.contains(event.relatedTarget)) {
        setPanel(trigger, false);
      }
    });
  });


  /* ====================================================================== */
  /* Slide-in panel                                                         */
  /* ====================================================================== */

  var navOpen = false;

  function setNav(open) {
    if (!nav || !burger || open === navOpen) { return; }
    navOpen = open;

    nav.classList.toggle('is-open', open);
    burger.setAttribute('aria-expanded', open ? 'true' : 'false');
    burger.setAttribute('aria-label', open ? 'Close menu' : 'Open menu');
    if (scrim) { scrim.classList.toggle('is-open', open); }

    if (open) { scrollLock.lock(); } else { scrollLock.release(); }

    /* Accordions left expanded would be the first thing visible next time the
       panel opens, which reads as the panel having remembered a state nobody
       set. Close them on the way out. */
    if (!open) { closeAllPanels(null); }
  }

  if (burger) {
    burger.addEventListener('click', function () { setNav(!navOpen); });
  }

  if (scrim) {
    scrim.addEventListener('click', function () { setNav(false); });
  }


  /* ====================================================================== */
  /* Global dismissal                                                       */
  /* ====================================================================== */

  document.addEventListener('click', function (event) {
    if (header.contains(event.target)) { return; }
    closeAllPanels(null);
    setNav(false);
  });

  document.addEventListener('keydown', function (event) {
    if (event.key !== 'Escape') { return; }

    /* Escape returns focus to whatever opened the thing it closed. Without
       that a keyboard visitor is dropped at the top of the document and has to
       tab back to where they were. */
    var openTrigger = triggers.filter(isOpen)[0];

    if (openTrigger) {
      setPanel(openTrigger, false);
      openTrigger.focus();
      return;
    }

    if (navOpen) {
      setNav(false);
      if (burger) { burger.focus(); }
    }
  });


  /* ====================================================================== */
  /* Arrow keys across the tab row                                          */
  /* ====================================================================== */
  /* Tab still walks every link in order - this only adds the left/right
      movement a menubar is expected to have. */

  function focusTab(index) {
    var wrapped = (index + tabLinks.length) % tabLinks.length;
    tabLinks[wrapped].focus();
  }

  tabLinks.forEach(function (link, index) {
    link.addEventListener('keydown', function (event) {
      if (event.key === 'ArrowRight') {
        event.preventDefault();
        focusTab(index + 1);
      } else if (event.key === 'ArrowLeft') {
        event.preventDefault();
        focusTab(index - 1);
      } else if (event.key === 'ArrowDown' && link.hasAttribute('data-hd-trigger')) {
        event.preventDefault();
        openPanel(link);
        var panel = panelFor(link);
        var first = panel && panel.querySelector('a');
        if (first) { first.focus(); }
      }
    });
  });


  /* ====================================================================== */
  /* Breakpoint changes                                                     */
  /* ====================================================================== */
  /* Crossing the breakpoint re-parents the nav from a slide-in panel to a tab
      row and back. */

  function onBreakpoint() {
    closeAllPanels(null);
    setNav(false);
  }

  if (typeof mobileQuery.addEventListener === 'function') {
    mobileQuery.addEventListener('change', onBreakpoint);
  } else if (typeof mobileQuery.addListener === 'function') {
    /* Safari below 14. */
    mobileQuery.addListener(onBreakpoint);
  }
})();
