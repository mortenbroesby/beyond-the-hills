- [x] 1. Measure the baseline and isolate costs.
- [x] 2. Reduce measured waste and check replay parity.
- [x] 3. Report before and after costs, scope and remaining questions.

## Reproduce

Run `DOTNET_TieredCompilation=0 dotnet run --project Tests -c Release -- --crowd-profile`. For the baseline use the same test harness with the simulation from `94c567b`. Run each build six times, alternating which goes first. On this Intel Mac the .NET 8.0.428 Release runs gave the following medians.

| Residents | Total tick time before → after | 99th percentile tick | Slowest tick per run | Managed bytes allocated |
| --- | --- | --- | --- | --- |
| 8 | 45.4 → 28.5 ms | 66.7 → 59.7 µs | 0.19 → 0.17 ms | 620,888 → 93,328 |
| 32 | 545.8 → 201.6 ms | 295.3 → 178.6 µs | 2.85 → 2.62 ms | 3,001,176 → 120,280 |

Both use seed 32 on Easy, with Liv planning from 09:00. The stress save has more buildings and supplies as well as residents. Compare each row with itself. Each fixture warms up for one day, then starts over and measures 4,800 calls to `Town.Tick(.05f)`. The timer and thread allocation counter exclude setup and the 24 state snapshots taken ten village seconds apart. The snapshots feed one digest per run. These figures measure elapsed simulation time, excluding graphics, input and save compression. The maximum is sensitive to background load.

## Findings

Temporary inclusive timers in a separate copy put spacing at roughly 57–59% of crowded tick time, with scheduling around 30%. Most scheduling allocations came from a captured variable inside the site loop. Rebuilding wall footprints once per spacing pass and skipping inapplicable standing-neighbour wall scans kept pair and correction order intact. Checking just enough public storage to admit a load avoids counting every chest when there is room. Reservations still use exact counts.

The remaining spikes merit a separate route study. In one instrumented run, 12 of 13 crowded ticks over 0.85 ms spent most of their time finding paths. Two visit decisions each made 21 searches and another tick made 30 searches. Compare repeated destinations and map revisions before considering reuse. Retain the distinct cost of a return route and the deterministic tie order. Profile rendering on the target phone before inferring a frame-rate improvement.

## Verification

- All six before/after pairs matched for both fixtures. The crowded state digest started with `043FE435FAB42697` and the opening digest with `65406DC2F1589FCF`.
- `--settlement-trace` matched all 144 records byte for byte. All 79 Release test groups passed including full, partial and private storage cases.
- Unity 6000.3.31f1 Mac player at 1280×720 passed `-valleyScenario crowd` including autosave, checkpoint recovery and return to the ordinary settlement.
