- [x] 1. Check terrain ownership, bridge assumptions, Unity alternatives and existing scenarios.
- [x] 2. Integrate and test meanders, variable crossings, river motion and affected fixtures.
- [x] 3. Shape a continuous mountain with reusable crags, weathering and a changing cabin bank.
- [x] 4. Implement town-local grading, preview, construction, movement, picking, recovery and protection tests.
- [x] 5. Exercise the packaged game at phone and desktop sizes and compare before and after.
- [x] 6. Record evidence, playable access and remaining owner acceptance.
- [x] 7. Fit the baker’s cave into the terraced slope and inspect the oven, interaction and silhouette.
- [x] 8. Verify abrupt terrain, gap filling, routing, road safety, input and reload.

## Verification

The previous [hill pass trial](../carve-hill-baker-pass/tasks.md) shipped in #425. Valley 447 contained that baseline. Compare that build’s MorningPass, Trade and Turf with the same shots in the new hill-pass journey. The approved second study sets the target for the lower steps, separate rock seams and open grass. The waterfall feeds a local pool. The river uses its own continuous channel.

[Unity Terrain Tools](https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.terrain-tools.html) and [delayed heightmap edits](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/TerrainData.SetHeightsDelayLOD.html) would require coordinating another terrain representation with the streamer. [Mesh vertex updates](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Mesh.SetVertices.html) keep the existing ground, custom shaders, camera sampling and headless simulation. No extra asset packages.

- Run `dotnet run --project Tests -c Release`. Targeted switches `--earth`, `--reach` and `--hill` cover both difficulties. Check isolated edits, preview and cancel, signed elevations, a detour around a three-level edge, protecting the ramp, road refusal, unchanged mineral seams, filling, duplicates, building placement and reload. The two vertices behind the cabin drop from 7 to 4, return to 7 on cancel and stay at 4 after completion. The five wet cells at row 6 open only after completion. The forecast matches the two actual route legs.
- In [Mac Proof](../../../README.md#build-and-check) run `-valleyScenario shape`. It seeds a directed village with spare planks, builds a bridge and starts a fresh settlement to exercise the book, brush sizes, ground taps, deliberate grading before a cottage, reload, four bearings, the ledge approach and filling. BridgeSite, Crossing, Slope, Level, Ledge and Filled are inspection points.
- The `hill-pass` proof checks the oven and home at conversation distance, plus four bearings. Compare the baker's handoff, oven and chimney against the earlier boxy entrance. An earlier render had a raised pool, striping on turf and a detached end face. Check these at both village and resident scale.
- The terrain tools are immediate and free while the player directs planning. Drops over two grades force detours. The local safety check may refuse a cut if a usable detour is too far outside the brush. Tune this, bridge cost and the footprint of the protected landmarks after owner play.

Owner acceptance of the rendered terraces, phone performance, natural discovery and balance remains open. Phone dimensions in Mac Proof exercise the layout with synthetic input. They cannot establish physical-device touch feel.

The full Release suite passed, including 32 residents, district power, regional deliveries and 15 of 15 fed on day 13 in both entrusted first-hour runs. Mac Proof passed shape and hill-pass at 390×844, 844×390 and 1280×720. The owner can compare the in-game views with the selected study on the temporary Cloudflare page. The ordinary web player follows the repository release queue.

PR #430 review caught the second half of an active step. The regression failed before the fix. On both difficulties the same brush now refuses the ledge after the midpoint and accepts it after arrival. Rechecked with the targeted earth suite.

## Follow-up after phone comparison
- [x] Model the recessed channel and fit the waterline to the existing bank samples.
- [x] Keep broad grassy steps and continuous access on mixed cliff and ramp corners.
- [x] Compare packaged views, exercise bridge and landscape edits, and recheck recovery.
- [x] Check water contact at the fishing wake, mill and timber supports.

The first river height assertion failed on the flat player. The integrated Mac proof now measures water below the landing at (12,6), piers below the water, wheel depth on both banks in four rotations and a level tread across the shelf. The wider wheel check uses two straight rows, since the old fixture at row 4 is a bend in the new valley. The `reeling` proof checks the cast at the waterline. Rechecked `shape` and `hill-pass` on desktop, portrait and landscape, plus portrait `recovery` and `reeling`, desktop `splines` and the full Release simulation suite after integrating the ledger. Inspect Crossing, Filled and Shelf17 through Shelf19 for depth, angles and visibility. Follow-up review identified a sawtooth along the diagonal bank, so triangulate along the bend and recheck the same crossing. The visual decision and physical phone feel stay with the owner.

## Half-height levels
- [x] Verify a two-level ledge, a walkable half step and detours with safety and recovery.
- [x] Integrate natural benches, picking, shelf geometry and height previews.
- [x] Review the same player views as Valley 449, the pass and cabin, controls and packaged checks.
- [x] Check that the map preserves signed elevation after a cut below the meadow.

Verified with the Release simulation suite including targeted --earth and --hill checks on both difficulties. The packaged Mac shape proof measures single steps, sharp edges, signed chart samples and a completed cottage restored on a raised yard. Compare Yard and TerraceHome after raising a 5×5 patch and its central 3×3 with the direct Ledge and Slope views. Reviewed shape and hill-pass at 1280×720, 390×844 and 844×390 against the previous terrain and checked joystick rest, drag and release in both phone orientations. Passed targets on desktop and portrait, splines on desktop, recovery and reeling in portrait. Owner visual acceptance and physical phone feel remain open.

## Slope construction
- [x] Verify excavation, opt-in foundation eligibility, travel, clearing and recovery.
- [x] Inspect preview and built supports at player scale with normal controls and verify cancellation.

Passed dotnet run --project Tests -c Release with --earth and the full suite. Normal and Easy cover all four cottage orientations, gate access, stale orders, clearing, checkpoint validation and cancellation. The packaged ProofMac shape scenario passed at 1280×720, 390×844 and 844×390. Inspect Slope, Level, Piers, RaisedHome, RaisedSide and RecoveredSlope. Side review caught the offset turf cottage sill. Aligned the piers under both walls and verified bounds, reload and dismantling. Passed desktop hill-pass and both phone sizes for dock and clear-site. Reviewed rest, drag and release with anchored controls. Physical device feel and owner art acceptance remain open.

Review follow-up moved the high point off the cottage anchor and aligned plume and power lead origins with the floor. Rebuilt ProofMac and passed shape at all three sizes plus desktop hill-pass, power-poles and power-view. The checks exercise raised building alignment and the power network separately.

## River and meadow reset

The preceding sections record earlier trials. The owner has retired the mountain pass, baker and editable elevation.
- [x] Restore the earlier meadow and ordinary interactions, preserving later unrelated interface work.
- [x] Rebuild and verify curved channel, bed, flow, fishing contact and crossing rules.
- [x] Inspect packaged views and verify controls, simulation and checkpoint recovery.

The Release Tests executable passed both --reach and the full suite. ProofMac passed river, splines, reeling, firsttrip, bridgegain, recovery, ledger, quick-village and meadow at 1280×720. River, dock, quick-village, reeling and recovery passed at 390×844 and 844×390. Reviewed the starts, banks, pool, completed span, ledger, fishing and dock at rest, drag and release. Survey shots reveal fog for inspection. Flow is confined to the channel and resets on load. Owner visual acceptance and physical phone testing remain open.

## Meadow confluence
- [x] Define smooth reaches and verify water, movement, bank use and conservation.
- [x] Render both beds and currents together and inspect the fork in the packaged game.
- [x] Check both starts, crossing, fishing, controls and same-build recovery.

Release Tests and --reach passed. The focused run covers both starts and difficulties, source delay, total volume, downstream arrival, branch bank access, a route around the spring and crossing recovery. ProofMac passed river, splines, reeling, firsttrip, bridgegain, recovery, quick-village and meadow at 1280×720. River, dock, quick-village, reeling and recovery passed at 390×844 and 844×390. Reviewed Reach, Runa, Crossing, Pool and Course against the earlier bend and the Tunaån reference. The latter two reveal fog. Portrait requires panning upstream. Dock captures Solo and Founded at Rest, Drag and Release show the lower-left base stays anchored in both orientations. Owner art review and real-device performance remain open.
