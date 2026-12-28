## 1. Preserve and animate the study

- [x] 1.1 Store the T-pose sheet and face reference with the study. Link them from the art guide.
- [x] 1.2 Bind the detailed and lighter mesh to a skeleton with idle and walk loops. Keep playable assets unchanged.
- [x] 1.3 Check embedded maps, skin weights, poses, stride, contacts, accessory motion and loop closure. Inspect animated front, profile and back views and record limitations.
- [x] 1.4 Owner reviewed the study in motion before deciding whether to commission game integration.
- [x] 1.5 Retarget and check Idle, Walk, Run and Wave from the existing CC0 source. Document the adjustments.
- [x] 1.6 Inspect baked contact shading and light clothing wear on both meshes.
- [x] 1.7 Review articulated hands from the palm, back and side in T-pose and motion.
- [x] 1.8 Check the fit of cuffs, shoulders and skirt in the bind pose and in motion on both meshes.

- [x] 1.9 Inspect both gaits and verify weight shift, forward lean, contact and flight.
## Verification

- Ran `node Tools/Runa/check-study.mjs` on both GLBs. See [measurements and review steps](../../../art/runa-study/README.md).
- Khronos glTF Validator reported zero errors and warnings on each model. Inspected browser renders of both meshes in bind pose and sampled motion, including palm, back, edge, relaxed fingers, bent running fingers and greeting. Checked the viewer with a 390 × 844 touch viewport.
- Sampled poses do not prove clearance at every frame. Owner review of the hand shape and wardrobe in motion is pending. No runtime or physical device test.
- Rechecked the retargeted gaits on both meshes with 32 samples per cycle. Walk shifts across the centre line with heel and toe roll. Run alternates stance and flight with the throat more than 5 cm ahead of the waist. Inspected full-speed browser playback and sampled front and profile frames.

## 2. Running symmetry, clothing and expression

- [x] 2.1 Compare the profile arcs and wrist rotations across a full run and inspect both sides.
- [x] 2.2 Check the trim from behind and in profile across the walk cycle.
- [x] 2.3 Inspect the quieter expression in frontal and oblique views on both meshes.

Across 64 samples, the running hand arcs in profile changed from roughly 103° and 40° to 71° and 70°. Inspected the sleeve and embroidered trim in side and rear views at opposing walk poses on both meshes. Checked the closed lips from the front and at an angle. Retained the original portrait.

The owner approved replacing playable Runa with this model after #400. See [the implementation](../adopt-playable-traveller/tasks.md).
