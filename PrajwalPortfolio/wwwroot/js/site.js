/*
 * Portfolio interactions
 * Each feature is independent so one optional element never blocks the rest.
 */
(() => {
  const body = document.body;
  const menu = document.querySelector('.nav-menu');
  const menuToggle = document.querySelector('.nav-toggle');
  const menuClose = document.querySelector('.nav-close');
  const menuBackdrop = document.querySelector('.nav-backdrop');

  // Mobile navigation uses an accessible slide-in drawer instead of a dropdown.
  const setMenuOpen = (open) => {
    menu?.classList.toggle('open', open);
    body.classList.toggle('nav-open', open);
    menuToggle?.setAttribute('aria-expanded', String(open));
  };
  menuToggle?.addEventListener('click', () => setMenuOpen(!menu?.classList.contains('open')));
  menuClose?.addEventListener('click', () => setMenuOpen(false));
  menuBackdrop?.addEventListener('click', () => setMenuOpen(false));
  menu?.querySelectorAll('a').forEach(link => link.addEventListener('click', () => setMenuOpen(false)));
  document.addEventListener('keydown', event => { if (event.key === 'Escape') setMenuOpen(false); });
  window.addEventListener('resize', () => { if (window.innerWidth > 960) setMenuOpen(false); });

  // Reveal content only when motion is welcome; CSS provides a no-motion fallback.
  const revealObserver = new IntersectionObserver(entries => {
    entries.forEach(entry => {
      if (!entry.isIntersecting) return;
      entry.target.classList.add('visible');
      revealObserver.unobserve(entry.target);
    });
  }, { threshold: 0.1 });
  document.querySelectorAll('.reveal').forEach(element => revealObserver.observe(element));

  
  
  
// The dashboard clock and telemetry make the engineering console feel alive
  // without using fake external data or introducing a network dependency.
  const liveClock = document.querySelector('#live-clock');
  const updateClock = () => {
    if (!liveClock) return;
    liveClock.textContent = new Intl.DateTimeFormat('en-GB', {
      timeZone: 'Asia/Kolkata',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
      hour12: false
    }).format(new Date());
  };
  updateClock();
  window.setInterval(updateClock, 1000);
  document.querySelectorAll('[data-telemetry]').forEach(bar => {
    window.requestAnimationFrame(() => { bar.style.width = `${bar.dataset.telemetry}%`; });
  });

  // Search and category state combine, allowing precise project discovery.
  const filterButtons = [...document.querySelectorAll('[data-filter]')];
  const projectCards = [...document.querySelectorAll('.project-card[data-category]')];
  const searchInput = document.querySelector('#project-search');
  const projectCount = document.querySelector('#project-count');
  const emptyState = document.querySelector('#empty-projects');
  let activeFilter = 'all';
  const filterProjects = () => {
    const query = searchInput?.value.trim().toLowerCase() ?? '';
    let visibleCount = 0;
    projectCards.forEach(card => {
      const matchesCategory = activeFilter === 'all' || card.dataset.category === activeFilter;
      const matchesSearch = !query || card.dataset.search.includes(query);
      const isVisible = matchesCategory && matchesSearch;
      card.classList.toggle('hidden', !isVisible);
      if (isVisible) visibleCount += 1;
    });
    if (projectCount) projectCount.textContent = String(visibleCount);
    if (emptyState) emptyState.hidden = visibleCount !== 0;
  };
  filterButtons.forEach(button => button.addEventListener('click', () => {
    activeFilter = button.dataset.filter;
    filterButtons.forEach(item => item.classList.toggle('active', item === button));
    filterProjects();
  }));
  searchInput?.addEventListener('input', filterProjects);

  // Scroll progress and current-section navigation provide orientation on the long page.
  const progress = document.querySelector('.scroll-progress span');
  const header = document.querySelector('.site-header');
  const updateScroll = () => {
    const total = document.documentElement.scrollHeight - window.innerHeight;
    if (progress) progress.style.width = `${total > 0 ? (window.scrollY / total) * 100 : 0}%`;
    header?.classList.toggle('scrolled', window.scrollY > 20);
  };
  window.addEventListener('scroll', updateScroll, { passive: true });
  updateScroll();

  const sectionLinks = document.querySelectorAll('.nav-menu a[href^="/#"]');
  const sectionObserver = new IntersectionObserver(entries => {
    entries.forEach(entry => {
      if (!entry.isIntersecting) return;
      sectionLinks.forEach(link =>
        link.classList.toggle('active', link.getAttribute('href') === `/#${entry.target.id}`));
    });
  }, { rootMargin: '-35% 0px -55% 0px' });
  document.querySelectorAll('main section[id]').forEach(section => sectionObserver.observe(section));

  // Metric values animate once when visible.
  const counterObserver = new IntersectionObserver(entries => {
    entries.forEach(entry => {
      if (!entry.isIntersecting || entry.target.dataset.complete) return;
      entry.target.dataset.complete = 'true';
      const target = Number(entry.target.dataset.count);
      const suffix = entry.target.dataset.suffix ?? '';
      let value = 0;
      const step = Math.max(1, Math.ceil(target / 24));
      const timer = window.setInterval(() => {
        value = Math.min(target, value + step);
        entry.target.textContent = `${value}${suffix}`;
        if (value === target) window.clearInterval(timer);
      }, 35);
    });
  }, { threshold: 0.7 });
  document.querySelectorAll('[data-count]').forEach(counter => counterObserver.observe(counter));

  // Copying an email gives immediate accessible feedback.
  const copyButton = document.querySelector('.copy-email');
  const toast = document.querySelector('.toast');
  copyButton?.addEventListener('click', async () => {
    try {
      await navigator.clipboard.writeText(copyButton.dataset.email);
      copyButton.querySelector('b').textContent = 'Copied';
      toast?.classList.add('show');
      window.setTimeout(() => {
        copyButton.querySelector('b').textContent = 'Copy';
        toast?.classList.remove('show');
      }, 1800);
    } catch {
      window.location.href = `mailto:${copyButton.dataset.email}`;
    }
  });

  // Existing edit page affordances remain functional after the redesign.
  const form = document.querySelector('#portfolio-form');
  const saveBar = document.querySelector('.save-bar');
  const saveState = document.querySelector('#save-state');
  form?.addEventListener('input', (event) => {
    if (event.target.id === 'JobDescription') return;
    saveBar?.classList.add('dirty');
    if (saveState) saveState.textContent = 'You have unsaved changes';
  });
})();






