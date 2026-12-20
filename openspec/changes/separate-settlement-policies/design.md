## Boundaries

- Build one immutable terrain per catalog entry on demand. Hide arrays, expose terrain queries and keep mutable roads, bridges, discovery and occupants per town. Fishing uses a shore query. Retain the existing public Town queries used by tools and the game.
- Separate project prerequisites, material feasibility, deterministic tie breaking and site choice from clock advancement and order execution. Planning reads facts and supplies. Town retains player state, placement validation and commits. Day and layout preferences must keep their exact seed and round semantics.
- Give supply accounting the stock and existing collections it needs, with no Town reference or independent serialized copy. Compute capacity, carried goods, recoveries and the protected plank floor from current state. Preserve each supplier's exemption, in-flight deliveries and founding rules. Assignments and physical transfers remain in their current order.
- Use an auto-referenced assembly definition with no engine references. Preserve the worker interpolation sample as transient state, readable by rendering and stageable by the Mac proof. Do not grant the entire player assembly access to simulation internals.

## Evidence

Before refactoring, record field-based state and order details on a fixed timeline in all four valleys, including pause, fractional advance, changed pace, interrupted work and restore. Compare identical traces on the same .NET runtime after extraction. Keep focused behaviour tests rather than committed dumps or platform-dependent timing assertions. Verify the unchanged full suite and packaged player with isolated save keys. Account for the parallel timber-storage work without adopting its pending gameplay changes.

## Amendment after the first packaged run

Advance currently compares the hall, suspended camp, bridge count and site count across a frame. Return a per-call value from Tick and record transitions at the successful mutation. Accumulate flags and the first newly commissioned project across simulation steps. Keep the existing UI priority (completion before founding order, then bridge, then the existing day logic and first project), text and eligibility. No persisted events, observer list or callback bus. Direct player orders outside Tick must not be replayed. Keep other presentation concerns outside this experiment.
