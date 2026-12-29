## Worker lifecycle
- [x] 1. Capture the base replay and characterize pickup, handoff, rejection, interruption and recovery.
- [x] 2. Compare Stateless and direct C# transitions and record a dependency decision.
- [x] 3. Isolate the chosen food delivery lifecycle, preserving the existing worker state and game rules.

## Generated tests
- [x] 4. Add locked FsCheck properties for generated operations, custody, recovery and inventory. Demonstrate failure reduction and replay.
- [x] 5. Add and run the generated check commands used in CI, compare the complete settlement replay and run the existing suite.

## Further work
- [ ] 6. Deferred by owner. Reconsider visual catalog editing only if headless balancing cannot answer an authoring need.
- [x] 7. Separate pickup decisions from execution and [compare Unity Behavior](pickups.md).
    - [x] 7.1 Capture the busy base, demonstrate the pickup regression and check precedence and custody.
    - [x] 7.2 Separate carrier choice from execution, avoid redundant scans and verify deterministic outcomes.
    - [x] 7.3 Compare Release and packaged profiles, assess Unity Behavior and record limits and next steps.
- [x] 7.4 Count repeated visits, test busy and released staff, reduce redundant routine searches and verify matched performance, outcomes and replay.
- [x] 7.5 Measure and reduce repeated hauler searches, verify competing jobs and live changes, and compare paired busy-day results and replay.
- [ ] 8. Follow up the [visibility measurements](../../engineering.md#performance-comparison) with direct row access in the live crossing. Include restart evidence for architecture task 7. Record separate decisions for Jobs, Burst and Entities after checking matched Mac and Web frames, replay and visual equivalence.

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
- [x] 9. Assess existing tools and run real seeded villages with explicit settings and policy changes.
- [x] 10. Report food, retention, work and bakery evidence. Compare matched cases and replay recorded observations.
- [x] 11. Test failures, CI smoke, clock boundaries and policy timing. Document a first-winter experiment and its limits.
- [x] 12. Verify an isolated recipe comparison, invalid tuning and unchanged source files.
- [x] 13. Verify a daylight Village start and distinguish the full-day Runa control case.
- [x] 14. Check the pre-supper observation against the daily ledger and verify that observing it leaves the replay unchanged.

## Headless balancing results

- The [runner and reproduction instructions](../../../Tools/VillageLab/README.md) reuse the actual C# clock, mayor, supply accounting, bakery ledger, production generator and .NET serialization pattern. Python's standard library handles batch input, comparisons and reports. Retain the game's fixed steps. A second discrete-event model such as [SimSharp](https://github.com/heal-research/SimSharp) would require mirroring gameplay. Consider [SALib](https://salib.readthedocs.io/en/latest/user_guide/basics.html) for sensitivity analysis once several independent parameters need joint sampling. No new package, Unity editor or player change.
- Checks use .NET 8 Release and Python 3. Run `python3 -B Tools/VillageLab/test_lab.py` and `python3 Tools/production.py --check`. The smoke suite covers replay, tampering, reversed and missing matches, ordered mayor changes, malformed settings, and a private compiled recipe. An unknown map and five starting loaves in a four-loaf camp each failed without creating a report.
- On simulation base `3ad1633` (source fingerprint beginning `4ffe78de`), compare the two [Hard opening scenarios](../../../Tools/VillageLab/opening.json) with and without `--bread 4`. Sixteen five-day runs span all four maps with seeds 7 and 17, Village at 09:00, automatic planning and no player input. The original eight runs missed 128 of 320 individual meals. Four starting loaves reduced that to 64 by covering day one. All eight villages in each group retained their eight villagers. At tick 3399 on day two, the original eight had zero completed bakeries and no public bread. Each produced four to six loaves later that day.
- Replaying the eight original Hard cases verified all forty days. A separate .NET build on the same simulation advanced in uninterrupted ten-second batches. All forty daily rows matched after removing only the extra pre-supper observation, including the serialized state fingerprints. These are checks of simulation outcomes, not interactive player or save tests.
- [Normal winter](../../../Tools/VillageLab/winter.json) covers Meadow and Pine, the same two seeds, Village opening and 56 days. Compare with the same scenario plus `"recipes":{"Bread":{"ticks":40}}` instead of 80 ticks. Both groups missed 32 of 1,792 meals, all at the second supper. All 448 winter portions were served in each group. All 32 residents stayed in each group. Faster baking saved 16,494 recorded baking ticks across the four villages. Total loaves changed from 952 to 950. The baseline recorded 914,498 of 994,338 oven ticks as Full, a category including stock targets and available storage.
- The 528 village days in these two paired experiments are small deterministic samples. They do not predict every seed, real player choices or a population beyond the starting eight. Test earlier supply or construction decisions next. No economy tuning, Mac build, Web build or release was performed.

### 7.4 · Busy workplaces

On c3020d95, after priorities, appointments and relief assignments, the routine site loop called Staff even when nobody could take work. It also checked the inputs, storage and staffing needed for status and accounting. Keep those observations. Collect a conservative summary of occupied sites using the more permissive relief roster. Stop summarising at the first available worker and use live searches as before. If no worker is free, a site without any reference has no crew and no candidate. The final loop cannot free a worker. Site numbers sharing a bit only cause an extra live search. Rebuild after movement on every step, including within a single frame.

Temporary counters on the warmed, measured day of `DOTNET_TieredCompilation=0 dotnet run --project Tests -c Release -- --crowd-profile` counted entries to WorkerScheduler.Staff, its worker loop and the new summary loop. Count HallSupply.Available and the inner SpaceFor separately during the same final loop, ending before RecordShifts. Count a busy pass if the relief roster offers nobody at entry. Reset after fixture setup. Exclude these probes from timing runs and shipped code.

| Day (4,800 steps) | Busy passes | Staff calls before → after | Worker entries before → after, including summary | Available / SpaceFor, both |
|---|---:|---:|---:|---:|
| Opening 8, seed 32 | 1,529 | 11,875 → 9,251 | 68,198 → 68,546 | 2,065 / 2,870 |
| Crowded Valley 32, seed 32 | 1,038 | 40,166 → 32,028 | 1,038,750 → 821,594 | 15,413 / 11,564 |
| Building Rush 32, seed 9 | 1,569 | 96,687 → 74,170 | 2,633,970 → 1,981,620 | 36,368 / 37,346 |

The summary reads 23,964 / 51,398 / 90,711 entries respectively. The opening paid 348 extra worker reads over a day. On both busy maps the avoided checks more than covered this cost. The count excludes nested haul-slot lookups. Keep the two separate supply queries until their contribution can be isolated without hiding stock changes.

The focused `--busy-roster` regression failed with the old unconditional search. It covers shared and reserved haulers, a partial crew, high site numbers, preserved labour and flour statuses, and assignment on return in separate and batched steps. The full Release suite, 680 generated cases (seed 1739), six VillageLab checks and a byte comparison of the 36-record settlement trace passed. The change touches neither controls nor layouts.

Run the uninstrumented Release crowd profile above five times per version, alternating order in each pair. The first set overlapped other builds. Building Rush totals ranged from 640 to 11,103 ms on the base alone. Repeat with other sessions holding Unity builds. The table shows medians of this second set, including the median of each run's worst tick. All ten pairs matched on the three serialized state digests, meals served, loaves baked and empty pickup steps.

| Repeat | Total ms | Tick p99 µs | Worst tick µs | Managed bytes |
|---|---:|---:|---:|---:|
| Opening | 22.3 → 23.0 | 25.1 → 25.4 | 461 → 447 | 150,984 → 150,984 |
| Crowded Valley | 125.5 → 111.4 | 111.9 → 90.9 | 1,739 → 2,983 | 380,816 → 388,224 |
| Building Rush | 322.1 → 331.4 | 185.2 → 202.3 | 4,160 → 4,103 | 3,933,640 → 3,926,216 |

[Fixed player profiles](pickups.md#reproduce) on 8f06530a ran 300 frames at 1280 × 720 with 32 residents, 12 initial projects, 299 dispatch passes, two pickups and two claims each. On Mac, dispatch median/p95 was 0.196/0.912 ms, tick 0.887/4.355 ms, frame 48.32/148.35 ms, GC 3,138/4,170 bytes and 233 frames exceeded 1/30 second. On Chrome WebGL the corresponding figures were 0.3/0.9 ms, 6/20 ms, 38/128 ms, 2,202/2,964 bytes and 209 frames. These are candidate checks only. No physical phone test or deployment.

The two busy days inspect 21% and 25% fewer worker entries. Day timing and allocation deltas are mixed. Keep this limited shortcut and measure nested haul-slot lookups next before further caching. Do not infer a frame-rate gain from search counts.

After integrating 9bb9fba5, the Release build, focused regression, three crowd digests and complete settlement trace still matched expectations. The packaged runs preceded the separate construction and animation updates.

### 7.5 · Hauler searches

[Scope](https://github.com/mortenbroesby/beyond-the-hills/commit/1488181c) precedes implementation ae5cedba. After foragers take jobs, basket, hall, machine and sawmill deliveries share one roster. Only a sole automatic porter gets a direct reference. Named and larger crews keep the ordered search. Each load still checks current tasks and trips. Assignments from earlier in the pass remain binding. Interactive queries keep their live eligibility rules.

In disposable copies of 6a6953ba and 4db6dcc7, count each adult position in positive-crew roster setup (including the new reverse search), each position in the general slot search and each worker inspected by TripCarrier. Reset after warmup. These counts exclude ordinary work-site scans and direct reference comparisons.

| Day | Roster builds | Setup positions | Slot search positions | Trip positions |
|---|---:|---:|---:|---:|
| Opening | 4,084 → 4,800 | 32,672 → 43,200 | 9,220 → 0 | 5,076 → 4,995 |
| Crowded Valley | 4,800 → 4,800 | 153,600 → 158,400 | 593,642 → 0 | 0 → 0 |
| Building Rush | 4,802 → 4,802 | 153,664 → 158,464 | 337,105 → 11 | 0 → 0 |

The opening pays for eager setup even on quiet steps. Its trip checks fell from 564 to 555 because sawmills reuse the selected slot. The two busy days exercise staffing, with no free-trip queries. The separate Release regression `--haulers` checks two mills, a named replacement whose slot remains in transit and the next free slot. It failed before implementation with 6,400 bytes allocated in 100 warmed waiting attempts, now zero. Staffing tests cover control exclusions, builders, foragers and named reservations.

Run `dotnet build Tests -c Release` and `dotnet Tests/bin/Release/net8.0/Tests.dll --crowd-profile` with DOTNET_TieredCompilation=0 on .NET SDK 8.0.428. Medians of five alternating pairs without counters, 4,800 steps per day. Repeated on a quiet machine after integrating #492 and #493. All sampled state hashes and outcome counters matched, including 8/32/32 fed and 805 fetch ticks in Building Rush. The 36 records from `--settlement-trace` matched byte for byte.

| Day | Total ms | Tick p99 µs | Worst tick µs | Managed bytes |
|---|---:|---:|---:|---:|
| Opening | 24.8 → 22.5 | 26.9 → 24.1 | 461 → 482 | 145,544 → 87,368 |
| Crowded Valley | 115.7 → 106.4 | 85.0 → 83.9 | 1,530 → 1,822 | 387,248 → 387,680 |
| Building Rush | 358.8 → 317.5 | 208.6 → 192.3 | 4,632 → 4,121 | 3,929,592 → 3,931,656 |

The reliable wins are fewer busy-day searches and zero allocations at the waiting sawmill. Busy-day bytes rose slightly. An earlier run against 32592c42 overlapping other tests had worse p99 in Building Rush (705 → 820 µs). Timing varies with machine load. Measure multi-porter traffic before considering any larger index.

[Packaged player checks](pickups.md#reproduce) on ae5cedba before #492 and #493 used Building Rush at 1280 × 720 for 300 frames. Both ran 299 passes, two pickups and two claims with 32 residents, 30 sites and 12 projects. Mac median/p95 dispatch was 0.266/0.525 ms, tick 0.950/2.396 ms, frame 45.024/72.651 ms, GC 2,954/3,778 bytes. Chrome WebGL recorded 0.300/0.900 ms, 6/24 ms, 42/180 ms and 2,066/2,642 bytes respectively. Frames over 1/30 second numbered 271 and 216, respectively. These single player runs establish no frame-rate improvement. No layout changes, physical phone test or deployment.
