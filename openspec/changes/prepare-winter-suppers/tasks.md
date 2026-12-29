## Work and verification

- [x] 1. Reproduce the third-meal gap and cover both seasonal boundaries.
- [x] 2. Share Readiness timing and serving rules with dispatch and preserve heating priority.
- [x] 3. Check planner and role independence, controls, mixed meals and physical delivery after restore.
- [x] 4. Update guidance and verify Release, generated properties, replay and OpenSpec.

## Verification

At 6fb60f64 the late autumn test chose the quarry despite a one-loaf shortfall in Readiness. The new --autonomy tests check 32 combinations across both calendars, roles, planners and the two supper boundaries. Additional cases check packed and mixed meals, quarry priority, actionable and suspended heating work, continued two-meal relief before spring and delivery after restoring a milling trip.

Release Tests passed with --autonomy and the full suite. Tools/SimulationProperties Release passed 680 cases at seed 1739. Two --settlement-trace runs matched byte for byte across 36 snapshots. Simulation only. No Unity or device run.
