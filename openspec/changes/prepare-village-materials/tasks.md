## Delivery

- [x] 1. Reproduce competing work for heating and project materials.
- [x] 2. Advance eligible work using existing targets, bills and worker rules.
- [x] 3. Verify planner independence, delivery, orders, coverage and blocked work.
- [x] 4. Update guidance and check Release, replay, dispatch profiles and OpenSpec.

## Verification

Against b0e9ea10 the first autumn trial sent the worker to quarry 1 instead of empty woodcutter 2. With the change, --autonomy covers cutting for heat or construction, sawing, and stone under both planners in both roles. A separate trial restores mid-cut and requires delivery to the hall. Controls include inbound and staged loads, crew off, heating off, higher project priority, disabled sites, a mixed feeder/manual mill and explicit quarry priority.

Release Tests passed including --autonomy. Tools/SimulationProperties passed 680 generated cases (1739). Two --settlement-trace runs matched byte for byte across 36 snapshots. Three alternating --crowd-profile pairs of 4,800 ticks with tiering off matched final state hashes per scenario. Median milliseconds before/after were 38.2/45.9 opening, 198.7/178.3 crowded and 901.2/557.3 rush. Concurrent Mac load varied substantially, so performance impact is inconclusive. No Unity or device test for this simulation-only change.
