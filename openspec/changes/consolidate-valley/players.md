# Building rush in packaged players

Measured on 27 December 2026 using Unity 6000.3.31f1 development players from bdef65c0 (the profiling change on f8afe843), 1280×720, Intel Iris Plus Graphics 640. Mac and Chrome 159.0.8154.108 ran separately on the same laptop. These measurements cover this revision only. Release builds, Safari and physical phones remain untested.

## Reproduce

Use the [baseline build and run commands](../measure-valley-runtime/baseline.md#reproduce) with this revision. Profiling builds start the same scenario offered under Settings → Scenarios → Building rush. The camera starts at (−4, −5), size 12. The mayor, work, deliveries and animation continue at normal speed. The opening has 32 residents plus Runa, 38 sites and 12 projects. Test storage uses a separate prefix. The profiler measures persistent checkpoint writes even though ordinary menu scenarios use temporary saves.

The first sample measures scenario construction through synchronous world refresh. It excludes application launch, page download and presentation. Each player then runs for five minutes over the village and one minute panning out and back twice, writes 20 checkpoints and recreates the scenario 11 times. The restart series starts after the saves, so compare restart 0 with 10. The initial reading before gameplay is separate. Mac also takes two native snapshots and runs allocation controls.

The [Mac](mac.txt) and [Web](web.txt) records contain the PROFILE lines with snapshot paths removed. To verify both from the repository root run

```sh
p=openspec/changes/consolidate-valley
python3 Tools/profile-report.py "$p/mac.txt" "$p/web.txt"
```

## Interpretation

Frame intervals include presentation and scheduling. Tick samples cover only frames with simulation work. Refresh times cover [ValleyWorld.Refresh](../../../Assets/World/ValleyWorld.cs) on the CPU, including buildings, crops, landscape and residents. The timing windows overlap with the whole frame. Percentiles do not add. Travel leaves the dense settlement in view for only part of its route. Frame comparisons across camera positions include visibility changes. The timings are single runs with different runtimes and timer precision. The simulation caps time advanced on a slow frame.

## Results

Both players finished each phase with 32 residents and 39 sites. The fixed camera recorded 6,183 Mac frames and 7,167 Web frames. The camera route recorded 2,817 and 3,083 frames respectively. The simulation advanced 6,000 steps on Mac and 5,999 on Web. These are elapsed-time trials, separate from deterministic replay.

| Duration in milliseconds | Mac median | Mac p95 | Mac worst | Web median | Web p95 | Web worst |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Village frame | 50.0 | 65.7 | 200.6 | 40 | 54 | 335 |
| Active simulation batch | 1.0 | 2.1 | 51.0 | 7 | 17 | 74 |
| Village world refresh | 24.9 | 38.2 | 182.4 | 23 | 31 | 282 |
| Travel frame | 16.8 | 41.8 | 82.8 | 17 | 35 | 162 |
| Terrain crossing frame, 20 samples | 44.4 | 66.8 | 82.8 | 84 | 156 | 157 |
| Checkpoint write, 20 samples | 58.7 | 64.6 | 237.2 | 47 | 63 | 269 |

One initial scene setup took 828 ms on Mac and 2,606 ms on Web. The checkpoint sample measures the synchronous call. It cannot establish when the browser finishes persisting data to disk.

| MiB after collection, restart 0 → 10 | Mac | Web |
| --- | ---: | ---: |
| Managed | 54.26 → 54.44 | 53.91 → 54.00 |
| Unity used | 194.28 → 194.30 | 145.05 → 145.05 |
| Unity reserved | 354.33 → 355.33 | 157.48 → 157.48 |

Unity used memory changed little over this short series. Managed and Unity counters can overlap. They exclude parts of the browser and process. Both Mac snapshots succeeded. A longer run would be needed to rule out slow growth. Median village allocation was 1,490 bytes per frame on Mac and 1,070 on Web. The Mac save control recorded about 3.46 MiB per frame. Its frozen allocation counter was unavailable. The Web run did not include Mac-only controls or native snapshots.

## Next experiment

1. Measure the parts of world refresh over the same busy village, starting with resident poses, building visuals and gardens. The median refresh alone exceeds the 16.7 ms frame budget for 60 fps on both players. Compare unchanged and moving views before choosing which work to skip. Check visible animation and input as well as timings.
2. Investigate Web crossing stalls separately. The median crossing frame was 84 ms, while the timed streaming call took 5 ms. Capture a browser trace before assigning the remainder to any one system.
3. Repeat checkpoint timing after the validation refactor. Preserve recovery tests while separating serialization, validation and storage costs. Recheck the Web simulation tail before considering a new scheduler.
