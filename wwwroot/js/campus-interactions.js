(() => {
  const overlay = document.getElementById('campusLoader');
  const label = document.getElementById('campusLoaderText');
  if (!overlay) return;
  const show = (text) => { if (label) label.textContent = text || 'Preparing your library...'; overlay.classList.add('is-visible'); overlay.setAttribute('aria-hidden','false'); };
  document.addEventListener('submit', e => {
    const form = e.target;
    if (!(form instanceof HTMLFormElement) || form.dataset.noLoader === 'true' || !form.checkValidity()) return;
    const submit = e.submitter;
    const text = form.dataset.loadingText || submit?.dataset.loadingText || submit?.textContent?.trim() || 'Saving your changes...';
    show(text);
    if (submit) { submit.dataset.originalText = submit.innerHTML; submit.disabled = true; }
  }, true);
  document.addEventListener('click', e => {
    const link = e.target.closest('a[href]');
    if (!link || e.defaultPrevented || e.ctrlKey || e.metaKey || link.target === '_blank' || link.hasAttribute('data-bs-toggle') || link.getAttribute('href').startsWith('#') || link.getAttribute('href').startsWith('javascript:')) return;
    const href = new URL(link.href, window.location.href);
    if (href.origin !== window.location.origin) return;
    show(link.dataset.loadingText || 'Opening your library...');
  });
  window.addEventListener('pageshow', () => { overlay.classList.remove('is-visible'); overlay.setAttribute('aria-hidden','true'); });
  window.CampusLibLoader = { show };
})();
