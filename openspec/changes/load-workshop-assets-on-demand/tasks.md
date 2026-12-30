## 1. Defer unused models

- [x] 1.1 Characterize fresh, previewed, developed and restored worlds in packaged proof. Measure unused models, first demand and reuse.
- [x] 1.2 Move verified eager work to first use. Check ownership, tools, mill and bakery, building previews, save and recovery.

## 2. Defer full artwork

- [x] 2.1 Verify the indexed preview list, measure initial data and trace title versus gameplay requests.
- [x] 2.2 Defer unused detail with stable coordinates and fallback. Test slow, missing, restored and reused art on a real Web export.
- [x] 2.3 Record measured savings, first-use cost, remaining risks and developer checks.

### Packaged measurements

The original Mac Proof stopped on 12 unnecessary meshes with 42,636 vertices on a solo start. After deferral, both new and restored solo worlds had zero of those meshes. The hall preview created just one with 38,364 vertices. BuildingRush and its restore already had the hall at the first check. The repeated preview reused the owned mesh and portrait. Before reserving scratch buffers, three cold calls took 24.46, 43.49 and 98.31 ms under varying load. The cached calls rounded to 0.00 ms. Generation remains synchronous.

Two local unnumbered ValleyBuild.Web exports with the same model changes isolated Web loading at bb5ba189 plus the hall buffer reservation and then 7c7f9a3b. Both used the same local build ID for the gzip 6 and shell estimate in Tools/web-assets.py. These measurements predate the integration of later main changes.

| Bytes | Original | Deferred |
| --- | ---: | ---: |
| Web.data raw | 79,141,560 | 59,939,575 |
| Web.data gzip 6 | 68,349,791 | 50,715,578 |
| Startup estimate | 80,437,060 | 62,805,522 |
| Separate artwork, all files | 63,341,678 | 76,147,781 |

The estimate fell by 17,631,538 bytes (21.9%). It includes LanternTitle and the larger opening background. It excludes later title requests such as Morning (842,706 bytes on portrait). Toolbar and FjordActions also left the title request list, another 3,852,861 bytes deferred outside the estimate. Full sheets still cost bandwidth on first use. Neither total installed size nor elapsed load time is implied. Concurrent builds made timing unsuitable for a speed claim. The earlier 80 MB check rejected the baseline. Both results fit the current temporary 200 MB limit.

- Run `python3 Tools/web-inputs.py origin/main`. Removing either FjordStories4 or Yard from the preview list in a disposable copy failed as expected.
- Serve the Web export on loopback port 8819. Run `node Tools/opening-web.cjs` and `node Tools/settings-web.cjs` with playwright-core and Chrome. The first check caught Toolbar on the original title. The new title fetched Morning and LanternTitle. FjordActions followed setup. Harvest, Nordic, Riverside, Yard, Grass and Clover followed entry. The resident bundle loaded once and WorkplaceArt stayed absent. Save replacement, cancellation, restore and desktop and phone settings passed.
- In an additional Chrome run intercept Nordic before entry. Hold its first request until the village and its choices appear, then release it. One request served the whole visit. On reload return 404 on both attempts during restore. The same village rendered with the preview, logged one fallback warning and accepted replacement. A subsequent fresh load fetched the full sheet successfully.

### Integrated Mac check

After integrating through 487f6a1f, build ValleyBuild.ProofMac with the Mac Proof profile. Run `-valleyScenario` for asset-demand, food-cart, forge, bread-work, scenarios, joinery, timber and worker-motion. All eight passed at 1280 × 720. Three further asset-demand launches repeated the same model counts and cached reuse. The initial cold hall took 345.92 ms and repeats took 411.90, 76.26 and 51.56 ms during overlapping builds. Reserve space to avoid intermediate list growth, but do not infer a timing gain from these samples. First preview can still hitch. The verified saving is eliminating all 42,636 unused vertices for solo players who never request those models. Subsequent upstream solo landing and log rack changes were integrated after the capture.
