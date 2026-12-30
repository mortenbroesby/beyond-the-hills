## Work
- [x] 1. Share the hall foundation and set the board height.
- [x] 2. Carry the walker across the raised threshold and check screen alignment.
- [x] 3. Inspect entry, return, rotation and windmill controls on phone and desktop layouts.

## Verification

Built ValleyBuild.ProofMac and ran chest-scale and rack-transfers at 390×844, 844×390 and 1280×720. All six passed. The hall proof compares the front corner of the raised boards with the top of the outdoor masonry within two pixels, checks an intermediate step, reaches the 0.24 tile landing and returns to lane height. The walker follows a short ramp across the three treads. Individual boots do not use inverse kinematics.

Reviewed the [transition](../../../captures/WalkingHud/Threshold.gif), [climb](../../../captures/WalkingHud/Climb.png), [landing](../../../captures/WalkingHud/Landing.png), side approach, storage and mill. Check perceived motion on a physical phone. Local WebGL playback was not tested.

## Larger village hall
- [ ] 4. Compare village pace on matched released builds. Record the decision separately from hall size.
- [ ] 5. Exercise the enlarged yard, floor, rotations, access, placement and recovery. Update affected layouts and tests.
- [ ] 6. Align the larger exterior and cutaway and verify the player journey on phone and desktop.
