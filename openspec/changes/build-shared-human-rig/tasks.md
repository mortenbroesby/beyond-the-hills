- [x] 1. Verify model rights, inspect skeletons and trace existing character paths.
- [x] 2. Author the shared motion and check both leg chains, support and loop closure on all three.
- [x] 3. Fit three clothed identities, inspect mantle coverage, face detail and motion at multiple distances.
- [x] 4. Record limitations, run strict validation and coverage, present for owner review and hold the merge.

- [x] 5. Check staggered blinks and changing expression on all three head fits.

## 27 December study

[Reproduce the controls and images](../../../Tools/Humans/README.md). Read the included Standard license and the MakeHuman core CC0 grant. Used the previously extracted, checked Legacy outfit inputs. The standalone ZIP extractor is adapted from that extraction and has not been rerun on a fresh download. Regenerated the three head meshes byte-identically.

Checked 120 subdivisions plus the endpoint with node check.mjs. Largest ankle error was 0.00000076 model units, maximum closure error below 0.00000001, and maximum joint travel per subdivision 0.02648 or less. Planted ankle travel matched the implied root speed within 0.00001 on both sides. The same joint names work directly with the male and female bind lengths.

Reviewed front, profile, back, faces, elevated view and sampled frames of the 60-frame silent walk. Widened the mantle at the shoulders, cleared the backswing using the actual elbow position and replaced the segmented braid. Look for overlap at the bracer, collar and hairline during further work. Checked independent blinks around frames 12, 32 and 53 of the close expression loop and softened the smile after the first render. Each face has 230 vertices affected by blink and 710 by smile. The close loop holds the body pose fixed. Both 60-frame videos decoded successfully. Weight transfer and the cape are easiest to judge in motion. This does not establish collision-free sleeves, actual boot contact, tool grip or Unity cost. Current assets, package settings, saves and builds are unchanged.

Owner review pending. No merge or production rollout authorized.
