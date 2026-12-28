- [x] 1. Characterize visit choices, timing boundaries and repeated work on current main.
- [x] 2. Simplify the planner while preserving gate, rest and companion behaviour.
- [x] 3. Compare route calls, Release profiles and settlement trace. Run simulation and strict checks.

## Results against b2387959

Decisions 08 and 28. The old queue expanded both rest lengths and could search the same return twice. For a fixed gate a full rest wins whenever it fits. The new planner scores the actual return once, and breaks equal totals in the same order the queue inserted terminal states (pre-return score, outbound score, then site index). The thread-local list holds only numbers and is cleared before each destination search. Changes to occupancy and terrain remain live.

In a temporary partial Town in the Tests assembly, iterate CrowdedValley workers in order, then budgets 59, 60, 78, 100, 120, 139, 140, 160, 180, 200, 220, 260, 300, 400, 600, 1000, 2000 and atGate values -1, 1, 2, 3. Set DayTick to SupperTick minus budget minus one. Compare PlanVisit gate and pause. All 2,244 results matched. Count the outbound Route and ReturnTicks calls separately, excluding the 17 setup queries used to print gate costs.

| Method | Outward | Return |
|---|---:|---:|
| Previous queue | 6,171 | 4,827 |
| Scan in site order | 5,808 | 3,782 |
| Sorted outbound choices | 5,808 | 3,046 |

.NET SDK 8.0.428, Release, DOTNET_TieredCompilation=0, four pairs alternating order. Run the above loop without printing or counters using stack-allocated budgets and summing gate plus pause. Warm once, then measure elapsed time and thread allocation for one pass. Separately run `dotnet run --project Tests -c Release -- --crowd-profile` on each revision. Medians follow.

| Work | Elapsed ms before → after | Managed bytes before → after |
|---|---:|---:|
| Visit loop | 105.94 → 89.42 | 878,648 → 0 |
| Opening day | 25.40 → 25.30 | 152,664 → 150,392 |
| Crowded day | 132.95 → 131.75 | 398,632 → 380,832 |

Both day digests matched in every pair. Crowded p99 was 92.9 → 88.0 µs and the median maximum 4.92 → 4.94 ms. Day timings overlap. No claim of a faster rendered frame. Profile the worst tick separately before changing pathfinding.

- `dotnet run --project Tests -c Release` passed including the new gate checks, existing outing, household and save tests. The baseline and revised `--settlement-trace` matched all 144 records byte for byte.
- `dotnet run --project Tools/SimulationProperties -c Release --no-restore` passed 680 cases.
- Unity 6000.3.31f1 ValleyBuild.ProofMac at 1280×720 passed `-valleyScenario crowd`. No Web or physical phone measurement in this simulation refactor.
