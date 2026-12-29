## Implementation and verification

- [x] 1. Characterize seeded orders, resource limits and builder ranking before editing the simulation.
- [x] 2. Separate the bounded search and capture resource availability once per search.
- [x] 3. Clarify directed crew filling and avoid duplicate crew counts.
- [x] 4. Compare choices, allocations and settlement traces, run Release, properties, strict validation and coverage.

## Verification

On 54415065, dotnet run --project Tests -c Release -- --site-work passed the seeded choices and priority cases before and after the extraction. Added all 128 project combinations to the focused rerun. Cottage travel, delivery and work took 565, 367 and 338 ticks for one, two and three builders. All 36 --settlement-trace snapshots were byte-identical. Full Release tests and the 680 Tools/SimulationProperties checks passed.

A temporary .NET 8 Release harness compared the complete Choose tuple for 64 workshop sets × 12 seeded layouts (alternating an extra school) × 9 delay masks × 6 stock, housing and pending-site cases. All 41,472 matched. Five alternating runs after 1,000 warmups with tiered compilation disabled measured 50,000 Choose calls on a completed hall with six planks, three stone, zero beds and six residents, seed 7, round 0, day 2. Median elapsed time went from 123.41 to 48.09 ms. GC.GetAllocatedBytesForCurrentThread measured 44,800,000 bytes before and zero after per run. These figures apply only to this decision loop.

Strict OpenSpec and cumulative coverage checked against origin/main. No Unity player, browser or device performance claims. Revisit the single-discovery rule if costs ever depend on the predecessor.
