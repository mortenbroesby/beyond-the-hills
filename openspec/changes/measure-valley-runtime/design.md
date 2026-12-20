Use a build-only scripting define and separate output directories. Run one seeded settlement with real simulation, rendering and save paths. Exclude startup from idle and separate travel, explicit save and restart phases. Use a monotonic clock and fixed storage for sample collection. Attribute work to tick batches, refresh and terrain regeneration. Use Unity profiler counters where available, snapshot native memory and sample managed usage after collection. Report unavailable counters explicitly. Keep raw captures local. Reject incomplete evidence. Compare like scenarios, document platform differences and avoid treating development timings as shipping budgets.

The first packaged development run raised CreateImpl in the ValleyWorld field initializer, then failed in Figures. Allocate the same MaterialPropertyBlock at the start of Init before creating figures. No shader or rendering changes.

## Updated main comparison

The first Mac run showed a 74 ms median crossing, 38 ms median mesh work and 2,136 bytes allocated per median idle frame. On the integrated timber, construction and room revision, also time Discovery during crossings, and on Mono compare thread allocation around Advance, HUD drawing and explicit saves. Keep frame recorder values independent. A scope ends before returning control to the engine. Do not treat different counters or quantiles as additive.

Guard the profile HUD against input events during measurement. Only draw repaint events.

## Probe placement

The first version put 15 conditional blocks in game and rendering files, causing two merge conflicts. Use optional C# partial method calls as sample boundaries. Put declarations and implementations in the dedicated profiling file so the compiler erases calls without implementations. Reuse the packaged proof entry points for profile startup and keep simulation code untouched. Verify normal assembly and packaged proof.

## Allocation amendment

The native thread byte API returned zero across the entire run, including 20 serializations. Remove those scopes. Instead keep the working Unity GC frame recorder active in a native control trial after the main timings. Compare a frozen settlement with HUD drawing suppressed, HUD only, and Advance only. Measure total bytes on save frames. Report these as whole-frame observations including runtime overhead, never as exact function allocations. Retain the same timing and memory workload on Web.

## Web export validity

After switching from Mac, Unity reported successful incremental Web export but Chrome logged serialization layout and class 115 errors. Reject console errors and start the profiling Web export with a clean build cache. Keep ordinary exports unchanged.
