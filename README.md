# Beyond the Hills

[Watch one delivery](evidence/delivery.webm) · [Far](evidence/far.png) · [Middle](evidence/middle.png) · [Near](evidence/near.png)

![A porter on the bend between the woodcutter and river mill](evidence/far.png)

## Run the scene

From the repository root, run `python3 -m http.server 8731 --bind 0.0.0.0 --directory scene` and open http://localhost:8731 in desktop Chrome. On Windows with Python installed, use `py -3` in place of `python3`. Binding to all interfaces also serves the scene to your LAN. No build or package install is needed to play.

Drag to pan. Scroll or use − and + to zoom. Click the worker or press ◎ to follow. Dragging or clicking elsewhere releases the camera. Press R or ↺ to replay from the beginning.

## What this tests

[Session 01](prototype.md) asks whether one delivery reads across scales. The scene uses a fixed parallel view, layered Canvas 2D and a 13-second scripted trip. The curve and painted ground suggest a slope. There is no height simulation. The mill displays the five most recent logs. Each new arrival moves older timber up the ramp. No production or pathfinding runs.

All runtime artwork is original procedural placeholder art. The [settlement](art/references/settlement.png) and [bakery](art/references/bakery.png) informed the tiled roofs, timber frames, wheel, grass and river. The [close-up](art/references/close-up.png) informed the warm palette. The app loads none of the reference pixels.

[art.mjs](scene/art.mjs) draws the landscape once at double resolution and redraws moving layers each frame. Reload to regenerate every tree. For example, the bend placement [550, 377, 1.08] uses seed 550 and anchors the trunk at the supplied coordinates. Changing the first coordinate also changes the seed. The same constructor placed the tree beside the pickup at [385, 277, 0.92] without masks or frame edits.

## Reproduce the checks

With the server running, Chrome installed and Node 24 available, run these from the root.

```sh
npm ci
node --test
node verify.mjs
```

The first test samples three trips at 60 Hz without a window. The browser check uses Playwright Core with installed Chrome. It overwrites the three PNGs and WebM, clicks the moving worker at each zoom, drags away, and reports requestAnimationFrame intervals through a zoom sweep. Captures use elapsed wall time, so poses may vary slightly.

## Review

Tested on macOS 13.7.8, Intel Core i5-7360U at 2.30 GHz, 8 GiB RAM, Chrome 159.0.8154.108 headless, 1280 × 720, Node 24.13.0. Godot and dotnet were unavailable. The final zoom sweep yielded 179 frame intervals with 16.7 ms median, 16.7 ms p95 and 16.8 ms maximum. These measure browser scheduling on this machine, not GPU cost or a native engine benchmark.

The simulation passed 2,340 samples across three complete cycles. Worker selection and drag release passed at 1×, 1.65× and 3.3×. Separate visual checks sampled pickup, carrying, the bend, unloading and empty return across all three cycles. A blind AI viewer recognized a single log headed to the water-powered sawmill from the far view. Human recognition, Windows, physical display smoothness and other devices remain untested.

Keep the fixed camera and shared artwork for this route. The load stays attached and the worker passes in front of the bend tree. The reference paintings have richer detail, particularly at close range. The biggest open risk is depth on real slopes. The route stays in front of the scenery, so these checks cannot establish whether a worker walking behind a tree or a roof on changing elevations would sort correctly. Test that crossing before committing to an engine or expanding the asset set.
