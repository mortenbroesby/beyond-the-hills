## Why

Move a coherent group out of the web player and use Unity Addressables for dependency and bundle delivery. Runa's colour and relief maps are first needed in a world.

## What Changes

- Build the two full-resolution resident maps as a group. Keep Web previews and native originals.
- Request full detail at world entry. Preserve the same materials, UVs and lighting across exterior, cottage and cave views.
- Deliver valid catalog and bundle files through current packaging and Workbox.

## Capabilities

### New Capabilities
- `web-opening`: demand-loaded Unity groups complement streamed illustrations.

## Impact

Unity dependencies, editor build, player, web packaging and proof. Decisions 26 and 27 remain unchanged.
