## Verification

- [x] 1. Reproduce the idle carrier and waiting batch in a larger village.
- [x] 2. Limit help to idle automatic crew, actual shortages and staged inputs after dispatch.
- [x] 3. Check role and planner independence, priority, appointments, restore and return to hauling.
- [x] 4. Update guidance and run Release, properties, replay, coverage and strict OpenSpec.

## Verification

On cf40fbab the only spare automatic carrier stayed Idle at site -1 despite a staged saw log and an unfunded cottage bill. Release Tests --autonomy now covers the three workshop kinds under both planners and roles, plus ten controls including appointments, stock, trips and ordinary labour. A synthetic busy crew uses Standby to isolate the carrier. After a JSON round trip during the job, one board reaches the hall, one waits at the mill and the same worker takes the next eligible log trip. This is a simulation round trip, not a Unity checkpoint test.

Full Release Tests passed. Tools/SimulationProperties passed 680 generated cases (1739). Two --settlement-trace runs matched byte for byte across 36 snapshots. No Unity or device test. A pickup appearing during a batch can wait for the worker to return.

Review follow-up on 5c7b2e3b. Reproduced an unnecessary second bakery batch on the initial PR. Added six active-batch and waiting-output controls for bread, flour and boards. All passed after checking existing claims and staged output before lending a hand. Repeated the full Release, property and replay checks on the combined code.
