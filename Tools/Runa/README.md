# Editing Runa and the fitted villagers

Follow the [three-pass character workflow](../../art/village-cast/README.md#review-every-character) from T-pose drawings through in-game review.

The [lighter traveller](../../art/runa-study/Runa-low-rig.glb) is the game master. See [Runa in motion](../../art/runa-study/README.md) for the reference art, higher resolution model and source credits.

Use Node 22. From this directory run

```sh
npm ci --ignore-scripts
node check-study.mjs
node check-cast.mjs
npm run build
```

Commit the changed GLB and generated Runa.bytes, Marta.bytes, Erik.bytes, Liv.bytes, Nils.bytes, Signe.bytes, Ida.bytes, Oskar.bytes, Freja.bytes, Astrid.bytes, Ingrid.bytes, Leif.bytes, Merchant.bytes, Alva.bytes, Tor.bytes, Birk.bytes, Rune.bytes, Solveig.bytes, Surveyor.bytes, VillageMotion.bytes, RunaColour.png and RunaRelief.png in Assets/Resources. Keep their metadata. The web preview and full Addressables textures share these PNGs.

## Fitted villagers

[The cast](../../art/village-cast/README.md) shares 32 samples each of Idle, Walk and Run. [The importer](cast.mjs) reflects the artwork into Unity coordinates, scales the boots-to-crown height to the village, and stores each T-pose with two joint influences per vertex. VillageMotion holds only the common hierarchy, root positions and local rotations. Keep the order of the wrist and finger chains in sync with [the work poses](../../Assets/World/VillageMotion.cs).

The first nine atlas tiles belong to Runa. Marta, Erik, Liv, Nils, Signe, Ida, Oskar, Freja, Astrid, Ingrid, Leif, Merchant, Alva, Tor, Birk, Rune, Solveig and Surveyor occupy tiles 9 through 26 in order. The atlas is four columns by seven rows of padded 528-pixel tiles. Keep the grid in Resident.shader aligned with cast.mjs. Four columns fit all 27 tiles within Unity’s 4096 pixel limit. The **population** proof checks the GPU walker against the interior mesh and captures walking, turning, carrying and hammering. Inspect both hands and the shoulder seams after rebaking.

## Editing Runa

Import the lightweight GLB in a modeller. Preserve metres, the T-pose, node names, embedded maps and actions. Keep the model under 12,000 vertices. The player uses the resting Idle pose and twenty frames each of Walk and Run. Wave and the animated blink remain available in the source. Keep the skirt and mantle rigged. Review the [bake](bake.mjs) when changing limb lengths, bind axes, mesh names or shared materials.

Nine material tiles use the same padding and order as [the resident shader](../../Assets/World/Resources/Resident.shader) and [the gear renderer](../../Assets/World/TravellingGear.cs). The first holds the embroidered mantle. Equipment can substitute wool or leather. The renderer takes control of the arms for tools, fishing and loads.

Check the [Mac proof player](../../README.md#build-and-check) with the runa-stride, carry-fish, fishing-hands and gem-mine scenarios. Inspect the boots and shoulders in motion and compare tool handles with both hands. The illustrated dialogue portrait remains independent.

The bake shapes a relaxed face before sampling all three actions. After the frames it writes a count and sparse vertex offsets for the closed smile. The player blends the lip corners, cheeks and lower lids on the posed mesh when Runa catches or carries fish or joins a celebration. It adjusts the arm rotations only in Runa’s Run. The shared cast keeps the original motion. To compare the same stride from another side, set `VALLEY_STRIDE_VIEW` in degrees when launching the proof player with `-valleyScenario runa-stride`. Use 0 and 180 for the two profiles, 90 and 270 for front and rear, and 45-degree offsets for the turns between them. Check that the forward wrist rises above the elbow without cutting through the chest.

## Motion source

[source/AnimatedWoman.glb](source/AnimatedWoman.glb) is Quaternius’s [Animated Woman](https://poly.pizza/m/nIItLV9nxS), public domain under [CC0](https://creativecommons.org/publicdomain/zero/1.0/).
