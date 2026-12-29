# Runa in motion

The [expression study](Runa-expressions.png) guides the face sculpt. Use the relaxed left portrait for everyday play and the closed smile in the middle for happy moments. The toothy option stays in the study.

Follow the [three-pass character workflow](../village-cast/README.md#review-every-character) from T-pose drawings through in-game review.

The [lighter model](Runa-low-rig.glb) is the approved source for [playable Runa](../../Tools/Runa/README.md). The detailed model and drawings stay outside the game.

## Return to the drawing

Compare the [front and profile T-pose](Runa-reference.png) and [portrait](Runa-portrait.png). The model has a quieter closed-mouth expression. The original smiling portrait is retained for comparison. These are AI-generated drawing references made for this study from the existing character direction. Both arms extend sideways in the profile too, so one hand faces the viewer.

Import either binary glTF into Blender. Select the armature and choose Rest Position in Armature Data Properties to compare the silhouette with the drawing. Switch back to Pose Position to play the imported actions. The GLBs are the editable masters. Keep a copy before making changes and export with skinning, morph targets, animations and textures.

| Model | Stored vertices | Triangles |
| --- | ---: | ---: |
| [Detailed](Runa-rig.glb) | 33,740 | 62,403 |
| [Lighter](Runa-low-rig.glb) | 11,403 | 19,668 |

Both contain color and normal maps, soft baked contact shading and light fabric wear. Check the embroidered borders in profile and the shoulder underneath the lifted arm. The braid and cloth use bones. They have no collision solver. The eyes use painted detail, local gloss and a blink shape. There is no gaze or speech rig.

## Motion source and adjustments

The motion source is the [local copy](../../Tools/Runa/source/AnimatedWoman.glb) of Quaternius’s [Animated Woman](https://poly.pizza/m/nIItLV9nxS), [CC0](https://creativecommons.org/publicdomain/zero/1.0/). The study uses its own skeleton. The clips sample the source arm directions, head and torso motion, with adjusted timing and clearances for the new proportions. Walk and Run transfer thigh and shin directions at the target limb lengths and use the source foot pitch. Opposite strides are paired half a cycle apart to smooth the loop. The pelvis follows the boots in stance and a continuous arc in flight. Run adds forward torso lean and pairs the arm motion half a stride apart to balance both hand arcs. Both clips play in place. The braid, mantle, hem, fingers and blink have local animation.

- **Idle** lasts 4.2 seconds. Check the relaxed fingers and both soles.
- **Walk** lasts 1.12 seconds. Check alternating support and the opposing arm swing.
- **Run** lasts 0.78 seconds. Look at the index fingertip as the hand curls and the skirt above the raised knee.
- **Wave** lasts 2.08 seconds. Play it once to see the open palm. Each wrist has independent Index, Middle, Ring, Little and Thumb chains with a second bend named Tip, suffixed L or R.

From the repository root run `cd Tools/Runa && npm ci && node check-study.mjs` to check the stored geometry, binding and motion. The test stubs image decoding. Review the materials in a viewer as well. Game-camera readability, collisions throughout gameplay and performance on physical phones remain untested.
