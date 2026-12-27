## 1. Adopt Workbox
- [x] 1.1 Cover cache upgrade, lazy requests and storage failure.
- [x] 1.2 Replace custom fetch handling and bundle Workbox in replay, cloud and Mac packaging.
- [x] 1.3 Compare the numbered player and startup budget, then retain or remove the change.

## Verification

- Retain Workbox. Replaced the manual fetch listener and response cloning with the Workbox router, CacheFirst and plugins. The pinned bundle ships locally with the MIT notice. Installation requests no optional files.
- `npm ci --ignore-scripts` and `npm run build` in Tools/WebCache, then `python3 Tools/test-web-assets.py --browser`. A 550 ms registration delay reproduced a first-load miss before the timeout adjustment. Chrome now passes the controlled first download, previous key reuse, obsolete entry cleanup, unselected art, changed art, eviction, disabled worker and denied cache cases.
- Repackaged the same valley-369-e1c41b0c Unity files with each worker. Startup increased from 52,223,610 to 52,227,270 estimated bytes. With HTTP caching disabled and the worker delayed by 550 ms, Chrome entered solo play twice at 390×844. Server logs showed no repeat requests for the four engine files or Toolbar, FjordActions, Grass and Clover. The opening Dusk image preceded worker control and was cached on visit two. A worker taking longer than the 1.2 second limit can miss initial requests. Real Safari storage and field timing remain untested.
