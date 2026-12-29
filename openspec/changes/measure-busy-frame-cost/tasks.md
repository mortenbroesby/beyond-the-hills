- [x] 1. Characterize existing timing and reject incomplete or mismatched profiles.
- [x] 2. Add opt-in paired timing and camera controls to the performance player and Web runner.
- [x] 3. Verify both packaged players, compare limits and recommend the next change.

## Reproduce

Scope 4b1512e5 preceded instrumentation 9ae15b2a on b0e9ea10. Use [the existing performance builds](../streamline-village-simulation/pickups.md#reproduce) with `-frameProfile` instead of `-decisionProfile` on Mac and `node Tools/profile-web.cjs --frames` on Web. Run sequentially. Filter on lines starting with `PROFILE `. These logs contain only measurements.

```sh
d=openspec/changes/measure-busy-frame-cost
for run in first second
do
  python3 Tools/profile-report.py --frames "$d/mac-$run.txt" "$d/web-$run.txt"
done
```

All 16 windows passed. A temporary valid fixture and six corruptions checked missing completion, wrong mask, different claims, short GC series, duplicate attribution and changed step count. The old report lacked a fixed-window validator. Existing report and decision switches remain separate.

Every window starts Building Rush at (-4,-5), size 12, 32 residents, 30 sites and 12 projects. Measure 300 frames at 0.06 seconds each after warmup. Expect 299 steps and passes, two pickups and two claims. Keep the HUD and simulation active. Each paired row partitions frames over 1/30 second into tick alone over budget, tick plus refresh over budget when tick alone fits, and both together within budget. These are elapsed main-thread scopes. The last group includes other game work, engine, rendering, browser and scheduling delays. None measures GPU time directly.

## Observations

Unity 6000.3.31f1, Intel Iris Plus Graphics 640, 1280 × 720, Chrome 159 ANGLE Metal. Shared Mac with competing tests and system services. The first Mac normal window drifted from 94 to 50 ms median on return. Both Web launches showed heavy stalls. Compare within each launch. Do not rank platforms or project these timings onto release builds or phones.

Second launch, milliseconds except counts and GC bytes. Each triple is the paired partition above. See [Mac first](mac-first.txt), [Mac second](mac-second.txt), [Web first](web-first.txt), [Web second](web-second.txt) for all metrics and maxima.

| Player and camera | Frame median / p95 | Slow / 300 | Paired counts | Building p95 | GC median |
|---|---:|---:|---:|---:|---:|
| Mac normal | 44 / 62 | 253 | 0 / 17 / 236 | 17 | 2954 |
| Mac MSAA disallowed | 34 / 59 | 218 | 0 / 16 / 202 | 22 | 2954 |
| Mac empty mask | 18 / 34 | 36 | 0 / 2 / 34 | 12 | 2954 |
| Mac restored | 46 / 90 | 254 | 0 / 21 / 233 | 17 | 2954 |
| Web normal | 81 / 320 | 263 | 37 / 59 / 167 | 225 | 2066 |
| Web MSAA disallowed | 82 / 293 | 266 | 33 / 58 / 175 | 180 | 2066 |
| Web empty mask | 27 / 170 | 120 | 30 / 37 / 53 | 128 | 2066 |
| Web restored | 72 / 226 | 266 | 20 / 53 / 193 | 148 | 2066 |

Keep existing graphics defaults. Mac requested two samples and the MSAA result varied between runs. Web requested zero throughout, so the switch is a negative control there. The empty mask consistently lowers median time but can also affect visibility-dependent work. It does not isolate a particular draw call.

Next measure [Buildings](../../../Assets/World/Landscape.cs) separately for unchanged sites, assembly and replacing a house when a load changes its appearance key. Web building p95 reached 141–225 ms across all four normal windows despite a median below the clock resolution. Test whether rebuilds coincide with those spikes before changing meshes or presentation. No player-facing settings, art, simulation or phone layout changed.

Packaged runs preceded #496 and #497. A headless Release probe on cf40fbab with VALLEY_PROFILE replayed 300 fixed advances and confirmed 299 passes, two pickups, two claims, 32 residents and 30 sites.
