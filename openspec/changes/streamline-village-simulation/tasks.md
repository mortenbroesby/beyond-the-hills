## Worker lifecycle
- [x] 1. Capture the base replay and characterize pickup, handoff, rejection, interruption and recovery.
- [x] 2. Compare Stateless and direct C# transitions and record a dependency decision.
- [x] 3. Isolate the chosen food delivery lifecycle, preserving the existing worker state and game rules.

## Generated tests
- [x] 4. Add locked FsCheck properties for generated operations, custody, recovery and inventory. Demonstrate failure reduction and replay.
- [x] 5. Add and run the generated check commands used in CI, compare the complete settlement replay and run the existing suite.

## Future work outside this implementation
- [ ] 6. Deferred by owner. Reconsider visual catalog editing only if headless balancing cannot answer an authoring need.
- [ ] 7. Separate decisions from task execution and compare Unity Behavior.
- [ ] 8. Profile larger villages and assess Jobs, Burst and ECS.

## Results

### Delivery transitions

- The [food delivery policy](../../../Assets/Simulation/FoodDelivery.cs) owns starting a trip, moving one item off a gate and handing it over. A producer may carry its own output. A porter delivering to the hall uses the existing return trip. Town still chooses jobs, walks, suspends sites and handles home deposits. No new fields, package or independent clock in the player.
- An empty worker with a seed claim passed the previous pickup validator. The new [bread route checks](../../../Tests/BreadRouteChecks.cs) reproduced that failure and now cover rejection, receiver closure, repeated handoff and same-tick reassignment. Existing tests also cover producer delivery, unavailable storage, dismantling and interrupted loaded trips.
- On .NET 8.0.428, compare Stateless 5.20.1 (Apache-2.0) with a C# switch in a temporary Release console project with tiered compilation disabled. Use one external state field. Idle accepts assign to fetch. Fetch accepts load to deliver or hall and cancel to back. Deliver accepts unload or cancel to back. All 20 state/event combinations matched, using CanFire to skip refused triggers. Reset to idle and run assign, load, unload with no side effects. After 1,000 warmups, 100,000 trips measured with Stopwatch and GC.GetAllocatedBytesForCurrentThread took 13.745 ms and zero bytes per trip for the switch versus 1,289.684 ms and 4,080 bytes per trip for one reused machine. Setup separately averaged 3,624 bytes per machine across 1,000 constructions.
- Keep direct C# guards for this small lifecycle. The comparison isolates transitions and excludes movement, status strings, simulation work and Unity. It establishes no game frame rate or player compatibility claim. No Stateless dependency remains. Revisit if branching or state hierarchy becomes difficult to express.

### Reproduction

- Run the [Release suite and generated checks](../../../README.md#build-and-check). Compare `dotnet Tests/bin/Release/net8.0/Tests.dll --settlement-trace` with a clean base build using `DOTNET_TieredCompilation=0` and `cmp`. Captured the original base de7ccfb, then integrated households and regenerated a clean 389f7eb baseline. All 144 records matched the integrated base byte for byte. The full suite and the extended bread route checks passed.
- FsCheck 3.6.0 (BSD-3-Clause) and FSharp.Core 5.0.2 are locked in the separate .NET project. No dependency changes to the ordinary suite or Unity. Run seeds 1739, 42, 5801 and 65537 individually. Each passed 300 inventory, 300 meal and 80 delivery cases. CI uses 1739. Generated trips cover one farm load, intermediate claims and JSON round trips through the .NET fixture. This does not test the platform storage layer or an entire village lifetime.
- An early property shrank a failure to pickup, suspend mill, resume mill. Dispatch can immediately issue a returned grain unit to another worker. Count it once and retain the seed credit. A separate temporary copy awarding two seeds per handoff failed on seed 1739 at tick 121 and shrank to a trip with no interventions. Two runs returned failure and identical output. No fault injection ships.
- No Mac or Web player build was run for this simulation-only change. The next open question is which catalog edit benefits most from an editor.

## Headless balancing amendment
- [ ] 9. Assess existing tools and run real seeded villages with explicit settings and policy changes.
- [ ] 10. Report food, retention, work and bakery evidence. Compare matched cases and replay recorded observations.
- [ ] 11. Test failures, CI smoke, clock boundaries and policy timing. Document a first-winter experiment and its limits.
- [ ] 12. Verify an isolated recipe comparison, invalid tuning and unchanged source files.
- [ ] 13. Verify a daylight Village start and distinguish the full-day Runa control case.
- [ ] 14. Check the pre-supper observation against the daily ledger and verify that observing it leaves the replay unchanged.
