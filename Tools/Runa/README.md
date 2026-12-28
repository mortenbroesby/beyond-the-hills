# Editing playable Runa

The [lighter traveller](../../art/runa-study/Runa-low-rig.glb) is the game master. See [Runa in motion](../../art/runa-study/README.md) for the reference art, higher resolution model and source credits.

Use Node 22. From this directory run

```sh
npm ci --ignore-scripts
node check-study.mjs
npm run build
```

Commit the changed GLB and generated Runa.bytes, RunaColour.png and RunaRelief.png in Assets/Resources. Keep their metadata. The web preview and full Addressables textures share these PNGs.

## Editing the model

Import the lightweight GLB in a modeller. Preserve metres, the T-pose, node names, embedded maps and actions. Keep the model under 12,000 vertices. The player uses the resting Idle pose and twenty frames each of Walk and Run. Wave and the animated blink remain available in the source. Keep the skirt and mantle rigged. Review the [bake](bake.mjs) when changing limb lengths, bind axes, mesh names or shared materials.

Nine material tiles use the same padding and order as [the resident shader](../../Assets/World/Resources/Resident.shader) and [the gear renderer](../../Assets/World/TravellingGear.cs). The first holds the embroidered mantle. Equipment can substitute wool or leather. The renderer takes control of the arms for tools, fishing and loads.

Check the [Mac proof player](../../README.md#build-and-check) with the runa-stride, carry-fish, fishing-hands and troll-cave scenarios. Inspect the boots and shoulders in motion and compare tool handles with both hands. The illustrated dialogue portrait remains independent.

## Motion source

[source/AnimatedWoman.glb](source/AnimatedWoman.glb) is Quaternius’s [Animated Woman](https://poly.pizza/m/nIItLV9nxS), public domain under [CC0](https://creativecommons.org/publicdomain/zero/1.0/).
