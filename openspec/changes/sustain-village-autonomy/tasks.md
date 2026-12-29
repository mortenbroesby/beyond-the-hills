## Implementation and verification

- [x] 1. Reproduce authority-dependent work and a missed milling opportunity in focused tests.
- [x] 2. Separate routine relief, grove renewal and admission reserves from planning authority.
- [x] 3. Prioritize a missing milling step using current demand and normal worker eligibility.
- [x] 4. Check manual and delegated play, occupied Runa, explicit choices, recovery, release tests, properties, replay, strict validation and coverage.

## Verification

At 32592c42 before implementation, a two-founder manual village left the automatic hauler idle beside the loaded saw, and a quarry claimed the last worker while the oven needed flour in all four planner and role combinations. The first trial overtook an earlier farm target check. Restricting the change to competition with routine extraction restored that test. A second test caught a blocked mill with local grain taking precedence over a reachable alternative.

Ran dotnet run --project Tests -c Release -- --autonomy and the full Release suite. The matched 55-second shortage trial with Runa occupied and one free worker fed both founders by milling and baking. Explicit quarry priority produced stone and fed zero. Checked both roles and planners, a named hauler, pauses on sites, an incoming load, protected schedules, grove renewal, admission reserves, mill access and recovery during the grain trip. Two --settlement-trace runs matched byte for byte across 36 snapshots. Tools/SimulationProperties passed 680 checks with seed 1739. Strict validation and cumulative coverage ran against origin/main.

These are headless tests of specific situations. No general guarantee of supper, new UI, Unity build, device run or manual deployment.

Review of 562d7682 found a paused quarry could advance milling past a farm. The new --autonomy case reproduced the failure. Paused extractors, a quarry at its target and a woodcutter without trees now leave harvest first. Full Release, the focused cases, 680 properties and two byte-identical 36-record replays passed on the fix.
