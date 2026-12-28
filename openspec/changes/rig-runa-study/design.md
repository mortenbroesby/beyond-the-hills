## Context

The playable model in Tools/Runa is baked for Unity, including sampled work and cloth. This study needs an editable bind pose and a comparison across mesh densities. Its models live in art/runa-study outside Assets.

## Decisions

Keep the two original reference images with self-contained binary glTF files. The bind pose preserves level arms. Use bone animation, weighted joints, opposing limbs and secondary motion in the braid and clothing. Both variants share pose timing. Keep color and tangent-space normal textures embedded. Use the existing Three.js dependency under Tools/Runa for an offline motion check.

## Risks and boundaries

Inspect the side view and moving shoulders because the braid and red mantle overlap. Check the support foot in consecutive samples. The smaller model targets the current 12,000 vertex ceiling before Unity baking. No player replacement, new character identity approval, retargeting of work actions or deployment is included.

## Motion source amendment

The owner requested reuse of existing animation. Retarget Idle, Walk, Run and Wave from the CC0 Quaternius character already in Tools/Runa. Keep the study skeleton fitted to its own proportions. Transfer motion in the source joint frames and tune the stride, hand clearance and secondary motion for this outfit. Record the source and verify the exported clips. Wave is a one-shot gesture.

## Clothing amendment

Use restrained baked contact shading at layered garments and subtle wear at exposed seams, cuffs, hems and leather. Keep lighting direction independent of the baked color. Retain the gold diamonds and seams in the fabric maps. Both densities should read as the same outfit.

## Hand review

Shape the thumb web, knuckle arc and fingertips in the bind pose. Use individual finger joints so the hands relax during idle, curl on a run and open for a wave.

Fit ankle paths to the sole geometry. Shift the pelvis over support, counter-rotate the chest and lean into the run while keeping the gaze up. Inspect the result across each cycle.

For Walk and Run transfer the source joint directions at the target limb lengths, preserving source knee motion and timing. Adjust bind axes and boot contact rather than authoring new step paths.

Balance the source upper and lower arm vectors half a cycle apart for Run. Preserve the wrist angle and leave the one-handed greeting alone.
