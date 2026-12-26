## Context

The earlier direction and Mist shader modelled distant relief and a band of vapour. The active trim-discovery-work change validates a signed distance field. Keep that field unchanged.

## Goals / Non-Goals

Hide terrain from the zero crossing outward. Reach pure black beyond a short fog bank. Preserve known silhouettes and all four bearings without changing exploration.

## Decisions

Use signed distance for two smooth transitions. Blend from clear ground to opaque vapour at the midpoint. Shade that vapour down to zero outside, with wind affecting density but never uncovering hidden land. Keep upright artwork anchored to explored ground and suppress weather on unknown ground. Use real wide and portrait captures to compare black pixels with the previous player.

## Risks / Trade-offs

The owner clarified that black belongs beyond the mist. A hard edge exposes cell contours and a broad blue gradient recreates the original artifact. Check at a distance and up close, in daylight and after dark. Keep interface elements visible.

## Owner refinement

The first soft pass reached black within four walking steps. Extend only the outer falloff to about seven steps, inside the existing ten-step survey margin. Layer finer world-space noise at close zoom and filter subpixel wisps at a distance. Preserve the inner opacity curve so the playable clearing stays the same size.
