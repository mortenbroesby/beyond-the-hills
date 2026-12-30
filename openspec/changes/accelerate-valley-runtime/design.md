## Approach

Compare identical seeds and complete day digests in Release. Use operation counts or isolated timings to identify repeated work. Prefer local reuse within one generation, tick or frame. Any longer reuse must account for mutation and replacement and have a regression check. Keep ordering, randomness, time steps and validation intact.

Measure packaged Building Rush separately with the same settings on each revision. Separate world startup and CPU refresh from frame intervals. Reject changes that trade visible fidelity or freshness for speed. Revert each independent optimization if the target cost fails to improve reproducibly.

## Production references

- [Unity profiling on the target platform](https://docs.unity3d.com/6000.0/Documentation/Manual/profiling-target-device.html) motivates the paired packaged runs. The simulation harness isolates work that a frame interval can hide.
- [Unity memory profiling](https://unity.com/how-to/use-memory-profiling-unity) highlights allocations from temporary strings and gameplay loops. Measure warmed conversations and repeated missing-input status updates directly.
- [V Rising](https://unity.com/resources/stunlock-studios-v-rising) reduced rendering submission costs by batching. Here the road texture is already batched. The expensive part was repeatedly deriving it from every cell. Compare validated road snapshots and keep the existing texture and upload path.
- [Subnautica](https://create.unity.com/creating-the-undersea-world-of-subnautica-case-study) used Addressables to address asset memory pressure. WebOpening already defers the large resident maps. This session isolates CPU generation from delivery and keeps that loading and fallback path intact.

## Camera crossing follow-up

Revisit the [visibility trial](../measure-visibility-jobs/results.md) in a packaged player. Compare the current cell API with a clipped row scan of the same discovery bits. Limit changes to how the unswept mask and its bounds are filled. Preserve the chamfer sweeps, woodland, reveal rules, field size and upload. In a temporary profile, pan the same Building Rush view across region boundaries and verify equality of all 52,441 samples and the four bounds. Test smaller maps and all edges separately. Only retain a measurable improvement in the live fog pass. No dependency or threading changes.

## Terrain streaming follow-up

The matched crossing trial measured roughly 129 ms of terrain streaming against 2.4 ms of fog work. Reuse unchanged sampled geometry across overlapping 24-tile camera moves. Keep data local to the current world and invalidate it on terrain rebuild or non-overlap. Preserve vertex order, water attributes, tint, normals, topology and shader-driven current. Compare actual mesh streams to full regeneration during travel, relaunch and camera jumps. Reject if output changes or retained buffers grow with travel.

## Allocation follow-up

The elapsed-time Mac profile showed a 17.6 MB peak allocation during camera travel. The first overlap grows a second set of terrain lists from zero. Test sizing those lists from the current window at first use, then reuse capacity. Keep the two-window limit and the single-window startup footprint.

Checkpoint writes allocated about 3.65 MB per frame in both long runs. Measure the separate checkpoint cost fixture. Try renting UTF-8 staging buffers for the encode and decode phases, using only the actual byte counts. Return on every path including failed reads. Keep the JSON, gzip and base64 format, build checks, independent decoded copy, maximum lengths, malformed input handling, marker publication, fallback and durable write cadence unchanged. Compare repeated writes, switched slots and all restart checks before deciding.

## Repeatable player comparison

Building Rush starts with 32 residents, 30 sites and 12 projects. The elapsed-time validator still expects 38 sites while the frame validator expects 30. Share one explicit fixture between these modes and use its starting site count for the phase minimum. Keep the existing cross-platform settlement comparison and rejection of partial runs.

## Chrome restart timing

On the player from PR 526, three of four stock restart trials failed on latest or backup while other Unity jobs were running. In two further traces the browser closed before a preference write began. A longer observation saw the first 17,543-byte IndexedDB write begin 2,258 ms after the write pass message and complete at 2,346 ms. The Node timer had allowed only 2,000 ms from the console event, which occurs inside the Unity frame. Yield to a subsequent animation frame before the existing wait. Retain the cold launches and their data checks as the proof of persistence. Avoid relying on private file layouts or extending the delay for all slow devices. This addresses test ordering only. A successful in-game write does not guarantee storage has finished when a tab closes immediately.
