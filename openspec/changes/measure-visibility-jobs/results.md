# Visibility scan and runtime measurements

## Baseline

Pin main 8958351b for both players. Unity 6000.3.31f1, performance profiles, 1280×720 on the same Intel Iris Plus Graphics 640 Mac. Chrome 159.0.8154.108 used ANGLE Metal. The players ran sequentially. Other worktrees ran Unity builds and player proofs during this investigation, including the Mac village and crossing windows. These are exploratory shared-host measurements. Do not rank platforms by the outliers or extrapolate to release, Safari or phones.

Follow the [player procedure](../measure-valley-runtime/baseline.md#reproduce). The [Mac](mac.txt) and [Web](web.txt) logs both start with 32 residents, 30 sites and 12 projects, and end both phases with 32 residents and 33 sites. The stock report expects the older 38-site scenario. Check these logs with its other validations intact:

```sh
d=openspec/changes/measure-visibility-jobs
sed -e 's/"32", "38", "12"/"32", "30", "12"/' -e 's/sites >= 38/sites >= 30/' Tools/profile-report.py > /tmp/visibility-report.py
python3 /tmp/visibility-report.py "$d/mac.txt" "$d/web.txt"
```

Median / p95 / max in ms. Frame intervals include presentation and scheduling. CPU scopes measure elapsed time on the main thread. They overlap and their percentiles do not add. Tick samples exclude frames without simulation work.

| Measurement | Mac | Web |
|---|---:|---:|
| Village frame, 6,609 / 5,226 samples | 35.6 / 85.3 / 1011.5 | 44 / 136 / 650 |
| Active simulation batch | 1.12 / 4.01 / 306.8 | 9 / 51 / 240 |
| World refresh | 3.77 / 23.6 / 328.5 | 5 / 24 / 497 |
| Resident presentation | 2.85 / 16.9 / 328.0 | 1 / 6 / 197 |
| Travel frame, 2,360 / 1,870 samples | 17.7 / 50.7 / 364.0 | 18 / 98 / 646 |
| Crossing frame, 20 each | 76.7 / 218.7 / 364.0 | 227 / 418 / 646 |
| Stream mesh | 12.7 / 36.1 / 96.0 | 6 / 28 / 37 |
| Woodland | 0.76 / 48.4 / 159.0 | 1 / 24 / 31 |
| Fog including visibility | 8.04 / 47.0 / 102.6 | 2 / 5 / 6 |

The clock processed 4,982 / 4,914 steps over five minutes, then 999 / 974 over one minute. Same scenario and camera route, different elapsed-time trajectories. Crossing p95 is only the second slowest observation. The Web frame gap remains unattributed. Measure GPU upload, browser scheduling and main-thread stalls on the same frames before attributing it to a kernel.

Village GC bytes per frame (median / p95) were 2,874 / 3,816 Mac and 1,950 / 2,774 Web. Travel was 1,218 / 3,210 and 710 / 2,122. Unity used memory after collection from restart 0 to 10 was 230.08 → 230.09 MB Mac and 187.55 → 187.44 MB Web. Managed use moved 38.72 → 38.81 and 51.52 → 51.63 MB. These counters exclude parts of process and GPU memory.

## Reproduce the isolated scan

Use a disposable checkout of 8958351b with this PR's Tools/VisibilityTrial folder. After the baseline, run `python3 Tools/VisibilityTrial/stage.py`. This adds Burst 1.8.31 and stages one profile-only source file and call locally. Do not commit generated project changes. Build the performance profiles again. For the incremental Web probe only, change ProfileWeb's CleanBuildCache to None. For browser logs extend the PROFILE line filter in a local copy of Tools/profile-web.cjs to also allow lines starting with TRIAL. Run the same players and require the parity marker. Discard the temporary checkout after collecting logs.

Recreate the scan in Landscape.Discovery's visibility loop at the opening snapshot, camera centres x = 0, −24, −48, −72, −96, −120 and z = 0. Compare 52,441 signed samples and all four bounds after every batch, including warm-up. Measure 60 batches of eight scans per path after six warm-up batches and rotate order. Report per-scan batch averages. The row loop caches radius and uses direct bit reads. Native variants reuse persistent storage but include copying the entire bitset in and the float array and bounds out. Scheduled variants wait immediately for a single job. There is no assumption of parallel speedup. A BurstDiscard sentinel detects actual compiled execution. Nothing writes to the live renderer or simulation.

## Results and limitations

[Probe output](scans.txt). Microseconds per scan, median / p95 of eight-call batches in the first successful launch. Both runs per platform passed parity. Native storage was 283,900 bytes per trial, allocated once. Mac reported zero timed main-thread allocated bytes across the 480 measured calls per variant. Worker allocations were not measured. Web IL2CPP rejected GetAllocatedBytesForCurrentThread in a preliminary run, so −1 indicates unavailable.

| Variant | Mac | Web |
|---|---:|---:|
| Current loop | 5082 / 13170 | 25000 / 35750 |
| Managed rows | 1454 / 5023 | 4000 / 10750 |
| Native buffers, direct | 2969 / 6083 | 250 / 1625 |
| Native buffers, scheduled | 1327 / 4850 | 250 / 2375 |
| Burst requested, Run | 219 / 1866 | 250 / 875 |
| Burst requested, scheduled | 227 / 1973 | 250 / 2375 |

Mac reported three job workers and compiled execution in all 60 measured batches for both Burst variants. Run uses Unity's synchronous job entry point. The scheduled comparison with and without Burst holds dispatch constant. No parallel decomposition was attempted. Web reported zero workers and zero compiled batches. Scheduling gave no median benefit there. Browser timer increments of 1 ms correspond to 125 µs per batched scan. Treat sub-millisecond differences cautiously.

Fresh launches on the busy host reproduced the ordering, with Mac Burst Run at 225 µs and scheduled Burst at 245 µs. Chrome reported 36,750 µs current and 375 µs native or scheduled. A diagnostic Chrome launch requesting `--js-flags=--no-liftoff` gave 40,750 and 375 µs respectively. This does not establish a cause. Compilers from other projects overlapped repeats. **The Web microbenchmark cannot predict frame savings.** Even its original loop measured far longer than the entire 2 ms median baseline fog phase. A standalone call site at startup differs from a warmed renderer. Neither variant changed the actual production redraw. Recheck inside the same crossing after warm-up on an idle target device before acting on ratios.

Sum of regular files excluding symlinks in the Mac app and Web export, in bytes. Mac 568,910,807 → 569,558,936 (+648,129). Web 176,931,571 → 178,425,930 (+1,494,359). Deltas include harness code, packaging and dependency changes, not isolated package or download costs.

Two runs of `DOTNET_TieredCompilation=0 dotnet run --project Tests -c Release -- --crowd-profile` returned identical state after 4,800 ticks per workload. The repeat reused the compiled binary. Eight residents: `A55D57E8F09C0F2B291AF1B3E4AC38568E797ACF82F400EB337F6AA58CD6E70A`. Thirty-two: `B759A322A1CF99F6BEBC12531F19CBEF63A21710BF2F0493AFC0B8D2D483E267`. This checks the unchanged simulation on one runtime. The rendering probe separately verifies cell parity.

## Decision

**Keep the Unity-free simulation. Do not adopt Entities or add a production package on these measurements.** The visibility input is already a packed bitset. ECS cannot remove its scan, the renderer's texture upload or the dependency on same-frame woodland bounds. First test cached row access at the actual call site, then try reusing the 205 overlapping columns on a 24-cell horizontal crossing with explicit invalidation on discovery changes. Check renderer output across bearings, jumps and map edges. Keep this only if repeated paired runs improve crossing p95 beyond run-to-run noise without higher memory or steady-frame regressions.

If that still leaves a material CPU cost, compare direct native storage and synchronous Burst on supported targets. Scheduling becomes attractive only with useful work between submission and consumption. Measure upload and browser stalls separately, plus Web simulation batches. Mac resident presentation deserves separate attention from the animation owner.

A larger alternative would mirror presentation data into persistent component arrays, using stable identities, changed-chunk updates and a renderer bridge. Compare that first with plain arrays using the same snapshot. A full Entities rewrite adds synchronization, structural churn when villagers change jobs, ordering constraints around scarce goods, and a second representation for checkpoints and headless tests. It would need deterministic command ordering and replay across save/load, deaths, staffing and delivery before considering a migration. No Entities build was made and no ECS speedup is claimed. Reopen only if many independent actors dominate measured frames after simpler changes, and the added bridge wins end to end on Mac and Web.
