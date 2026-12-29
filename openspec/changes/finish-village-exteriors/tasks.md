## Order
- [x] 1. Inventory the catalogue and inspect existing player models.
- [x] 1a. Diagnose and restore the failing baseline construction check without changing gameplay.
- [x] 2. Refine exposed timber, roofs and individual exterior fittings.
- [x] 3. Inspect the catalogue again and check construction, machinery, bearings and recovery.
- [ ] 4. Owner visual acceptance.

## Evidence

- Compared front and rear Mac player views at 900×600 on one plot for all 21 permanent kinds using a temporary local camera sequence. Removed it before standard checks. The catalogue isolates structure meshes. Active equipment, stock, inhabitants and the quarry pit need the gameplay checks below.
- Hall, turf cottage, family cottage, longhouse and loft house received shaped timber, masonry, turf retainers, smoke hoods or ridge details. The school has a pitched lantern roof and retains the scholar-controlled light. The tavern keeps its distinctive split shakes, window lighting and canopy.
- The woodcutter, sawmill, quarry, kiln, blacksmith, carpenter, hauling post and warehouse keep their open working areas, drive positions and delivery access. Changes include split rounds, a stump, braced posts, stone caps, clamps, an enclosed hoist lamp and a loading pulley.
- Farm, windmill, bakery, fishery, forester and forager keep their existing footprints. Look for hay vents, gallery supports, an oven flue, loft trim, tapered nursery trees and a cloth stall valance.
- Summed MeshFilter vertex counts across one of each study, including the same attachments in both sets. 398,208 before and 413,440 with the open mill before clearing the winch apron (+3.8%). Largest individual mesh 33,648 vertices. No new renderers or runtime update functions. This comparison excludes the optional electric upgrade and measures geometry only.
- At 97d55acd the original architecture check stopped before its first shot. At 145 seconds the warehouse and loft house were unfinished, with 12 beds. Both completed by 205 seconds, reaching the expected 18. The check now advances until completion with a 240-second ceiling and retains the completion, stock, machinery and restore assertions. Inspection also found the old mill camera pointing at the bridge. Close views now follow the placed projects.
- Standard `ValleyBuild.ProofMac` passed `architecture` and `workplaces` in 1280×720 and 390×844 windows, plus `hillside`, `saw-feed` and `recovery` at 1280×720. Verified the corrected mill and store framing, same-build restore and foreign save rejection. The additional building-taps check stopped on its old cabin panel expectation. See the follow-up below.

## Follow-up
- [x] 5. Open the sawmill and verify its equipment and exterior picking.
- [x] 6. Check the updated player views and record limits.
- [x] 7. Correct the quarry load, winch and operator, then inspect one complete cycle and parked states.
- [x] 8. Replace the old quarry pick proof with winch and cargo checks in trade-shift and retain delivery verification.

- The open sawmill keeps a supported line shaft, loading platforms, waterwheel, rollers and treadle. Inspected both banks and the electric bracket in ProofMac. Passed architecture and building-taps at 1280×720 and 390×844, saw-feed, electric-works and recovery at 1280×720. The tap check uses the current rumour panel for discoveries, the saw frame and hoist post for open sites, and the original aim for enclosed structures. It verifies all four bearings in both modes.
- Removed the decorative stockpile from the operator's footing and raised the crank to hand height. The right hand follows the rotating grip. Empty, stone and copper skips share the existing renderer. The centre cut determines the floor. Reduced motion parks the empty basket. At collection, the load switches to the worker in one step. The visible handoff is still simplified.
- Passed `dotnet run --project Tests -c Release -- --quarry` and the full Release suite. The first cuts occurred at 198 and 206 ticks for the ordinary and rich plots. In a temporary player study observed an 80-tick shift at three-tick intervals. Saw an empty basket at 41 remaining, loaded at 38, raised at 2, empty on collection, with one new cut. Removed the study. Standard ProofMac `trade-shift` passed at 1280×720, including the empty descent, still loading interval, loaded rise, reduced motion, carrying and delivery checks.
- Physical phone, live Web performance and owner visual acceptance remain open. No save schema, camera controls or player commands changed.

## Owner follow-up
- [x] 9. Align longhouse shading with the ridge and inspect all bearings.
- [x] 10. Show the cut at floor contact and verify descent, load, return and collection.

- At 1c0ea27d both slopes showed diagonal bands near the hoods. A local ProofMac survey at 900×600 after the correction showed continuous shingle courses from all four bearings. The village hall front and back PNGs matched the previous captures byte for byte.
- Followed a real 80-tick quarry shift in the Mac player. The basket was empty at 47 remaining, loaded over the missing section at 44, and the same hole was visible during ascent and after collection. Also sampled the nine final-layer positions and the cap by setting explicit cut counts. Removed temporary camera and positioning code.
- With regular ProofMac, trade-shift checks the first visible cut at contact and on ascent, still zero committed until one at collection. Reduced motion parks the empty basket at the committed depth. The simulation was unchanged. This supersedes the earlier pickup timing above. No physical phone or local WebGL build for this correction.

## Turn the derrick
- [x] 11. Swing the loaded skip to the operator, match the handoff and return empty.
- [x] 12. Verify reach, cargo, return, reduced motion and delivery in the player.

- Added a separately pivoted timber jib above the fixed trestle. One shared mesh and one extra renderer per completed quarry allow the pulley to swing 74 degrees without moving the deck. Construction fits the jib at stage three. The worker steps onto the path, takes the load with both hands and leaves while the empty basket returns. This replaces the earlier instant handoff over the pit.
- In a local Mac player study recorded 105 consecutive frames at 20 Hz. Reviewed the rising load, turn, reach, collection and return. At frame 80 the operator reached the basket with one tick left. At 81 the worker had the stone and one cut was complete. The empty crane returned while the worker carried it away. Removed the diagnostic framing before the standard build.
- The existing trade-shift proof passed on Mac at 1280×720. It checks both palms against the load in basket coordinates, pulley alignment, reduced motion, empty return, stone transfer and delivery. The reach uses the existing two-hand pose. At higher game speeds fewer frames of the same shift are visible. No simulation or save changes.
