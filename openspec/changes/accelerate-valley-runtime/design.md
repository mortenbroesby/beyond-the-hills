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
