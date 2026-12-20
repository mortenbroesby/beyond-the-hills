## Why

[The measured baseline](../measure-valley-runtime/baseline.md) found long boundary frames, serialization pauses and recurring HUD allocations. Decisions 09, 12, 27 and 28 require the same map, orders, clock and controls while costs fall.

## What Changes

Reuse overlapping world samples, return the validated checkpoint directly and avoid rebuilding unchanged HUD content. Compare identical player workloads before and after the combined change.

## Impact

Limit edits to the moving mesh inputs, checkpoint handoff, HUD content and packaged regression checks. Preserve all shaders, appearance, normal recalculation, discovery, game rules, save format and input. No new dependencies or changes to the profiler inside the simulation.
