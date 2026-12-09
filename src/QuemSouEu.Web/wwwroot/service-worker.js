// Em desenvolvimento local, o service worker apenas ativa e repassa requisições
// para não cachear arquivos durante os testes. A versão publicada usa service-worker.published.js.
self.addEventListener('install', () => {
    self.skipWaiting();
});

self.addEventListener('activate', event => {
    event.waitUntil(self.clients.claim());
});

self.addEventListener('fetch', () => {
    // Pass-through padrão do navegador em ambiente de desenvolvimento.
});
