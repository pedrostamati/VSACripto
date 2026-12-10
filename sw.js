const CACHE_NAME = 'vsa-orderflow-v15-5-18';
const ASSETS = ['./', './index.html', './manifest.json', './icon-192.png', './icon-512.png'];

self.addEventListener('install', (event) => {
  event.waitUntil(
    caches.open(CACHE_NAME).then((cache) => cache.addAll(ASSETS)).then(() => self.skipWaiting())
  );
});

self.addEventListener('activate', (event) => {
  event.waitUntil(
    caches.keys().then((keys) =>
      Promise.all(keys.filter((k) => k !== CACHE_NAME).map((k) => caches.delete(k)))
    ).then(() => self.clients.claim())
  );
});

// v15.5.18: tocar una notificación de alarma trae la app al frente (o la abre)
self.addEventListener('notificationclick', (event) => {
  event.notification.close();
  event.waitUntil(
    self.clients.matchAll({ type: 'window', includeUncontrolled: true }).then((list) => {
      for (const c of list) { if ('focus' in c) return c.focus(); }
      return self.clients.openWindow ? self.clients.openWindow('./') : null;
    })
  );
});

self.addEventListener('fetch', (event) => {
  const url = event.request.url;
  if (event.request.method !== 'GET' || url.includes('binance.com') || url.includes('telegram.org') || url.includes('github.com') || url.includes('deribit.com') || url.includes('coinbase.com') || url.includes('kraken.com') || url.includes('bybit.com') || url.includes('alternative.me') || url.includes('dolarapi.com') || url.includes('llama.fi') || url.includes('mempool.space') || url.includes('coingecko.com') || url.includes('er-api.com') || url.includes('cryptocompare.com') || url.includes('rss2json.com') || url.includes('reddit.com')) {
    return;
  }
  event.respondWith(
    fetch(event.request)
      .then((res) => {
        if (res && res.status === 200 && res.type === 'basic') {
          const clone = res.clone();
          caches.open(CACHE_NAME).then((cache) => cache.put(event.request, clone));
        }
        return res;
      })
      .catch(() => caches.match(event.request))
  );
});
