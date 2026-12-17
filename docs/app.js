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

  const metas = I18N ? (document.documentElement.dataset.page === 'store' ? I18N.storeMeta : I18N.meta) : null;
  const meta = metas ? metas[code] : null;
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

  syncMotionButton();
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

// ---------- ambient particles and motion control ----------

const fxColors = ['#7fb4ff', '#4cc2ff', '#eef2f8', '#9cc8ff'];
const fxSoft = 'rgba(127, 180, 255, 0.48)';

function unit(seed, i, salt = 0) {
  let n = (Math.imul(seed, 374761393) + Math.imul(i, 668265263) + Math.imul(salt, 2147483647)) | 0;
  n = Math.imul(n ^ (n >>> 13), 1274126177);
  n ^= n >>> 16;
  return (n >>> 8) / 16777216;
}

function addFxParticle(layer, kind, variant, x, y, size, color, dur, delay) {
  const el = document.createElement('span');
  el.className = `fx-p ${kind} ${variant}`;
  el.style.setProperty('--x', `${x.toFixed(1)}%`);
  el.style.setProperty('--y', `${y.toFixed(1)}%`);
  el.style.setProperty('--s', `${size.toFixed(1)}px`);
  el.style.setProperty('--c', color);
  el.style.setProperty('--dur', `${dur.toFixed(2)}s`);
  el.style.setProperty('--delay', `${delay.toFixed(2)}s`);
  layer.appendChild(el);
}

function fillParticles(layer, seed, density) {
  let i = 0;
  for (let j = 0; j < density.motes; j++, i++) {
    const dur = 8.6 + unit(seed, i, 11) * 5.4;
    addFxParticle(
      layer, 'fx-mote', `fx-k-mote-${'abcd'[j % 4]}`,
      3 + unit(seed, i, 2) * 94, 8 + unit(seed, i, 5) * 84,
      2.2 + unit(seed, i, 7) * 3.0, fxColors[j % 4],
      dur, -unit(seed, i, 13) * dur,
    );
  }
  for (let j = 0; j < density.dust; j++, i++) {
    const dur = 14.2 + unit(seed, i, 29) * 6.4;
    addFxParticle(
      layer, 'fx-dust', `fx-k-dust-${'ab'[j % 2]}`,
      3 + unit(seed, i, 17) * 94, 6 + unit(seed, i, 19) * 88,
      1.0 + unit(seed, i, 23) * 1.1, fxColors[(j + 1) % 4],
      dur, -unit(seed, i, 31) * dur,
    );
  }
  for (let j = 0; j < density.bokeh; j++, i++) {
    const left = j % 2 === 0;
    const dur = 16.4 + unit(seed, i, 53) * 5.2;
    addFxParticle(
      layer, 'fx-bokeh', 'fx-k-bokeh',
      left ? 2 + unit(seed, i, 37) * 22 : 70 + unit(seed, i, 41) * 27,
      10 + unit(seed, i, 43) * 76, 52 + unit(seed, i, 47) * 68, fxSoft,
      dur, -unit(seed, i, 59) * dur,
    );
  }
  for (let j = 0; j < density.glow; j++, i++) {
    const dur = 9.4 + unit(seed, i, 73) * 3.4;
    addFxParticle(
      layer, 'fx-glow', 'fx-k-glow',
      5 + unit(seed, i, 61) * 90, 10 + unit(seed, i, 67) * 80,
      18 + unit(seed, i, 71) * 18, fxSoft,
      dur, -unit(seed, i, 79) * dur,
    );
  }
  for (let j = 0; j < density.spark; j++, i++) {
    const dur = 6.4 + unit(seed, i, 101) * 3.6;
    addFxParticle(
      layer, 'fx-spark', 'fx-k-spark',
      4 + unit(seed, i, 83) * 92, 8 + unit(seed, i, 89) * 84,
      8.5 + unit(seed, i, 97) * 6, fxColors[(j + 2) % 4],
      dur, -unit(seed, i, 103) * dur,
    );
  }
}

function addLogoOrbit(img, seed, rings) {
  if (!img || !img.parentNode) return;
  const wrap = document.createElement('span');
  wrap.className = 'logo-orbit';
  img.parentNode.insertBefore(wrap, img);
  wrap.appendChild(img);
  rings.forEach((ring, ringIndex) => {
    const orbit = document.createElement('span');
    orbit.className = `logo-orbit-ring${ring.reverse ? ' is-reverse' : ''}`;
    orbit.setAttribute('aria-hidden', 'true');
    orbit.style.setProperty('--size', `${ring.size}px`);
    const spin = document.createElement('span');
    spin.className = 'logo-orbit-spin';
    spin.style.setProperty('--dur', `${ring.dur}s`);
    spin.style.setProperty('--delay', `${(-ring.dur * ring.phase).toFixed(2)}s`);
    for (let j = 0; j < ring.count; j++) {
      const angle = ((ring.offset + (j * 360) / ring.count) * Math.PI) / 180;
      const dot = document.createElement('span');
      dot.className = 'logo-orbit-dot';
      dot.style.setProperty('--x', `${(50 + 46 * Math.cos(angle)).toFixed(2)}%`);
      dot.style.setProperty('--y', `${(50 + 46 * Math.sin(angle)).toFixed(2)}%`);
      dot.style.setProperty('--s', `${(ring.dotSize + ((j + ringIndex) % 3) * 0.45).toFixed(2)}px`);
      dot.style.setProperty('--c', fxColors[(j + ringIndex) % 3]);
      const dur = ring.dotDur + (j % 4) * 0.8;
      dot.style.setProperty('--dur', `${dur.toFixed(2)}s`);
      dot.style.setProperty('--delay', `${(-dur * (0.2 + unit(seed + ringIndex, j, 7) * 0.8)).toFixed(2)}s`);
      spin.appendChild(dot);
    }
    orbit.appendChild(spin);
    wrap.appendChild(orbit);
  });
}

const fxLayers = [];
const heroEl = document.querySelector('.hero');
if (heroEl) {
  const layer = document.createElement('div');
  layer.className = 'fx hero-fx';
  layer.setAttribute('aria-hidden', 'true');
  heroEl.prepend(layer);
  fillParticles(layer, 11, { motes: 20, dust: 12, bokeh: 5, glow: 5, spark: 6 });
  fxLayers.push(heroEl);
}

const installEl = document.querySelector('.install');
if (installEl) {
  const layer = document.createElement('div');
  layer.className = 'fx install-fx';
  layer.setAttribute('aria-hidden', 'true');
  installEl.prepend(layer);
  fillParticles(layer, 29, { motes: 14, dust: 8, bokeh: 3, glow: 4, spark: 4 });
  fxLayers.push(installEl);
}

addLogoOrbit(document.querySelector('.mock-bar img'), 31, [
  { size: 30, count: 6, dur: 24, reverse: false, offset: -90, phase: 0.18, dotDur: 6.8, dotSize: 2.8 },
]);
addLogoOrbit(document.querySelector('.install-logo'), 37, [
  { size: 68, count: 7, dur: 26, reverse: false, offset: -90, phase: 0.22, dotDur: 7.0, dotSize: 3.6 },
  { size: 88, count: 5, dur: 42, reverse: true, offset: -62, phase: 0.55, dotDur: 8.0, dotSize: 3.2 },
]);

if ('IntersectionObserver' in window) {
  const idle = new IntersectionObserver((entries) => {
    for (const entry of entries) {
      entry.target.classList.toggle('fx-idle', !entry.isIntersecting);
    }
  }, { rootMargin: '120px' });
  fxLayers.forEach((el) => idle.observe(el));
}

const root = document.documentElement;
const MOTION_KEY = 'erogz.motion';
const motionToggle = document.querySelector('[data-motion-toggle]');
const motionLabel = motionToggle ? motionToggle.querySelector('[data-motion-label]') : null;
const motionIcon = motionToggle ? motionToggle.querySelector('use') : null;
let motionPaused = false;
try {
  motionPaused = localStorage.getItem(MOTION_KEY) === 'paused';
} catch {
  // Storage can be disabled; motion still works for this visit.
}
root.classList.toggle('motion-paused', motionPaused);
root.classList.toggle('page-hidden', document.hidden);
document.addEventListener('visibilitychange', () => {
  root.classList.toggle('page-hidden', document.hidden);
});

function syncMotionButton() {
  if (!motionToggle) return;
  motionToggle.hidden = false;
  root.classList.toggle('motion-paused', motionPaused);
  if (motionLabel) motionLabel.textContent = translate(motionPaused ? 'Play motion' : 'Pause motion');
  if (motionIcon) motionIcon.setAttribute('href', motionPaused ? '#i-play' : '#i-pause');
}

if (motionToggle) {
  motionToggle.addEventListener('click', () => {
    motionPaused = !motionPaused;
    try {
      localStorage.setItem(MOTION_KEY, motionPaused ? 'paused' : 'on');
    } catch {
      // Storage can be disabled; the toggle still applies for this visit.
    }
    syncMotionButton();
  });
}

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
