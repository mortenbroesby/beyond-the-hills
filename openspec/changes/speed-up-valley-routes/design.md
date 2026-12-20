## Comparison

Freeze baseline paths and integer costs before editing Route. Compare the current SortedSet with the open-source .NET PriorityQueue in a disposable .NET 8 build and a reusable array-backed min heap compatible with Unity. Preserve the composite long key, stale-entry check, expansion order, heuristic and per-thread scratch ownership. Reset logical count even after early returns. Retain capacity at the largest frontier seen per thread. No cache of answers.

## Decision rule

Use the same Release harness, fixed seed, warmed searches from (0,1) to (3,1) and (-116,83), all maps, repeated batches and thread allocation counts. Compare median per-query times. Require identical outcomes, at least 20% faster distant median across maps, lower warm allocations and no local slowdown above 10% or 1 microsecond, whichever allowance is larger. Check Unity compilation and repeat representative queries in the Editor where available. Do not equate Editor timing with player frames.
