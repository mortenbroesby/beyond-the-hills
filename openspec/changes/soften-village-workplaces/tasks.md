## Workplace study
- [x] 1. Capture current models at walking and village scale in a repeatable Mac scene.
- [x] 2. Shape the oven and school roof and refine agricultural fittings without new gameplay assets.
- [x] 3. Compare four bearings and both orientations and verify working parts.
- [ ] 4. Owner review and physical phone acceptance.
- [x] 5. Raise eaves and ridges, articulate the longhouse centre and verify housing, docks, study and bread work at both scales.

## Evidence

[Matched player captures](../../../captures/Workplaces/README.md) include a new 09:00 fixture for the four workplaces. Compare the longhouse against the door heights. Its ridge is now 2.49 units high on the original plot. The loft stays tallest. The saw shed still exposes the feed rollers. The tower reuses the loft’s pitched tile geometry.

Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `ValleyBuild.Mac`, then `-valleyScenario` at 390×844 and 844×390 on b528069. All 12 runs passed. `workplaces`, `homes`, `large-homes` and `architecture` cover four bearings, delivery construction, save, entry and stock. `rivercraft` covers the occupied school and learning after restore. `bread-shift` follows a full shift, including shelf counts, oven fire and smoke with reduced motion. WebGL and physical phones remain unverified.
- [x] 6. Lower only the longhouse from the tall study and compare the same camera and housing checks.

The same build passed `grove`, `trade-shift` and `haul-staff` in both orientations. Following owner review of [the tall version](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Workplaces/Before/Tall.png), lowered only the longhouse from 2.92 to 2.49 and the cross gable pitch from 49° to 45°. Rebuilt and repeated `large-homes` and `architecture` in both orientations. All four passed with the [lower roof](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Workplaces/Longhouse0.png).
- [x] 7. Restore the selected school and bakery, lengthen the bakery sides, and check study and bread gameplay alongside the retained windmill.

Mac player passed workplaces, rivercraft and bread-shift in portrait and landscape. The bakery now measures 2.10 by 1.72 with its original oven and the school has its stepped tower again.
- [x] 8. Restore all non-farm models to 54a21ef and keep earlier studies as historical comparisons.
