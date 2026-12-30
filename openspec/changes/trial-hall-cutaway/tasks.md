## 1. One building by default
- [x] 1.1 Ground the hall in the valley with detailed materials and a working interior.
- [x] 1.2 Verify storage, turning, exit and ordinary rooms in packaged play.
- [x] 1.3 Compare phone and desktop views and report limitations for review.
- [x] 1.4 Replace the shared wall shell and table with hall-specific architecture and inspect the resulting composition.
- [x] 1.5 Verify direct inward and outward walking, passing by and continued control.

## Player review

Unity 6000.3.31f1, ValleyBuild.ProofMac, -valleyScenario chest-scale at 390×844, 844×390 and 1280×720 passed on dafc810b. Verified the village inspector, four turns with lid picking, an intermediate bearing, Back, passing the gate, walking in, stepping inside and walking out after a half turn. The same layouts passed storage-ui before the direct steering change on 4845649b. [Captured views](../../../art-direction.md#building-interiors) include the previous room and the new approach.

The test supplies steering vectors. It does not replay a physical finger. The view switches at the threshold. Terrain outside is sampled on entry, rotation, resize and day/night changes. Outside actors are hidden in that image. No new indoor jobs. WebGL performance, physical touch and the owner's decision about wider use remain open.

## 2. Shared log racks
- [x] 2.1 Verify the shared exchange, restricted access and clear aisle.
- [x] 2.2 Fit and connect both racks to existing hall stock and resident controls.
- [x] 2.3 Review packaged empty and stocked views, turning and exchanges at phone and desktop sizes.

Packaged Mac at d4325240 passed -valleyScenario chest-scale at 390×844, 844×390 and 1280×720. The test emptied the shared supply, supplied sixteen logs from outside, selected the left rack and took one, selected the right and returned it. Four bearings retained lid access and the resident walked through the entrance in both directions. Portrait stick stayed above the control row on drag and release, landscape at the bottom left, desktop used the centred bar. See [rack views](../../../art-direction.md#building-interiors). The stacks show at most eight logs per side. WebGL and physical touch remain untested. The later yard and sauna integrations were checked by diff and CI.

## 3. Turn the log racks
- [x] 3.1 Rotate both stacks and move their reserved cells. Verify the freed floor and clear doorway.
- [x] 3.2 Review empty, stocked and turned player views and verify selection and transfers.

Unity ProofMac at 22ffa399 passed -valleyScenario chest-scale at 390×844, 844×390 and 1280×720. Reviewed empty racks, exposed ends with one log taken and both full stacks after turning. Both racks selected, the six lids remained accessible through four turns, and the walk in and out passed. See [current views](../../../art-direction.md#building-interiors). The integrated river opening is covered separately. Physical phone and WebGL untested.

## 4. Preserve walking zoom
- [x] 4.1 Keep the walking view anchored across the threshold and share player zoom input.
- [x] 4.2 Check apparent scale, movement, zoom, exit and the inspector at phone and desktop sizes.

ProofMac chest-scale at 102a0065 passed 390×844, 844×390 and 1280×720. The scripted gate checks the projected feet within two pixels on entry, compares the resident scale with outdoor personal zoom, doubles the visible span indoors and checks the exit value. Four inspector turns, lid picking, both racks and walking also passed. See [threshold captures](../../../art-direction.md#building-interiors). The zoom command was exercised programmatically, without hardware pinch, wheel or WebGL testing. The room switch is immediate and the backdrop remains sampled. The paired views follow the resident, so the far wall can fall outside the screen at close zoom. Later unrelated main integrations were reviewed separately.

## 5. Restore chest proportions
- [x] 5.1 Enlarge hall chests and align picking without changing inventory or layout.
- [x] 5.2 Verify room geometry, lid hits, walking and storage in the packaged player.

ProofMac chest-scale at 4c256944 passed at 390×844, 844×390 and 1280×720. Each layout checked three lid points on each of six chests at four bearings, plus walking, camera continuity and storage. Compared [before](../../../captures/HallCutaway/ThresholdInside.png), [after](../../../captures/HallCutaway/ChestScale.png) and [overview](../../../captures/HallCutaway/ChestOverview.png). Width is now 1.04 × 0.49 / 0.84 or 61% of an outdoor cache at matched zoom. No capacity or floor changes. No physical touch or WebGL test.
