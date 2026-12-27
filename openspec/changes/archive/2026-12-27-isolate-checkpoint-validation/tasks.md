## Settlement validation

- [x] 1. Capture the original decision on valid and corrupt examples before moving any rules.
- [x] 2. Separate settlement checks from Unity serialization and exercise the shared decision in headless tests.
- [x] 3. Compare acceptance, settlement replay and packaged same-build recovery and rejection. Record limitations.
- [x] 4. Verify strict OpenSpec, coverage, regression checks and review against the integrated base.

## Headless comparison

Baseline at a0509966, rebased onto f8afe843 (dialog changes only). A temporary .NET harness passed already decoded ValleySave instances to the original and new Parse through an in-memory JsonUtility stand-in. This compares acceptance without exercising Unity serialization. All 362 results matched byte for byte.

Use seed 7 with each of four valleys and three difficulties at start and after 30 seconds. Add the solo and founded Normal starts at seed 9. For each of these 26 states, test personal and overview, then independently break control index, day tick, discovery array, first worker reference, work enum and worker path. Where a site exists, remove the first reference and try facing 9 separately. Try sequence zero, foreign build and incorrect stress slot, then repeat the original. Each of the 25 states with sites accepted both views and the original. Solo rejected overview. Every damaged example failed.

The focused test first failed to compile because the simulation entry point was absent. After extraction, `dotnet run --project Tests -c Release -- --checkpoint-rules` passed, including a restored public chest delivery, missing cargo rejection and single plank charge. The durable tests use the shared simulation entry point directly.
- [x] 5. Verify the recovery site choices against the old and new simulation, correct any stale proof plots and repeat packaged checks.

## Recovery probe

The scripted sequence stopped at Pick Sawmill before any save at 390×844, 844×390 and 1440×900. Replayed all six placements in order with Town.NewSettlement(0, Valley.Meadow, Difficulty.Easy), TakeCharge(false) and ReleaseControl against the original f8afe843 and combined simulation. Both rejected the sawmill at (4,7), (3,7), (2,7) and (1,7). Both accepted every building at (0,7) for the mill, keeping the other five anchors unchanged. Only the proof coordinate changed.

See [combined verification](../2026-12-27-isolate-construction-work/tasks.md#integrated-verification-for-294298) for replay, recovery, player and performance evidence.
