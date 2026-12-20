# Engineering roadmap

Keep the same playable settlement and independent C# simulation. Each row ends with a decision. Only the [first Editor baseline](changes/measure-valley-capacity/tasks.md) has implementation scope here. Later changes require their own scenarios, ordered tasks and review.

| Order | Player outcome | Trial and decision |
| --- | --- | --- |
| P0 · Checkpoint recovery | Return to a busy settlement after closing the browser | Measure both slots with inventory, buildings and explored roads. Test interrupted writes, fallback and foreign-build rejection. If growth threatens the Web limit, compare packed map fields and file-backed storage. Keep same-build saves only. |
| P0 · Frame and memory baseline | Cross the valley without pauses | Compare Mac and Web in the same scene. Record p95 and worst frame, tick and save times, managed allocations and retained memory after ten restarts. Use Unity Profiler and native Memory Profiler snapshots. Separate camera movement across 24-cell boundaries from five idle minutes. |
| P1 · Simulation boundaries | Preserve the order of work and notices at all speeds | Enforce a simulation assembly without engine references and keep .NET tests. After tutorial integration, trial a typed hall-completion event. Check pause, multiple ticks per frame, replay and restore without duplicate notices (12, 27, 28). |
| P1 · Valley authoring | Create a fourth playable valley without editing gameplay logic | Extract immutable geography from settlement state. Reproduce one valley through a shared definition, compare LDtk layers with Unity authoring and retain procedural input. Validate shore, slope, founding yards, reachable resources and bridge gates headlessly (05, 09, 11). Seek owner review before rendering changes. |
| P1 · Routing | Keep road previews accurate as traffic grows | Compare the current sorted set with a reusable heap on identical local, remote, obstructed and newly bridged trips. Require identical costs, tie paths and invalidation, lower allocations and no meaningful slowdown before adoption (02, 03). |
| P2 · Presentation | Keep travel and interaction smooth | Only pursue terrain chunks, pooling or Jobs if captures implicate mesh refresh or object churn. Compare four bearings, phone and mouse with owner-approved targets. Trial Input System or UI Toolkit separately when a concrete control problem warrants it. |

Defer ECS, wholesale NavMesh replacement and asset streaming packages until a measured workload justifies their integration cost. Check licence, version pinning, Web support, reproducible imports and removal cost before accepting dependencies.
