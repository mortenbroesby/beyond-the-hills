# Editing Runa

For a colour change, edit the seven hex swatches in [wardrobe.json](wardrobe.json). Use Node 22 and uv. From the repository root run

```sh
cd Tools/Runa
npm ci --ignore-scripts
npm run dress
```

This rebuilds [Runa.glb](Runa.glb), including the colour and normal maps, then writes the game mesh and both atlases in `Assets/Resources`. Open the GLB in a glTF viewer to inspect Idle and Walk. Commit the recipe, GLB and generated game files together. Keep the Unity metadata.

| To change | Edit |
| --- | --- |
| Hair, cape, edging, bodice, skirt, leggings or boots | [wardrobe.json](wardrobe.json) |
| Cloak cut, fastening, braid length or plait | [fitted.mjs](source/fitted.mjs), especially `cape` and the beads under Braid |
| UV layout and cuffs | [fabric.mjs](source/fabric.mjs) |
| Pinned shoulders, cloth constraints and clearance | [drape.mjs](source/drape.mjs) |
| Weave, skin boundaries and pattern | [fittedTex.py](source/fittedTex.py) |

## Editing the model directly

Save a copy before importing the GLB into a modeller. Preserve the skinned Mantle, Braid, bone names, scale, material names, embedded PNGs, UVs and clips ending in `|Idle` and `|Walk`. Replace Runa.glb and run **npm run build** to use that file directly. Running **npm run dress** regenerates it from the recipe and overwrites manual edits. A modeller that renames nodes or changes the bind axes can require adjustments to [bake.mjs](bake.mjs).

The player samples idle and twenty walk poses with baked cloth. The game positions her arms for carrying and tools. Keep the model below 12,000 baked vertices. Check the [Mac player](../../README.md#build-and-check) for the front view, all four RunaTurn images, grip and cloak settling. The lantern scenario shows the portrait in dialogue.

## Source

[source/AnimatedWoman.glb](source/AnimatedWoman.glb) is Quaternius’s [Animated Woman](https://poly.pizza/m/nIItLV9nxS), public domain under [CC0](https://creativecommons.org/publicdomain/zero/1.0/). The wardrobe, braid, brooch, cloth motion and surface maps are local adaptations.
