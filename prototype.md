# Beyond the Hills · Session 01 · Follow a log

Can a player tell what a worker is doing from across the valley, then zoom in and enjoy the same scene up close? Build one runnable desktop scene to answer that before tackling the [30-minute sandbox](game-design.md).

## Build the smallest living scene

1. Test Godot 4 with C# and a fixed orthographic camera if available. Treat the engine and hybrid 2.5D rendering as candidates. Document the version, prerequisites and launch command. Target Windows and macOS and identify which platforms actually ran.
2. Stage a sloping meadow with trees, moving river water, a woodcutter’s hut and a riverside sawmill. Give the dirt path one bend past a tree. Use the warm roofs, green clearings and legible silhouettes in [the settlement reference](art/references/settlement.png). Use the [close-up](art/references/close-up.png) for mood only.
3. Animate one worker picking up a log, walking the route, unloading at the sawmill and returning empty. Repeat with a fresh log. Use simple waypoints and a scripted loop. Defer production, pathfinding, construction, heroes and combat.
4. Support mouse drag to pan and wheel to zoom smoothly. Keep one set of assets, the same viewing angle and continuous worker motion. Include a reset control for repeatable captures.

## Asset workflow

The owner directs the art and reviews results. Use original generated or procedural assets with recorded sources. Keep generation and import reproducible from saved inputs. Prove this by regenerating one tree variant and placing it without manual masking, alignment or frame editing. Mark placeholders clearly. A flat concept image cannot demonstrate layered movement or depth.

## Acceptance checks

- Watch three full trips. Every log leaves the source, stays attached through the turn and appears at the destination exactly once. The empty return is visibly different.
- Sweep from settlement to neighbourhood zoom during a delivery. Check feet, cargo, tree overlap, roof edges and riverbanks for sliding, flicker or incorrect depth. Select the moving worker at all three scales.
- Capture near, middle and far views and one short clip of a delivery. Record hardware, resolution and measured frame times during zoom. List untested checks explicitly.
- Have a viewer identify the cargo and destination without labels. If the route is unclear, change the composition or silhouette before adding interface hints.

## Decision after review

Report whether to keep or change the approach. If sprites clip on slopes, test a simple mesh on the same bend. If carrying animations need hand correction, test a reusable rig with an attached log. Compare effort and visual quality before producing more assets.
