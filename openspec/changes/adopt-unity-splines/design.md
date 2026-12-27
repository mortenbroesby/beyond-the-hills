## Approach

Use Unity Splines cubic Bézier segments sampled outside the frame loop. Anchor both banks at row boundaries between wet and dry tile centres. Follow only reciprocal confirmed road edges, rounding two-way corners within a tile and retaining straight junctions, dead ends and crossing approaches. Supply bounded samples to the terrain shader, preserving its materials. Fit field rails to the terrain along each exposed edge and leave a post-only entrance for each connected patch.

## Constraints

Keep pathfinding and clearance authoritative in Town. Avoid scene objects per spline sample, map-sized high resolution textures and per-frame rebuilding. Verify actual render inputs and inspect player captures. No trial mode or parallel renderer.

## Adoption record for #301

Before this change four route lookups and a displaced fragment position drew square turns. The river drifted independently of water tiles. One straight board spanned each fence course. The production renderer now samples Unity Splines at world or mesh creation. A 3081 × 1 bank texture and 17 × 272 route atlas use 30,820 bytes of RGBA32 pixels per world before CPU copies. The old 209 × 209 channel UV array is gone. Rail courses reuse a shared four-segment mesh. Taps, walkability and bridge construction remain in the simulation.

Unity 6000.3.31f1 resolved registry package com.unity.splines 2.9.2 under the Unity Companion License for Unity-dependent projects, with Mathematics 1.3.3, Settings Manager 2.1.2 and existing IMGUI. No separate asset or seat was purchased. The fresh worktree's initial asset refresh took 56.35 seconds. The Mac proof build reported 228.1 MB. These are whole-project observations, not incremental package costs. Runtime CPU, mobile rendering and web download size were not benchmarked. To remove the dependency, revert the renderer, paired proofs and package manifest and lock together. No world data needs conversion.
