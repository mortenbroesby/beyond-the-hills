## Hall firewood
- [x] 1. Check floor reservations, aisle, furnishing and recovery.
- [x] 2. Use stored fir, four posts, end-on stacking and a lined hearth with embers.
- [x] 3. Check transfers, turns, fireplace and path in player captures, replay and validation.
- [x] 4. Verify closed hall doors, explicit black transitions and safe indoor and outdoor threshold positions.

## Evidence · 1 January 2027

- The original floor failed the new corner reservation test. The updated 17×16 hall reserves 5×4 cells per rack and four at the hearth. `dotnet run --project Tests -c Release` passed including aisle, gate, chest, restore and replay checks.
- Mac Proof player, `-valleyScenario chest-scale`, `hall`, `homes` and `rack-transfers` passed at 390×844, 844×390 and 1280×720. Also passed `large-homes` in both phone orientations, plus `village-rooms`, `room-supplies`, `hearth` and `cabin-life` in portrait.
- [Door loop](../../../captures/HallFir/Crossing.gif) assembled from 14 scripted player frames with pauses at each end. The dock and lower-left stick fade with the whole screen. Scene swaps occur at black. Reduced motion skips the shade. Checked [outside](../../../captures/HallFir/Lane.jpg), [inside](../../../captures/HallFir/Resting.jpg), [reverse](../../../captures/HallFir/ClosedDoor.jpg), room turns and an oblique view. Indoor speed measured 1.852 tiles/s. Runa can reach the [chest](../../../captures/HallFir/BesideChest.jpg) and [hearth](../../../captures/HallFir/Hearth.jpg) then exit to the gate.
- Compared [empty](../../../captures/HallFir/EmptyRacks.jpg), [one log](../../../captures/HallFir/FirstLog.jpg), [full](../../../captures/HallFir/StockedHall.jpg) and [Village inspection](../../../captures/HallFir/Council.jpg). Checked 16 → 15 → 16, mesh identity, length 0.66 and axis toward the aisle.
- Strict OpenSpec and cumulative coverage checked against origin/main. No WebGL or physical phone run. Owner visual acceptance of the in-game result remains open.

## Floor refinement
- [x] 5. Warm the hall boards and compare matching daylight and night views in the packaged player.

Mac Proof player, 1 January 2027. The `chest-scale` scenario passed at 390×844, 844×390 and 1280×720. Inspected four bearings and a 32° turn. Compared [day before](../../../captures/HallFir/Council.jpg) and [day after](../../../captures/HallFloor/Council.png), [night before](../../../captures/HallFir/StockedHall.jpg) and [night after](../../../captures/HallFloor/StockedHall.png). Checked [close grain](../../../captures/HallFloor/Hearth.png) and the [portrait entry](../../../captures/HallFloor/Resting.png). Only the hall boards and their night tint changed. No physical phone or WebGL run.

## Fireplace and rack detailing
- [x] 6. Fit the oak sheets, retain stock and check empty, first and full views.
- [x] 7. Replace the hall flame plane with moving geometry, light and embers. Verify motion, cutaway and reduced motion.
- [x] 8. Check packaged views in both orientations, replay coverage and review.

1 January 2027, ValleyBuild.ProofMac via Tools/unity-batch.sh. Ran `-valleyScenario chest-scale` and `hall` at 390×844, 844×390 and 1280×720. Also passed `homes` and `hearth` in portrait and `rack-transfers` in landscape. Reviewed four bearings, oblique views, cutaway, motion and reduced motion. The scripted replay checks stock through 0, 1, 16, 15 and 16 and verifies the wood stays within the rack. See [portrait](../../../captures/HallHearth/Portrait.png), [24 frames at 20 fps](../../../captures/HallHearth/Fire.gif), [empty](../../../captures/HallHearth/EmptyRacks.png), [first log](../../../captures/HallHearth/FirstLog.png) and [full](../../../captures/HallHearth/StockedHall.png). No WebGL or physical phone run. Check the glow on a phone at the next playtest.
