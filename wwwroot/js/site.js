(function () {
  // Sticky header shadow
  var header = document.getElementById('sf-header');
  if (header) {
    var onScroll = function () {
      if (window.scrollY > 12) header.classList.add('is-scrolled');
      else header.classList.remove('is-scrolled');
    };
    onScroll();
    window.addEventListener('scroll', onScroll, { passive: true });
  }

  // Mobile navigation drawer
  var menuBtn = document.getElementById('sf-menu-toggle');
  var mobileNav = document.getElementById('sf-mobile-nav');
  if (menuBtn && mobileNav) {
    menuBtn.addEventListener('click', function () {
      var open = mobileNav.classList.toggle('is-open');
      menuBtn.setAttribute('aria-expanded', open ? 'true' : 'false');
    });
    mobileNav.querySelectorAll('a').forEach(function (link) {
      link.addEventListener('click', function () {
        mobileNav.classList.remove('is-open');
        menuBtn.setAttribute('aria-expanded', 'false');
      });
    });
  }

  // AI Solutions category filter tabs
  var tabButtons = document.querySelectorAll('[data-sf-tab]');
  var solutionCards = document.querySelectorAll('[data-sf-category]');
  if (tabButtons.length && solutionCards.length) {
    tabButtons.forEach(function (btn) {
      btn.addEventListener('click', function () {
        var target = btn.getAttribute('data-sf-tab');
        tabButtons.forEach(function (b) {
          var active = b === btn;
          b.classList.toggle('is-active', active);
          b.setAttribute('aria-selected', active ? 'true' : 'false');
        });
        solutionCards.forEach(function (card) {
          var cat = card.getAttribute('data-sf-category');
          var show = target === 'all' || cat === target;
          card.classList.toggle('sf-hidden', !show);
        });
      });
    });
  }

  // FAQ Accordion
  var faqTriggers = document.querySelectorAll('[data-sf-faq-trigger]');
  faqTriggers.forEach(function (trigger) {
    trigger.addEventListener('click', function () {
      var item = trigger.closest('.sf-faq-item');
      if (!item) return;
      var wasOpen = item.classList.contains('is-open');
      document.querySelectorAll('.sf-faq-item').forEach(function (other) {
        other.classList.remove('is-open');
        var t = other.querySelector('[data-sf-faq-trigger]');
        if (t) t.setAttribute('aria-expanded', 'false');
      });
      if (!wasOpen) {
        item.classList.add('is-open');
        trigger.setAttribute('aria-expanded', 'true');
      }
    });
  });

  // Footer Newsletter Form (POST /api/newsletter)
  var newsletterForm = document.getElementById('sf-newsletter-form');
  if (newsletterForm) {
    newsletterForm.addEventListener('submit', function (e) {
      e.preventDefault();
      var input = newsletterForm.querySelector('input[type="email"]');
      var errorEl = document.getElementById('sf-newsletter-error');
      var successEl = document.getElementById('sf-newsletter-success');
      var submitBtn = newsletterForm.querySelector('button[type="submit"]');
      var email = (input && input.value || '').trim();

      if (!email || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
        if (errorEl) errorEl.classList.remove('sf-hidden');
        return;
      }
      if (errorEl) errorEl.classList.add('sf-hidden');

      var origLabel = submitBtn.textContent;
      submitBtn.disabled = true;
      submitBtn.textContent = submitBtn.getAttribute('data-loading') || 'Subscribing...';

      fetch('/api/newsletter', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email: email })
      })
        .then(function (r) {
          if (!r.ok) throw new Error('Request failed');
          newsletterForm.classList.add('sf-hidden');
          if (successEl) successEl.classList.remove('sf-hidden');
        })
        .catch(function () {
          if (errorEl) errorEl.classList.remove('sf-hidden');
        })
        .finally(function () {
          submitBtn.disabled = false;
          submitBtn.textContent = origLabel;
        });
    });
  }

  // Contact / Consultation Forms (POST /api/contact)
  var contactForms = document.querySelectorAll('[data-sf-contact-form]');
  contactForms.forEach(function (form) {
    var wrapper = form.closest('[data-sf-contact-wrapper]');
    var errorEl = wrapper ? wrapper.querySelector('[data-sf-contact-error]') : null;
    var successBox = wrapper ? wrapper.querySelector('[data-sf-contact-success]') : null;
    var resetBtn = wrapper ? wrapper.querySelector('[data-sf-contact-reset]') : null;

    if (resetBtn) {
      resetBtn.addEventListener('click', function () {
        if (successBox) successBox.classList.add('sf-hidden');
        form.classList.remove('sf-hidden');
      });
    }

    form.addEventListener('submit', function (e) {
      e.preventDefault();
      var name = (form.querySelector('[name="name"]').value || '').trim();
      var email = (form.querySelector('[name="email"]').value || '').trim();
      var company = (form.querySelector('[name="company"]').value || '').trim();
      var topic = (form.querySelector('[name="topic"]').value || '').trim();
      var message = (form.querySelector('[name="message"]').value || '').trim();
      var source = form.getAttribute('data-sf-source') || 'website';

      if (!name || !email || !message) {
        if (errorEl) {
          errorEl.textContent = form.getAttribute('data-msg-required') || 'Please fill in all required fields.';
          errorEl.classList.remove('sf-hidden');
        }
        return;
      }
      if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
        if (errorEl) {
          errorEl.textContent = form.getAttribute('data-msg-email') || 'Please enter a valid email address.';
          errorEl.classList.remove('sf-hidden');
        }
        return;
      }
      if (errorEl) errorEl.classList.add('sf-hidden');

      var btn = form.querySelector('button[type="submit"]');
      var origText = btn.textContent;
      btn.disabled = true;
      btn.textContent = btn.getAttribute('data-loading') || 'Sending...';

      fetch('/api/contact', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          name: name,
          email: email,
          company: company,
          topic: topic,
          message: message,
          source: source
        })
      })
        .then(function (r) {
          if (!r.ok) throw new Error('Request failed');
          form.reset();
          form.classList.add('sf-hidden');
          if (successBox) successBox.classList.remove('sf-hidden');
        })
        .catch(function () {
          var fallbackEmail = form.getAttribute('data-fallback-email') || 'info@simplifaiit.com';
          var subj = encodeURIComponent('Consultation Request: ' + topic);
          var body = encodeURIComponent('Name: ' + name + '\nCompany: ' + (company || 'N/A') + '\nEmail: ' + email + '\n\n' + message);
          window.location.href = 'mailto:' + fallbackEmail + '?subject=' + subj + '&body=' + body;
        })
        .finally(function () {
          btn.disabled = false;
          btn.textContent = origText;
        });
    });
  });
})();
