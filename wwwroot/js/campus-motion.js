/* CampusLib scroll and interaction motion. No external animation library required. */
(() => {
  const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  const revealSelectors = [
    '.hero-copy', '.hero-art-column', '.hero-photo-frame',
    '.cozy-benefits-section', '.benefit-card',
    '.member-cozy-welcome', '.member-welcome-copy',
    '.auth-cozy-note', '.auth-shell',
    '.catalog-cozy-heading', '.search-dock',
    '.card-campus', '.book-card', '.book-card-wrapper',
    '.stat-card', '.dashboard-card',
    '.table-responsive', '.fluffy-table',
    '.category-row', '.admin-welcome',
    '.notification-panel', '.request-card', '.loan-card'
  ];

  if (!reduceMotion && 'IntersectionObserver' in window) {
    const candidates = new Set();
    revealSelectors.forEach(selector => {
      document.querySelectorAll(selector).forEach(el => candidates.add(el));
    });

    const observer = new IntersectionObserver(entries => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          entry.target.classList.add('is-inview');
        } else {
          // Remove the state outside the viewport so scrolling backwards
          // plays the reveal again, rather than only animating once.
          entry.target.classList.remove('is-inview');
        }
      });
    }, { threshold: 0.10, rootMargin: '0px 0px -5% 0px' });

    candidates.forEach((el, index) => {
      if (el.closest('[data-campus-reveal]')) return;
      el.setAttribute('data-campus-reveal', 'up');
      const siblings = el.parentElement
        ? [...el.parentElement.children].filter(node => candidates.has(node))
        : [];
      const position = Math.max(0, siblings.indexOf(el));
      el.style.setProperty('--campus-reveal-delay', `${Math.min(position * 85, 340)}ms`);
      observer.observe(el);
    });
  } else {
    document.querySelectorAll(revealSelectors.join(',')).forEach(el => {
      el.classList.add('is-inview');
    });
  }

  // Small pointer tilt on larger screens only; intentionally subtle.
  if (!reduceMotion && window.matchMedia('(pointer:fine)').matches) {
    document.querySelectorAll('.card-campus-hover, .benefit-card').forEach(card => {
      card.addEventListener('pointermove', event => {
        const rect = card.getBoundingClientRect();
        const x = (event.clientX - rect.left) / rect.width - .5;
        const y = (event.clientY - rect.top) / rect.height - .5;
        card.style.transform = `translateY(-5px) rotateX(${(-y * 2.2).toFixed(2)}deg) rotateY(${(x * 2.2).toFixed(2)}deg)`;
      });
      card.addEventListener('pointerleave', () => { card.style.transform = ''; });
    });
  }
})();
