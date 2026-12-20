- [x] 1. Establish settlement load, route repetition and baseline replay. Compare BlueRaja on identical inputs.
- [x] 2. Extract navigation ownership and verify routes and allocation.
- [x] 3. Separate dispatch and worker selection, checking priorities, ties, limits and recovery.
- [x] 4. Replay, compare performance, verify packaged players and validate cumulative scope.

## Decisions 02, 03, 12, 27 and 28

Keep the reusable heap. The route workspace now owns the queue, stamps, distances and predecessors per thread and receives the town and roads per search. A dispatch pass owns the hauler reservation and reads current assignments for each job and outing. The clock still advances workers before assigning new work. No changes to player orders, priority, resources, save fields or timing rules.

## Reproduce

From the repository root on the Intel Mac with .NET SDK 8.0.428, run each command in Release mode.

```sh
dotnet build Tests -c Release
export DOTNET_TieredCompilation=0
dotnet Tests/bin/Release/net8.0/Tests.dll --routes
dotnet Tests/bin/Release/net8.0/Tests.dll --dispatch
dotnet Tests/bin/Release/net8.0/Tests.dll --settlement-trace > /tmp/settlement.trace
dotnet Tests/bin/Release/net8.0/Tests.dll
```

### Queue comparison

For the isolated BlueRaja run, copy the simulation and Tests at `ebaa8fe`. Reference only the netstandard1.0 assembly from [OptimizedPriorityQueue 5.1.0](https://www.nuget.org/packages/OptimizedPriorityQueue/5.1.0) in the disposable test project. Replace only RouteFrontier with a GenericPriorityQueue of GenericPriorityQueueNode subclasses and long priorities. Start at 64 and double on overflow. Keep nodes in a reusable list, recycling dequeued nodes via a stack. On reset clear queue and stack, rewind the list cursor and enqueue the first key. Return the dequeued priority unchanged. This tests exact composite keys including tie order. No dependency was added to the game.

Each entry shows local µs / distant ms per query. Use the [existing route protocol](../speed-up-valley-routes/tasks.md) with all four valleys, three process medians, alternating original and BlueRaja in AB, BA, AB order. The extracted workspace column is a separate three-run regression check on `02df4d8`.

| Map | Original | BlueRaja | Extracted workspace |
| --- | ---: | ---: | ---: |
| Meadow | 3.821 / 12.604 | 4.478 / 17.040 | 3.263 / 11.611 |
| Pine | 3.799 / 13.810 | 4.406 / 18.581 | 3.164 / 12.754 |
| Crown | 3.821 / 11.933 | 4.594 / 16.568 | 3.252 / 10.941 |
| Inlet | 3.830 / 11.891 | 4.610 / 15.191 | 3.280 / 10.777 |

All warmed queries measured zero bytes allocated on the calling thread. This excludes initial buffer and node allocation, growth and output paths. All three passed exact route tests and matched the original 144 serialized settlement records byte for byte, including all maps, difficulties, pauses, interrupted work and restores. Machine load varies. These are simulation results only.

### Dispatch

Seed 7, Meadow, Easy after 300 simulation seconds. Compare the ordinary workforce with a synthetic increase to 32 using the same nine-site settlement. Each batch restores its start and advances 2,400 individual ticks. Compare final fields with a paused and restored two-minute run. Tests also challenge recovery precedence, equal hammer skills, priority, crew limits and hauler reservations.

In a disposable copy at `1d97883`, clear a set each fixed step and count repeated (start, end, stroll, MapRevision) requests using live roads. Time the dispatch section from recovery through visits separately with Stopwatch. Eight workers issued 162 searches with zero repeats. With 32 workers, 33 of 363 requests repeated. Median batch averages for dispatch were 1.53 and 3.21 µs per step including probe overhead. Retain immediate searches. Revisit shared routes if larger settlements show costly repetition. This fixture increases labor supply without growing the number of job sites.

Alternating Release builds at `1d97883` and `02df4d8` in AB, BA, AB order gave median whole-tick times of 6.77 → 6.20 µs for eight workers and 17.53 → 17.06 µs for 32. Median allocations stayed at 61 and 65 bytes per tick respectively. Final serialized fields matched across revisions for both loads. Timing variation exceeds the small differences.

### Player verification

Unity 6000.3.31f1 `ValleyBuild.Mac` and `-valleyProof` at 1280×720 and 390×844 both passed on `02df4d8`, including same-build recovery and foreign-build rejection. Portrait is a desktop viewport. No candidate Web build or physical phone test. The full .NET suite, `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main` passed.
