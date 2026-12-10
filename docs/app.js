// The window settles in on first paint, then follows the pointer.
// Sections, the step rail and the journal lines each enter once, on arrival.

const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
const mock = document.querySelector('.mock');

if (mock && !reduced && 'animate' in mock) {
  mock.animate(
    [
      { opacity: 0, transform: 'translateY(14px) scale(0.985)', filter: 'blur(6px)' },
      { opacity: 1, transform: 'translateY(0) scale(1)', filter: 'blur(0)' }
    ],
    { duration: 620, easing: 'cubic-bezier(0.16, 1, 0.3, 1)', fill: 'backwards' }
  );
}

const hero = document.querySelector('.hero');
const finePointer = window.matchMedia('(hover: hover) and (pointer: fine)');

if (mock && hero && !reduced && finePointer.matches) {
  let box = null;
  let last = null;
  let frame = 0;

  const measure = () => {
    box = mock.getBoundingClientRect();
  };

  const render = () => {
    frame = 0;
    if (!box || !last) return;
    const x = (last.clientX - box.left - box.width / 2) / box.width;
    const y = (last.clientY - box.top - box.height / 2) / box.height;
    mock.style.transform =
      `translate3d(${(x * 8).toFixed(2)}px, ${(y * 8).toFixed(2)}px, 0)` +
      ` rotateX(${(-y * 1.2).toFixed(2)}deg) rotateY(${(x * 1.6).toFixed(2)}deg)`;
  };

  hero.addEventListener('pointerenter', measure);
  hero.addEventListener('pointermove', (event) => {
    if (!box) measure();
    last = event;
    if (!frame) frame = requestAnimationFrame(render);
  });
  hero.addEventListener('pointerleave', () => {
    last = null;
    mock.style.transform = '';
  });
  window.addEventListener('resize', measure);
}

// Enter once, then stay. Nothing re-animates on the way back up.
const reveals = document.querySelectorAll('[data-reveal], [data-inview]');
const seen = !reduced && 'IntersectionObserver' in window
  ? new IntersectionObserver((entries) => {
      for (const entry of entries) {
        if (!entry.isIntersecting) continue;
        entry.target.classList.add('is-in');
        seen.unobserve(entry.target);
      }
    }, { rootMargin: '0px 0px -10% 0px' })
  : null;

if (seen) reveals.forEach((el) => seen.observe(el));
else reveals.forEach((el) => el.classList.add('is-in'));

// The bar marks the section the reader is in.
const navLinks = [...document.querySelectorAll('.bar nav a[href^="#"]')];
const navTargets = navLinks.map((link) => document.querySelector(link.hash)).filter(Boolean);
const inBand = new Set();

const navSpy = navTargets.length && 'IntersectionObserver' in window
  ? new IntersectionObserver((entries) => {
      for (const entry of entries) {
        if (entry.isIntersecting) inBand.add(entry.target.id);
        else inBand.delete(entry.target.id);
      }
      const target = navTargets.filter((item) => inBand.has(item.id)).pop();
      const id = target ? target.id : null;
      for (const link of navLinks) {
        const current = id !== null && link.hash === `#${id}`;
        link.classList.toggle('is-current', current);
        if (current) link.setAttribute('aria-current', 'location');
        else link.removeAttribute('aria-current');
      }
    }, { rootMargin: '-8% 0px -84% 0px' })
  : null;

if (navSpy) navTargets.forEach((target) => navSpy.observe(target));

// ---------- language ----------

const I18N = window.ErogzI18n;
const SUPPORTED = I18N ? I18N.languages : ['en'];
const LANG_KEY = 'erogz.lang';
const params = new URLSearchParams(location.search);

const textMaps = { en: {} };
const htmlMaps = { en: {} };
let current = 'en';

if (I18N) {
  textMaps.en = Object.fromEntries(Object.keys(I18N.text).map((key) => [key, key]));

  I18N.order.forEach((code, index) => {
    const map = {};
    for (const [key, values] of Object.entries(I18N.text)) {
      map[key] = values[index];
    }
    textMaps[code] = map;

    const html = {};
    for (const [key, values] of Object.entries(I18N.html)) {
      html[key] = values[index];
    }
    htmlMaps[code] = html;
  });
}

const EN_KEYS = new Set(I18N ? Object.keys(I18N.text) : []);
const textNodes = [];
const htmlNodes = [...document.querySelectorAll('[data-i18n-html]')];

for (const el of htmlNodes) {
  const key = el.dataset.i18nHtml;
  el.dataset.enHtml = el.innerHTML;
  htmlMaps.en[key] = el.innerHTML;
}

const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
let node;
while ((node = walker.nextNode())) {
  const parent = node.parentElement;
  if (!parent) continue;
  if (parent.closest('code, pre, script, style, svg, [data-i18n-html], #lang-switch, [data-no-i18n]')) continue;
  const en = node.nodeValue;
  const key = en.trim();
  if (key && EN_KEYS.has(key)) {
    textNodes.push({ node, en, key });
  }
}

function setMeta(attribute, name, value) {
  const el = document.querySelector(`meta[${attribute}="${name}"]`);
  if (el) el.setAttribute('content', value);
}

function translate(key) {
  return (textMaps[current] && textMaps[current][key]) || key;
}

function applyLanguage(code, fromUser) {
  if (!SUPPORTED.includes(code)) code = 'en';
  current = code;
  document.documentElement.lang = code;

  const meta = I18N && I18N.meta ? I18N.meta[code] : null;
  if (meta) {
    document.title = meta.title;
    setMeta('name', 'description', meta.description);
    setMeta('property', 'og:description', meta.og);
    setMeta('property', 'og:locale', meta.locale);
  }

  const map = textMaps[code] || {};
  for (const entry of textNodes) {
    const value = map[entry.key];
    entry.node.nodeValue = value !== undefined ? entry.en.replace(entry.key, value) : entry.en;
  }

  for (const el of htmlNodes) {
    const key = el.dataset.i18nHtml;
    el.innerHTML = htmlMaps[code][key] || el.dataset.enHtml;
  }

  for (const el of document.querySelectorAll('[data-i18n-aria]')) {
    const key = el.dataset.i18nAria;
    el.setAttribute('aria-label', map[key] || key);
  }

  const select = document.getElementById('lang-switch');
  if (select) select.value = code;
  try {
    localStorage.setItem(LANG_KEY, code);
  } catch {
    // Storage can be disabled; the language still applies for this visit.
  }

  if (fromUser && location.protocol !== 'file:') {
    const url = new URL(location.href);
    url.searchParams.set('lang', code);
    history.replaceState(null, '', url);
  }
}

const fromUrl = (params.get('lang') || '').toLowerCase().slice(0, 2);
let saved = '';
try {
  saved = (localStorage.getItem(LANG_KEY) || '').toLowerCase().slice(0, 2);
} catch {
  // Ignore blocked storage.
}
const browser = (navigator.languages || [navigator.language || 'en'])
  .map((value) => String(value).toLowerCase().slice(0, 2));
const initial = [fromUrl, saved, ...browser].find((code) => SUPPORTED.includes(code)) || 'en';

applyLanguage(initial, false);

const langSelect = document.getElementById('lang-switch');
if (langSelect) {
  langSelect.addEventListener('change', () => applyLanguage(langSelect.value, true));
}

// Copy the published checksum, with a short confirmation.
const hashButton = document.querySelector('[data-copy-hash]');
const hash = document.getElementById('sha');

if (hashButton && hash) {
  let timer;
  hashButton.addEventListener('click', async () => {
    try {
      await navigator.clipboard.writeText(hash.textContent.trim());
      hashButton.textContent = translate('Copied');
      hashButton.dataset.done = '1';
      clearTimeout(timer);
      timer = setTimeout(() => {
        hashButton.textContent = translate('Copy');
        delete hashButton.dataset.done;
      }, 1800);
    } catch {
      hashButton.textContent = translate('Select it');
    }
  });
}
