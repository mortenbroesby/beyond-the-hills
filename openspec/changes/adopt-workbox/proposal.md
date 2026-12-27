## Why

Delegate the web cache lifecycle and request handling to maintained Workbox modules while keeping the tested repeat-visit behavior.

## What Changes

Replace the custom fetch handler. Bundle pinned modules locally during builds and exercise upgrades from a populated cache.

## Capabilities

### New Capabilities
- `web-opening`: Workbox delivery extends cache-web-assets.

## Impact

Web packaging, replay and fallback installer. No gameplay or checkpoint changes under decisions 26 and 27.
