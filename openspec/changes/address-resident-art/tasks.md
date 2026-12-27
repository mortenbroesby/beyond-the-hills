## 1. Resident detail
- [x] 1.1 Resolve Unity packages and prove reproducible group export.
- [x] 1.2 Implement world-triggered loading, previews and material updates.
- [x] 1.3 Package the catalog and bundles with caching and failure tests.
- [x] 1.4 Verify player delivery, repeat visits, fallback and startup bytes.

## Verification

- Unity 6000.3.31f1, Addressables 2.10.4. The group build produced the same bundle name on repeated runs. A first combined build invalidated the profile reference. Resolve the profile after packing. Numbered `ValleyBuild.Web` 802 finished in 9m47s at 102695c1, before the #354 merge. Local startup was 48,544,375 bytes including 37,707,741 bytes of gzip data. Keep the 55 MB guard and check the combined export in the trusted main workflow.
- The previous packager accepted a missing catalog. `python3 Tools/test-web-assets.py --browser` now requires the catalog, settings, hash and listed bundles, excludes stale entries and checks Workbox reuse.
- `node Tools/opening-web.cjs` passed initial village, existing save cancellation, restore, confirmation and both textures ready on solo entry. A separate local Chrome check with HTTP caching disabled held setup for 18 seconds without an Addressables request. Entering River Meadow fetched one 3,372,911 byte bundle. The second visit applied detail without any Addressables network requests. A forced 404 logged provider errors, retried once and left the fallback visible at 390×844.
- No native player or physical Safari run. Field retention and device memory remain unmeasured.
