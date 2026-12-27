import {clientsClaim} from 'workbox-core/clientsClaim.js'
import {registerRoute} from 'workbox-routing/registerRoute.js'
import {CacheFirst} from 'workbox-strategies/CacheFirst.js'

// Packaging injects only immutable paths. The release query is for delivery
// verification. Content hashes in the path identify the bytes across versions.
const scope = self.registration.scope
const files = new Set(VALLEY_FILES.map(path => new URL(path, scope).href))
const cacheName = 'valley-assets-v1:' + scope
function key(url) {
  return url.origin + url.pathname
}

self.addEventListener('install', event => event.waitUntil(self.skipWaiting()))
clientsClaim()
self.addEventListener('activate', event => event.waitUntil(prune().catch(() => {})))
async function prune() {
  const cache = await caches.open(cacheName)
  for (const entry of await cache.keys()) {
    if (!files.has(entry.url)) await cache.delete(entry)
  }
}

const assets = new CacheFirst({
  cacheName,
  plugins: [{
    cacheKeyWillBeUsed: async ({request}) => key(new URL(request.url)),
    cacheWillUpdate: async ({response}) =>
      response.status === 200 && !response.redirected &&
      !/text\/html/i.test(response.headers.get('Content-Type') || '') ? response : null,
    // If Cache Storage itself is denied, use the normal network path.
    handlerDidError: async ({request, error}) => {
      if (error.name !== 'no-response') return fetch(request)
    }
  }]
})
registerRoute(({request, url}) =>
  request.mode !== 'navigate' && !request.headers.has('Range') && files.has(key(url)), assets)
