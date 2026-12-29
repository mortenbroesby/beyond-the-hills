## 1. River Meadow
- [x] 1.1 Test both openings, elevation, supported sites, land changes, recovery, steering and directed movement.
- [x] 1.2 Move highlands into regular play and remove the temporary Hillside entry, preserve existing openings and workers.
- [x] 1.3 Verify the actual player journey, update guidance and review packaged captures.
- [x] 1.4 Remove the three older map definitions and dedicated fixtures, retaining shared regressions on Meadow.
- [x] 1.5 Offer two map choices on Play and check both roles and checkpoint recovery on both landscapes.
- [x] 1.6 Compare tree crowns in matched player views and verify packaged shading.

## Verification
- Full Release simulation suite passed, including both roles on both landscapes, all three retired IDs, rotated founding and recovery, uphill steering and destination travel, worker costs and lantern range. The stick test samples two tiles so that the unlit character stays outside the lantern boundary at the new speed.
- Both highland mayor runs reached 15 residents with 15 fed at one hour. Replayed the crossing and fishing comparisons on Meadow. SimulationProperties passed 680 checks and Village Lab passed six cases.
- ProofMac hillside at 1280×720 and 390×844 exercised both normal starts, recovered a highland edit, selected Meadow in Play and recovered both flat openings. Reviewed the map selector and mayor prompt. Compared the same spring camera before and after softening bright foliage. Verified banks, space, stoneplots and scenarios on the migrated fixtures.
- Ran the valley generator check, strict OpenSpec and coverage. Packaged Web verification is tracked on the PR. Physical phone review remains open.
