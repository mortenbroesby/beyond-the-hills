## Profile and improve the village
- [x] 1. Measure the live refresh groups on a repeatable packaged workload and identify the largest cost.
- [x] 2. Optimize that cost and verify matching visuals, camera and state changes against the baseline.
- [x] 3. Compare packaged Mac and Web results, memory and saves. Record limits and next action.

## Measurement checks

The old report accepted a single partial idle.residents record. The updated reader rejects partial measurements across both players and phases. Replaying the original consolidate-valley records still produces identical output. Use the same profile builds and command lines as [Building rush](../consolidate-valley/players.md). Append `-refreshSample "$D/sample"` to the Mac player command for 300 fixed frames plus separate Village, Close and Return captures. Use a fresh folder and log per run. Field rows count under buildings. The remainder is computed per frame before percentile sorting.

## Resident mesh comparison

With [the same Building rush protocol](../consolidate-valley/players.md), the first 300-frame Mac baseline measured 26.35 ms of the 26.91 ms median refresh in resident animation. Gardens took 0.29 ms, buildings 0.04 ms and the remainder 0.07 ms. These are independent medians. Buildings occasionally took much longer (13.44 ms at p95).

The player now keeps exactly sized rest points and packs the primary bone into the existing blend record. Colours and triangle indices can be collected once Unity has copied them. Animation still uses Unity transforms, normals and bounds for every changed pose. Removing the bounds pass left Marta's carried-load pose outside her old bounds. The population proof now compares the posed mesh against an independent vertex scan.

Three alternating pairs on 879c2651 with identical instrumentation, 1280×720, Intel Iris Plus Graphics 640, Unity 6000.3.31f1. For the baseline, revert only the ResidentRig.cs and ResidentSkin.cs changes. Each launch measured 300 frames with 0.06 seconds of game time per frame (299 steps). Entries are before → after, milliseconds except the last row.

| Measure | Pair 1 | Pair 2 | Pair 3 |
| --- | ---: | ---: | ---: |
| Residents median | 26.35 → 23.38 | 33.10 → 28.07 | 28.13 → 26.04 |
| Residents p95 | 30.12 → 28.00 | 58.83 → 41.74 | 37.11 → 37.83 |
| Refresh median | 26.91 → 24.27 | 34.44 → 29.40 | 29.39 → 26.87 |
| Frame median | 50.47 → 44.74 | 50.16 → 51.18 | 51.10 → 50.52 |
| Managed MiB after initial collection | 54.79 → 33.68 | 54.79 → 33.68 | 54.79 → 33.68 |

All three runs reduced median resident time, with considerable noise including a 535 ms baseline frame in pair 2. Frame intervals and tail latency did not consistently improve. The memory difference is in live managed objects. Unity's total reserved memory did not show an equivalent fall.

Reviewed the overview, close view and turned return. Workers, worksites and goods remained visible at matching locations. All nine before/after PNG pairs matched byte for byte with `cmp`. This checks those instants only.

## Full packaged runs

On 27 December 2026 the same laptop ran the Mac and Web development builds separately, with the player source in 6dcbeb22 and Chrome 159.0.8154.108. Both reached 6,000 steps, 32 residents and 39 sites. Both completed 20 saves and 11 restarts. The Mac snapshots succeeded. Reproduce the report from the sanitized [Mac](mac.txt) and [Web](web.txt) records with

```sh
p=openspec/changes/trim-village-refresh
python3 Tools/profile-report.py "$p/mac.txt" "$p/web.txt"
```

| Milliseconds, median / p95 | Mac | Web |
| --- | ---: | ---: |
| Village frame | 49.83 / 52.26 | 38 / 50 |
| Refresh | 22.98 / 31.73 | 22 / 27 |
| Residents | 22.45 / 30.14 | 19 / 25 |
| Buildings | 0.04 / 0.19 | 0 / 1 |
| Gardens | 0.31 / 0.49 | 2 / 3 |
| Remainder | 0.09 / 0.17 | 0 / 1 |
| Travel frame | 16.91 / 41.91 | 17 / 35 |
| Boundary frame | 49.29 / 67.42 | 86 / 153 |
| Save | 63.27 / 76.59 | 46 / 59 |

Web rounds to milliseconds. A zero can hide work. Buildings peaked at 126 ms on Web. Saves peaked at 329 ms on Mac and 255 ms on Web. Managed MiB after collection at restarts 0 and 10 went from 35.93 to 36.10 Mac and 35.37 to 35.45 Web. Eleven readings cannot rule out a leak.

The [previous full runs](../consolidate-valley/players.md) recorded 24.88 / 23 ms median refresh, 50 / 40 ms frames, 58.69 / 47 ms saves and 54.44 / 54.00 MiB at restart 10 (Mac / Web). The simulation changed between runs and four profiling buffers now add about 2.75 MiB to each development profile. Use the fixed Mac pairs above for attribution. No controlled Web speedup claim. Release builds, physical phones and Safari remain unmeasured.

Packaged ProofMac passed `-valleyScenario` with `population`, `resident-cost`, `scenarios` and `crowd` at 1280×720, covering grip, bounds, visibility, camera return, scenario switching and damaged checkpoint recovery. Replayed the historical report unchanged and rejected 11 malformed or mismatched attribution fixtures.

**Next** measure vertex deformation, normal generation, mesh upload and bounds separately on both players. Compare Unity skinning on one resident against the current pose, lighting and grip before considering a wider change. Keep boundary and save spikes as separate investigations.
