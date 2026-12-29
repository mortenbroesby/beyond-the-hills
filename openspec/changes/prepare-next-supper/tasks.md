## Implementation and verification

- [x] 1. Reproduce the missed preparation window and compare two suppers with a later disruption.
- [x] 2. Share the existing reserve forecast and advance one eligible food step before routine extraction.
- [x] 3. Check both roles and planners, packed and mixed meals, orders, stock, transit and restore.
- [x] 4. Run Release, properties, repeatable replay, coverage and strict OpenSpec. Update guidance and evidence.

## Verification

Reproduced on ba9eb545 with two founders, one free worker, one loaf and one grain. Closing the bakery after tonight's supper left 0/2 fed the next evening. Preparing ahead feeds 2/2 even across a mid-trip restore. Explicit quarry priority still wins (0/2). Covered both planners and roles, packed and mixed suppers, named jobs, suspension, stock and deliveries.

On 6a6953ba plus this change, dotnet run --project Tests -c Release passed both --autonomy and the full suite. Two --settlement-trace runs matched byte for byte (36 snapshots). Tools/SimulationProperties Release passed 680 cases at seed 1739. Three alternating --crowd-profile pairs of 4,800 ticks against 6a6953ba had matching state hashes for each scenario. Median total milliseconds before/after were 25.4/25.9 opening, 117.6/117.5 crowded and 362.0/361.9 rush. Timings varied and do not establish a speedup. No Unity or device run for this simulation change.
