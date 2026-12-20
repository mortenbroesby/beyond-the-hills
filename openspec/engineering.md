# Engineering roadmap

Keep the same playable settlement and independent C# simulation. Each row ends with a decision. The [first Editor baseline](changes/measure-valley-capacity/tasks.md) and subsequent trials have separate scenarios, ordered tasks and review.

| Order | Player outcome | Trial and decision |
| --- | --- | --- |
| P0 · Checkpoint recovery | Return to a busy settlement after closing the browser | Measure both slots with inventory, buildings and explored roads. Test interrupted writes, fallback and foreign-build rejection. If growth threatens the Web limit, compare packed map fields and file-backed storage. Keep same-build saves only. |
| P0 · Frame and memory baseline | Cross the valley without pauses | [Mac and Web baseline and rerun instructions](changes/measure-valley-runtime/baseline.md). [Terrain, save and HUD results](changes/reduce-valley-runtime-costs/tasks.md). [Fog and woodland results](changes/trim-discovery-work/tasks.md). [Woodland reuse trial](changes/measure-woodland-lifetime/tasks.md). Recheck slow departure frames on quiet hardware and Web. |
| P1 · Simulation boundaries | Preserve the order of work and notices at all speeds | [Settlement replay and packaged proof](changes/separate-settlement-policies/tasks.md) cover shared terrain, supply, steward decisions and construction notices. Town owns the clock, commands and saves. Measure dispatch costs before separating worker scheduling (12, 27, 28). |
| P1 · Valley authoring | Create a fourth playable valley without editing gameplay logic | [Willow Inlet trial](changes/author-valley-maps/tasks.md) · [Authoring guide](../Maps/README.md). Use portable presets for procedural terrain. Revisit painted layers when an author needs to place features by hand. Keep the owner review gate for rendering changes (05, 09, 11). |
| P1 · Routing | Keep road previews accurate as traffic grows | Compare the current sorted set with a reusable heap on identical local, remote, obstructed and newly bridged trips. Require identical costs, tie paths and invalidation, lower allocations and no meaningful slowdown before adoption (02, 03). |
| P2 · Presentation | Keep travel and interaction smooth | Only pursue terrain chunks, pooling or Jobs if captures implicate mesh refresh or object churn. Compare four bearings, phone and mouse with owner-approved targets. Trial Input System or UI Toolkit separately when a concrete control problem warrants it. |

Defer ECS, wholesale NavMesh replacement and asset streaming packages until a measured workload justifies their integration cost. Check licence, version pinning, Web support, reproducible imports and removal cost before accepting dependencies.
