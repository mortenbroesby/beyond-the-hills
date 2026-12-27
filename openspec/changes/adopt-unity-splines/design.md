## Approach

Use Unity Splines cubic Bézier segments sampled outside the frame loop. Anchor both banks at row boundaries between wet and dry tile centres. Follow only reciprocal confirmed road edges, rounding two-way corners within a tile and retaining straight junctions, dead ends and crossing approaches. Supply bounded samples to the terrain shader, preserving its materials. Fit field rails to the terrain along each exposed edge and leave a post-only entrance for each connected patch.

## Constraints

Keep pathfinding and clearance authoritative in Town. Avoid scene objects per spline sample, map-sized high resolution textures and per-frame rebuilding. Verify actual render inputs and inspect player captures. No trial mode or parallel renderer.
