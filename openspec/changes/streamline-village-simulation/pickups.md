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
