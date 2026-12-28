## Context
Decisions 02, 11, 12, 26 and 27. The owner approved a playable comparison of phases 1–5 after the three cross sections. Keep the hidden grid, one level floor, usable gates, original Nordic models and rotating camera.

## Goals / Non-Goals
Show relief, stone bases, ground editing, paths and a rock-backed home together. No balancing, deployment, full volumetric tunnels or water simulation.

## Decisions
Derive ground, route costs, placement and checkpoints from the same deterministic elevation samples. Keep editing explicit, bounded and clear of water and existing structures. Fit the downhill foundation to the grade and meet the uphill face with stone and turf. Use the existing room system. Compare Unity terrain heights, holes, sculpting, mesh data and splines on representative data. Keep editor-only dependencies away from the shipping player where possible.

## Risks / Trade-offs
Test slope picking, rotated views, camera occlusion, actor contact, route invalidation, recovery and browser performance. Preserve the active landscape and owner review gates. A rock shell suggests an inset room without a second walkable surface.

## Replacement trial
Compare an independently sampled highland surface with the coarse triangle surface in play. Use bounded interpolation, stitched to existing land outside the uplands. Preserve discrete simulation samples and river data to isolate surface quality. Reconsider the complete terrain stack after testing both in the same scene.

## Owner art direction
The first captures show busy saturated turf and repetitive rings around cone-like peaks. Compare softer painted grass, quieter stone and roof colors, broken ridge silhouettes and more local detail at paths and buildings, only in the trial. Preserve ordinary village art.

## Ground texture correction
Owner review found that the painted pass obscured too much detail. Preserve the actual meadow texture at every zoom. Control hue and saturation independently from the light and dark variation on grass. Compare the same player cameras against both prior passes.

## Cliff edges
Retain the original grass texture. On steep grades, reshape the ground mesh itself with a short shoulder above an exposed face. Use local slope and broken facets to reveal rock, keep flat crowns green and sample the same triangles when clicking. Compare with the untouched grid and with a freshly raised edge. No game files from the reference are needed.
