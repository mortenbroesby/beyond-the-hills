# Food pickup decisions

Task 7 covers the food dispatch decision in [BreadRoutes](../../../Assets/Simulation/BreadRoutes.cs). The mayor, production rates, controls and presentation stay unchanged.

## Why this decision

After movement, each simulation step tries ready sources in delivery order. Producers also offer a finished batch immediately. A hauling post gets first refusal, then the producer, then the named worker. A busy named miller keeps the assignment. Previously the general fallback took the first idle non-adventurer, including when a later helper was already at the gate.

Keep the first eligible helper as a fallback and stop at the first one standing on the gate. Use simulation coordinates, independent of visual spacing. This only optimises a zero-distance pickup. A worker one step away still competes in roster order. No candidate pathfinding or persistent bid cache is involved. If nobody can leave and the hall has room, skip the receiver search. If storage is full, check for a direct customer so the waiting reason remains accurate. Re-evaluate the live priority when a worker becomes available.

The selected slot only becomes a claim when a destination exists. The worker's task continues to own the source and receiver. Keep checking the source throughout the walk, including after restore, without allocating a capturing search predicate every step.

## Outcome

The regression first failed on 643d6e02. With a waiting unit of flour, a sleeping worker, a controlled resident and two idle helpers at the gate, the first available local helper collects on step 2 and delivers on step 47. The former roster choice collected on step 72 and delivered on step 117. Appointing porter 6 retains the 72/117 trip. No flour changes hands on assignment.

In the existing Meadow seed 0 Easy late-supper test, put worker 4 at the mill with 390 steps left. Two loaves bake on either rule. The original serves four of eight diners. With the new rule six eat because one loaf gets home in time. Without a local helper four still eat. Explicit haul priority for the other bakery still feeds eight. This measures a tight deadline, not a population-wide forecast.

## Unity Behavior comparison

[Unity Behavior](https://docs.unity3d.com/Packages/com.unity.behavior@1.0/manual/index.html) could show a selector for post, producer, appointment and fallback, with interactive graph debugging. The appointment branch would need to distinguish a busy appointee from a missing one. A graph per resident would still need ordered arbitration across residents and sites. Even one central graph would need custom queries for slots, goods and gate positions and a synchronous handoff before the next site bids.

The [graph agent](https://docs.unity3d.com/Packages/com.unity.behavior@1.0/api/Unity.Behavior.BehaviorGraphAgent.html) depends on Unity. The same authoritative choice must run in the engine-free Release suite and VillageLab. A graph calling the C# selector duplicates orchestration without replacing any expensive query. Keep the synchronous C# decision and adopt the additional Unity performance measurements. This is an integration comparison. No Behavior package was installed or timed. Revisit graph authoring if designers need to iterate branching choices independently.

## Reproduce

Use the same machine and .NET 8 Release runtime for both versions. For the old policy run the same final Tests sources with BreadRoutes.cs and Hauling.cs from 632514c8 in a disposable copy of this branch before integrating other work. That commit already includes the profile probes. The focused pickup and late-supper assertions are expected to fail on the old policy. Use the reporting mode for the paired runs.

```sh
export DOTNET_TieredCompilation=0
dotnet build Tests -c Release
dotnet Tests/bin/Release/net8.0/Tests.dll --crowd-profile
dotnet Tests/bin/Release/net8.0/Tests.dll --settlement-trace > settlement.trace
```

Compare the two traces with `cmp`. Each profile warms one full day per fixture before timing another fresh 4,800 steps. The digest samples serialized state every 200 steps outside timing. Fetch ticks sum residents in FetchFood after each step. The waiting probe separately repeats the same decision 20,000 times after 100 warmups with a sleeping miller and no advancing clock. It exaggerates this branch to expose its cost. It is not a forecast of how often the branch runs.

For packaged players use the [performance build commands](../measure-valley-runtime/baseline.md#reproduce) for ProfileMac and ProfileWeb. Add `-decisionProfile` to the Mac player command. Serve the Web build at the documented loopback address and run `node Tools/profile-web.cjs --decisions` with playwright-core available. Both use the same fixed input window, 30 warmup frames and 300 measured frames at 1280 × 720. Check the scene, phase, decisions and done lines before comparing the fixed metrics. The normal six-minute report expects a different workload.

Dispatch uses elapsed main-thread time in ScheduleWork aggregated per frame with a pass. It sits inside the simulation tick. Pickup counts include immediate sends by producers as well as dispatch retries. GC Allocated In Frame uses the existing Unity ProfilerRecorder and covers the whole player frame. The slow-frame count uses an interval greater than 1/30 second. The probes only compile into performance builds.

## Measurements on the pinned base

Compare 643d6e02 with the pickup implementation in 3be3b5e6. Use the same tests and profile probes on both. Both versions ran locally on the same Intel Mac. Each .NET 8.0.428 Release set alternated old/new then new/old over five pairs. Timing uses elapsed time on the simulation thread, including preemption. These are exploratory measurements on a shared laptop.

The first set overlapped other Unity proofs. Building Rush median total was 1064.3 → 986.6 ms, p99 1694.1 → 1153.2 µs and allocations 4,024,280 → 3,930,584 bytes. The waiting probe took 155.71 → 59.40 ms. Because control timings varied too, repeat the complete set starting with no other Unity player or editor active.

| Repeat, median of five runs | Total ms | Tick p99 µs | Worst tick µs | Managed bytes |
|---|---:|---:|---:|---:|
| Opening, seed 32, 8 | 25.5 → 29.8 | 28.7 → 30.8 | 450 → 617 | 154,328 → 151,856 |
| Crowded Valley, seed 32, 32 | 113.4 → 124.6 | 84.7 → 87.9 | 1,470 → 1,579 | 384,880 → 381,400 |
| Building Rush, seed 9, 32 | 342.3 → 405.7 | 189.2 → 222.8 | 4,209 → 5,744 | 4,026,872 → 3,929,472 |
| Waiting miller, 20,000 calls | 57.43 → 26.71 | — | — | 0 → 0 |

All ten pairs agreed on every fixture digest, diners fed (8, 32, 32) and empty pickup worker-steps (0, 0, 805). The waiting case improved in every pair. Building Rush saved about 2.4% of tick allocations in the repeat, consistent with removing a closure during each approach. Its repeat totals ranged from 341–387 ms before and 342–694 ms after. The full-day timing changed direction between sets. Treat the higher repeat p99 as a risk. No whole-loop speedup is established.

### Packaged players

Unity 6000.3.31f1, Intel Iris Plus Graphics 640, Chrome 159.0.8154.108 with ANGLE Metal. Each run started and ended with 32 residents and 30 sites, with 12 projects at entry. All recorded 299 steps and 299 dispatch passes, two pickup decisions and two claims in 300 frames. The first fixed increment leaves a fractional tick. Times are median / p95 / max in ms. GC is bytes per frame.

| Player | Dispatch | Simulation tick | Frame | Over 33⅓ ms | GC |
|---|---|---|---|---:|---|
| Mac base | 0.269 / 0.499 / 2.988 | 0.779 / 1.758 / 4.629 | 34.226 / 51.533 / 69.594 | 224 | 3138 / 3962 / 2978990 |
| Mac change | 0.269 / 0.480 / 2.545 | 0.800 / 1.683 / 4.732 | 33.690 / 50.965 / 67.885 | 210 | 3138 / 3962 / 2981278 |
| Web base | 1.9 / 3.5 / 11.7 | 7 / 15 / 31 | 33 / 111 / 206 | 135 | 2202 / 2778 / 2977918 |
| Web change | 2.7 / 6.3 / 28.8 | 9 / 27 / 68 | 44 / 147 / 245 | 242 | 2202 / 2778 / 2977918 |
| Same Web change replayed | 1.7 / 3.0 / 3.4 | 6 / 14 / 23 | 32 / 90 / 138 | 104 | 2202 / 2778 / 2977918 |

The slow Web run overlapped other work. Building refresh p95 alone moved from 85 to 103 ms. Replaying the same binary without an active Unity build at launch reversed the frame difference. Avoid attributing it to two claims. Keep [the #428 limits](../measure-visibility-jobs/results.md) in mind. This short stationary window measures neither crossings nor phone performance. No layout or input changed. No physical phone, Safari, release or deployment check was performed.

Next, measure why the dispatcher revisits sites when no eligible workers remain. Count expensive staff and supply queries per pass before considering a short circuit. Preserve status observations, appointment priority and retries after a worker becomes idle. Repeat the busy day on a dedicated host before treating timing differences as representative.

## Integration

After integrating df38c3f0, compare again with a fresh extraction of its Tests and Assets/Simulation using the same reporting code. All three crowd digests matched their respective new baselines and all 36 settlement trace records matched byte for byte. The Release suite, locked SimulationProperties (300 inventory, 300 supper and 80 delivery cases with seed 1739), six VillageLab checks and the Web runner syntax check passed. The packaged comparisons above deliberately use the pinned pair before the other sessions' map, storage, control, mining and animation changes.

Five further alternating pairs on this integrated base agreed on all replay digests and meals. Median Building Rush totals were 396.5 → 391.4 ms, tick p99 243.7 → 248.4 µs, worst tick 5.16 → 4.89 ms, and 4,024,520 → 3,926,616 bytes. The isolated wait took 73.96 → 30.47 ms with zero managed bytes. Other player proofs were active. The consistent gains are the shorter gate trip, cheaper wait and smaller allocation volume.
