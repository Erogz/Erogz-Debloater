// One authored moment: the mock window settles in on first paint.
// Everything else stays still on purpose.

const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
const mock = document.querySelector('.mock');

if (mock && !reduced && 'animate' in mock) {
  mock.animate(
    [
      { opacity: 0, transform: 'translateY(14px) scale(0.985)', filter: 'blur(6px)' },
      { opacity: 1, transform: 'translateY(0) scale(1)', filter: 'blur(0)' }
    ],
    { duration: 620, easing: 'cubic-bezier(0.16, 1, 0.3, 1)', fill: 'both' }
  );
}

// Copy the published checksum, with a short confirmation.
const hashButton = document.querySelector('[data-copy-hash]');
const hash = document.getElementById('sha');

if (hashButton && hash) {
  let timer;
  hashButton.addEventListener('click', async () => {
    try {
      await navigator.clipboard.writeText(hash.textContent.trim());
      hashButton.textContent = 'Copied';
      hashButton.dataset.done = '1';
      clearTimeout(timer);
      timer = setTimeout(() => {
        hashButton.textContent = 'Copy';
        delete hashButton.dataset.done;
      }, 1800);
    } catch {
      hashButton.textContent = 'Select it';
    }
  });
}
