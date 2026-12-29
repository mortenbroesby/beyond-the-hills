## Boundaries

Keep dispatch priority, world queries, walking and step order in Town. Isolate transitions from assignment through pickup, delivery or cancellation. Worker.Task remains authoritative. Use existing GoHome cleanup, including preservation of loaded cargo. Share validation with restore where applicable without rebuilding a parallel ledger.

## Experiments

Run a .NET-only Stateless trial against the same events, including illegal transitions. Compare outcomes, steady-state managed allocation, time and setup cost. Choose the simplest verified option. A runtime package would require separate Mac and Web compatibility and removal checks before adoption.

Keep generated checks separate from the existing dependency-free runner. Pin and lock test dependencies. Use bounded reproducible seeds and shrinking, plus a replay command. Generate real operations, check ownership and conservation at intermediate steps, exercise restore and compare with independent expectations. Prove a deliberately wrong rule fails outside the committed suite. Run the normal Release suite and compare a clean base trace byte for byte.

## Later decisions

Use one recipe edit and an invalid edit to assess editor authoring. Compare the same mayor decisions under changing food and winter demand. Measure large saves and crossing frames before any engine integration. Require a separate design and approval for each follow-up.

## Headless balancing

Reuse Town.NewValley with Runa stationary, SetPlanning, the fixed clock and EconomyDay records. Run one bounded data-defined batch at a time in a separate .NET project. Use standard Python argument parsing and JSON for experiment orchestration and comparison. Scenarios select maps, difficulties, seeds, duration, optional starting bread and dated mayor decisions. Keep experimental stock separate from normal starts. No gameplay patches, random seed substitutions or parallel shared towns.

Report the completed day before confusing it with the next dawn. Attribute food and oven ticks to that day, describe population and storage as observations at the next dawn, and distinguish sampled worker states from per-tick counters. Record departures and meal deficits separately because two villagers are protected from departure. Pair cases by identity and require equal horizons. Capture simulation source identity and replay inputs. Reject malformed or duplicate runs and detect drift at the first differing observation. Cap workloads and keep routine CI small. Defer automated parameter search until there are multiple validated knobs and a chosen objective.

### Isolated recipe trials

The first seeded year showed the oven spending long periods at stock limits. To test whether faster baking improves meals, allow numeric recipe tick and yield experiments using the existing production generator in a private temporary build. Reject unrecognized fields, stale source catalogs and invalid ranges. Include inputs in comparisons and replay. Do not write to the real catalog, generated game code or player builds.

### Opening time

Coordinate with the daylight opening work in #119. Name the experimental opening explicitly. A full day with Runa stationary begins at 03:00. Village at 09:00 applies the same planning choice and releases control with a quarter day elapsed and no earlier work. Advance only the remaining ticks on day one. Keep opening choice in the report so paired comparisons can distinguish the cases.

Observe stock, production and completed ovens one tick before supper. Split only the ten-second batch containing the serving deadline. Compare the resulting state digests with ordinary unsplit stepping on matched cases.

## Task 7 · Decide before claiming a load

Town.Tick calls ScheduleWork after workers move. SendFood also runs at production. Separate a synchronous read-only choice of worker and slot from the existing FoodDelivery transitions. Retain the first available post carrier, then producer, then the named worker (wait if busy). Only the general fallback compares idle residents at the source gate, breaking ties in roster order. Keep the old fallback order elsewhere. Avoid new path searches per worker and repeated haul-slot queries. Skip unnecessary receiver searches where the waiting state is already known. Do not retain decisions across ticks or introduce a second reservation list.

Compare a fixed seed crowded day and a controlled pickup with the same initial conditions before and after. Count decisions and measure dispatch, tick and frame tails and allocations using the existing performance players. Keep the simulation engine-independent and exclude profiling overhead from ordinary builds. Assess Unity Behavior against the same selection, timing and replay contract. Require evidence before adding a runtime dependency.

## Busy workplace pass

Measure actual worker visits and supply queries in the two 32-resident days first. Limit the shortcut to routine site selection after directed work and appointments. A local summary may rule out a search only when neither a candidate nor an existing assignment can affect the answer. Preserve live checks for ambiguous cases, relief crews and special staff. Keep all status and supply evaluation in place. Rebuild within each step, with no saved cache, per-step allocation or Unity dependency. Compare the same Release workloads and serialized traces, including retry on the next step. Discard shortcuts that lose useful results or consistently cost more than they save.

## Hauler searches

Count roster construction, slot probes and trip checks over the same crowded workloads. Reuse stable eligibility information only within a dispatch interval where assignments cannot change who holds a haul slot. Keep idle state and trip ownership live. Do not retain a snapshot across steps or make interactive roster queries stale. Verify the decision against the original order, including a named reservation, an active trip after reassignment and two competing deliveries. Compare operation counts, allocations, timings and deterministic replays.
