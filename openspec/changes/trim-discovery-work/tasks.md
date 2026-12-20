- [x] 1. Add isolated crossing counters and capture the current packaged workload.
- [x] 2. Compare fog and planted tiles with independent full scans, including jumps, new exploration and restore.
- [x] 3. Reduce discovery and woodland work without changing visible output or simulation.
- [x] 4. Repeat profiling, verify ordinary players and document results and limitations. Validate cumulative scope.

## Packaged comparison

Use the [profile commands](../measure-valley-runtime/baseline.md) with Unity 6000.3.31f1 on the same Iris Plus 640 Mac at 1280×720. Compare `1742f1b` (counters only) with `e910486` (bounded fog and shared mask), both based on `0a113e5`. Each run completed five minutes idle, 60 seconds of travel with 20 crossings, 20 saves and ten restarts. `python3 Tools/profile-report.py mac.log web.log` validated each pair. The Web column uses the same candidate capture with Chrome 159 and ANGLE Metal.

Times in ms are median / p95 / maximum. Fog includes the shared exploration scan and texture upload. Subtract woodland from each discovery sample before sorting. The component percentiles therefore need not add up.

| Work | Mac before | Mac after | Mac repeat | Web after |
| --- | ---: | ---: | ---: | ---: |
| Fog | 16.670 / 19.766 / 19.831 | 2.081 / 6.288 / 6.601 | 4.248 / 43.054 / 47.210 | 1.000 / 52.000 / 138.000 |
| Woodland | 0.864 / 13.141 / 14.765 | 0.111 / 12.914 / 19.730 | 0.114 / 64.128 / 339.820 | 0.000 / 24.000 / 39.000 |
| Total discovery | 17.770 / 30.005 / 33.224 | 2.629 / 14.925 / 22.439 | 8.453 / 111.339 / 342.627 | 2.000 / 52.000 / 138.000 |
| Terrain mesh | 8.052 / 9.224 / 10.736 | 8.208 / 14.949 / 16.074 | 17.247 / 66.046 / 99.575 | 8.000 / 50.000 / 132.000 |
| Crossing frame | 40.423 / 50.279 / 57.203 | 33.284 / 50.702 / 50.810 | 78.368 / 275.717 / 449.793 | 54.000 / 151.000 / 177.000 |
| All travel frames | 16.806 / 32.692 / 57.203 | 16.943 / 32.849 / 71.483 | 22.417 / 92.717 / 449.793 | 17.000 / 60.000 / 284.000 |

The Mac baseline had no observed competing Unity build during travel. A build overlapped the first candidate travel. The repeat overlapped other Unity work and delivered only 1,187 travel steps versus 1,200 on each earlier Mac run. Even unchanged mesh work more than doubled at the median. Other players and builds overlapped Web, which processed 5,993 idle and 1,198 travel steps. The browser reports whole milliseconds, so zero does not establish free work. No paired Web baseline or hardware-independent frame budget is implied.

Typical discovery work fell on both Mac runs. The first candidate crossing p95 stayed near 50 ms and the loaded repeat was much worse. There is no reliable improvement in slow frames yet. The fog bound shrinks least when explored cells span the window. Repeat on an idle machine with a widely explored save and time woodland eviction separately from seeded object creation before considering pooling.

## Player checks

Run `ValleyBuild.Mac` and launch with `-valleyProof` at 1280×720 and 390×844. Both passed on the candidate and again with main at `5152e71`. For decisions 09, 11 and 27 the proof compares all 52,441 fog pixels against the original full pass and checks planted cells and grove ownership during shifts, padded edges, jumps, new exploration and distant restore. Returning reproduced the seeded grove positions. Camera travel left discovery unchanged. Same-build recovery and foreign build rejection passed.

Inspected the mill, portrait arrival and distant ridge in local captures under `Builds/Sightproof1280` and `Builds/Sightproof390`. Fog softened the frontier and trees remained visible along explored ground. Portrait ran on desktop. No physical phone test. Local logs and reports are under `Builds/SightEvidence-e910486`.

Scope checks used `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main`.
