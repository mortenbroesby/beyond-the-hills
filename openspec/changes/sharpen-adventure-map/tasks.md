## Order

- [x] 1. Capture the 6bb093b9 baseline in three layouts.
- [x] 2. Draw a higher resolution chart with a bounded revision cache.
- [x] 3. Compare packaged maps and verify scouting, crossings and personal control anchors.
- [x] 4. Verify the owner-requested isometric view at four bearings and the separate dungeon action.
- [x] 5. Check the return notice against the map header on desktop, short landscape and portrait.
- [x] 6. Check a near-square and a compact window during a return.

## Results

The 6bb093b9 rivercraft Atlas capture stretched a 69×69 texture over 406×235 desktop pixels. On Unity 6000.3.31f1 the shipped change uses a 71×71 data grid including a sampling margin and an isometric render target of 656×384 or 984×576. The camera axes project all overlays. The compass tracks north. The gold frontier bounds surveyed ground. The mist pattern is independent of undiscovered terrain.

On Intel Mac, built ValleyBuild.ProofMac and ran the following with `-valleyScenario`. The first full run included a0e5b8d9. After integrating 8a0b3de5 and adjusting compact notices, reran crossing at all five sizes, rivercraft on desktop, firsttrip on short landscape, dock and map-dungeon on portrait.

- 1280×720, 390×844, 844×390 — rivercraft, crossing, map-dungeon and dock passed. Reviewed Atlas, DungeonMap and Notes. The map opens from Village → More → Explore and trade → Adventure map. Dungeon entry, recovery and retreat passed. The wide map is anchored to the left, the phone panel is centred at the bottom. Enter dungeon has its own row. The Village map has no personal joystick. In the fresh River Meadow personal route, Solo and Founded Rest, Drag and Release showed the base at lower left beside the dock, with only the thumb moving in the mobile layouts.
- 1366×1152 and 520×560 — crossing Notes showed the message beside the chart or in the reward area. Destination, cost, study and close remained visible. Desktop firsttrip and ambition also passed.
- A local probe on the isometric trial selected all three leads at each bearing on both phone layouts, checked the 46-unit targets against each other and dungeon entry, verified no departure or bread spend and captured the travelling hero. Removed the probe before the full run.
- In the 1280×720 crossing trial, four redraws took 2–15 ms of CPU time to prepare and submit, compared with 289–899 ms for the discarded CPU raster. This is diagnostic evidence on a busy machine, excluding GPU completion. The temporary timing code was removed.

No physical touch device, live window rotation or full GPU benchmark. Revisit fractional scaling if a device shows aliasing.

## Illustrated map panels

- [x] 7. Match the bound books on the local chart with numbered destinations and explicit actions.
- [x] 8. Share the presentation on the adventure chart while retaining scout, bridge and dungeon routes.
- [x] 9. Inspect player captures and test travel, viewing, notices and controls in responsive layouts.

Unity 6000.3.31f1 ValleyBuild.ProofMac on base 284518e6. Ran meadow-map and crossing at 390×844, 844×390 and 1280×720. The centered local key adapts to known places. SoloMap, VillageMap and AdventureFromVillage show personal and village choices. Back, walking to the inn, viewing it, role change and save restore passed. The adventure panel stays at the lower edge with the notice above or alongside it. At 540×600 the notice fits on the parchment. Bridge planning, sending a hero and the return to research passed. Portrait map-dungeon and dock passed, including lower-left joystick rest, drag and release before and after founding. Native Mac windows only. Physical touch and WebGL remain unverified. Strict OpenSpec and coverage checked.

- [ ] 10. Guard the full adventure frame against background input.
