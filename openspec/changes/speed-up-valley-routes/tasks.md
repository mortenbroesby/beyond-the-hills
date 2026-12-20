- [x] 1. Freeze ordered route and cost expectations from the sorted set, including ties, obstacles, bridges, roads and mixed queries.
- [x] 2. Run the same warmed local and distant workload across three valleys on the baseline, framework queue and reusable heap.
- [x] 3. Adopt only a qualifying Unity-compatible frontier and verify the full simulation and Unity checks.
- [x] 4. Record the decision, limitations, commands and cumulative OpenSpec validation.

## Decision and evidence · 20 December 2026

Adopt the reusable binary min heap. Median distant time across the maps dropped 39% (27.581 to 16.756 ms). Local queries improved on every map. The original key includes the cell index, so ties still resolve in the same order. Only strictly better distances enqueue a cell again. Old entries still fail the existing stale-key test. The heap retains its high-water capacity per searching thread and can allocate when growing.

### .NET 8.0.416 Release on Intel Mac

Each cell shows local microseconds / distant milliseconds per query. Run the same harness against the original Routes.cs from ab66d1f, the framework experiment and the shipped heap. For the disposable framework trial substitute a fresh PriorityQueue<long,long> per search, enqueue each key as both element and priority, and replace Min/Remove with Dequeue. This .NET 8 API is outside the Unity project's .NET Standard surface.

| Valley | SortedSet | Framework queue | Reusable heap |
| --- | ---: | ---: | ---: |
| Meadow | 6.027 / 27.581 | 5.363 / 18.336 | 4.670 / 16.756 |
| Pine | 7.552 / 27.920 | 5.430 / 19.707 | 4.761 / 19.489 |
| Crown | 6.245 / 23.992 | 5.571 / 17.332 | 4.974 / 16.279 |

After warmup, the original allocated 912 bytes per local query and 1,223,376 / 1,350,576 / 1,177,584 bytes per distant query respectively. Framework queue allocated 568 / 32,968 bytes for local / distant. Reused heap measured zero bytes on the calling thread in both workloads. These exclude result lists, initial scratch space and Unity allocations.

Run `dotnet build Tests -c Release` and `DOTNET_TieredCompilation=0 dotnet Tests/bin/Release/net8.0/Tests.dll --routes`. The harness checks exact costs and step sequences before measuring five batches of 5,000 local or three distant queries each. Seed zero, Easy, from (0,1) to (3,1) and (-116,83). Take the median of three process medians, rotating order ABC, CAB, BCA in table column order. All candidates passed. An earlier run overlapped a system load spike (the same heap query ranged from 19 to 958 ms) and gave inconsistent rankings. The table uses the complete repeat with the Editor closed.

### Unity 6000.3.31f1

Separate Editor launches were also sensitive to load. For a paired check, temporarily compiled the baseline simulation under a separate namespace in Editor only. Ran Tools/unity-batch.sh with -batchmode -nographics -quit -executeMethod RouteTiming.Run. Warmed both, alternated first position over six batches (1,000 local or three distant), and compared costs on every call. Original to heap median distant milliseconds were Meadow 51.24 to 33.29, Pine 40.68 to 24.57 and Crown 37.45 to 23.37. Local times also fell. Removed the temporary duplicate and driver. No player frame or browser timing claim. Next question — how much of a busy frame is spent issuing repeated route requests?

Full `dotnet run --project Tests -c Release`, `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` (27 changes) and `git diff --check origin/main` passed against ab66d1f.
