self.importScripts('./service-worker-assets.js');

const cacheNamePrefix = 'quem-sou-eu-offline-cache-';
const cacheName = `${cacheNamePrefix}${self.assetsManifest.version}`;
const offlineAssetsInclude = [/\.dll$/, /\.pdb$/, /\.wasm/, /\.html/, /\.js$/, /\.json$/, /\.css$/, /\.woff$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.svg$/, /\.webmanifest$/, /\.blat$/, /\.dat$/];
const offlineAssetsExclude = [/^service-worker\.js$/];

self.addEventListener('install', event => {
    self.skipWaiting();
    event.waitUntil(onInstall());
});

self.addEventListener('activate', event => {
    event.waitUntil(onActivate());
});

self.addEventListener('fetch', event => {
    event.respondWith(onFetch(event));
});

async function onInstall() {
    const assetsRequests = self.assetsManifest.assets
        .filter(asset => offlineAssetsInclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => !offlineAssetsExclude.some(pattern => pattern.test(asset.url)))
        .map(asset => {
            // index.html e 404.html têm <base href> ajustado no deploy do GitHub Pages após o publish;
            // por isso não validamos integrity para arquivos .html.
            if (asset.url.endsWith('.html')) {
                return new Request(asset.url, { cache: 'no-cache' });
            }

            return new Request(asset.url, { integrity: asset.hash, cache: 'no-cache' });
        });

    const cache = await caches.open(cacheName);
    await cache.addAll(assetsRequests);
}

async function onActivate() {
    const cacheKeys = await caches.keys();
    await Promise.all(
        cacheKeys
            .filter(key => key.startsWith(cacheNamePrefix) && key !== cacheName)
            .map(key => caches.delete(key))
    );

    await self.clients.claim();
}

async function onFetch(event) {
    if (event.request.method !== 'GET') {
        return fetch(event.request);
    }

    const cache = await caches.open(cacheName);

    if (event.request.mode === 'navigate') {
        try {
            return await fetch(event.request);
        } catch {
            return (await cache.match('index.html')) || Response.error();
        }
    }

    const cachedResponse = await cache.match(event.request);
    return cachedResponse || fetch(event.request);
}
