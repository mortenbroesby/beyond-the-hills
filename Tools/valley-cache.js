// The packager supplies only content-addressed paths, relative to this game's scope.
const files = new Set(VALLEY_FILES.map(path => new URL(path, self.registration.scope).href))
const storageKey = 'valley-assets-v1:' + self.registration.scope

self.addEventListener('install', event => event.waitUntil(self.skipWaiting()))
self.addEventListener('activate', event => {
  event.waitUntil(Promise.all([self.clients.claim(), prune().catch(() => {})]))
})

async function prune() {
  const cache = await caches.open(storageKey)
  for (const key of await cache.keys()) {
    if (!files.has(key.url)) await cache.delete(key)
  }
}

self.addEventListener('fetch', event => {
  const request = event.request
  if (request.method !== 'GET' || request.headers.has('Range') || request.mode === 'navigate') return
  const url = new URL(request.url)
  url.search = ''
  if (!files.has(url.href)) return

  // Keep the response streaming to Unity even when a write is slow or storage is full.
  let write
  const response = (async () => {
    let cache
    try {
      cache = await caches.open(storageKey)
      const hit = await cache.match(url.href)
      if (hit) return hit
    } catch { /* Private browsing can deny storage. */ }
    const result = await fetch(request)
    if (cache && result.status === 200 && !result.redirected &&
        !/text\/html/i.test(result.headers.get('Content-Type') || '')) {
      write = cache.put(url.href, result.clone()).catch(() => {})
    }
    return result
  })()
  event.respondWith(response)
  event.waitUntil(response.then(() => write, () => {}))
})
