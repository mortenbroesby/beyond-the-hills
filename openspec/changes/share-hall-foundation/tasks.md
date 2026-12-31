## Work
- [x] 1. Share the hall foundation and set the board height.
- [x] 2. Carry the walker across the raised threshold and check screen alignment.
- [x] 3. Inspect entry, return, rotation and windmill controls on phone and desktop layouts.

## Verification

Built ValleyBuild.ProofMac and ran chest-scale and rack-transfers at 390×844, 844×390 and 1280×720. All six passed. The hall proof compares the front corner of the raised boards with the top of the outdoor masonry within two pixels, checks an intermediate step, reaches the 0.24 tile landing and returns to lane height. The walker follows a short ramp across the three treads. Individual boots do not use inverse kinematics.

Reviewed the [transition](../../../captures/WalkingHud/Threshold.gif), [climb](../../../captures/WalkingHud/Climb.png), [landing](../../../captures/WalkingHud/Landing.png), side approach, storage and mill. Check perceived motion on a physical phone. Local WebGL playback was not tested.

## Larger village hall
- [x] 4. Compare village pace on matched released builds. Record the decision separately from hall size.
- [x] 5. Exercise the enlarged yard, floor, rotations, access, placement and recovery. Update affected layouts and tests.
- [x] 6. Align the larger exterior and cutaway and verify the player journey on phone-sized and desktop Mac windows.

### Historical pace investigation · decision 28

These recordings predate the [slower valley](../ease-valley-time/design.md). Keep the 840-second day in new construction work.

Compared the unmodified simulation at releases 648 (7a0fc79e), 659 (2afa4f87) and main 177e364d. For each revision, run the Release simulation with Town.InhabitedVillage(9, Difficulty.Normal, mayor) once with the mayor off and once on. Feed 3,600 frames of 1f/60 * SimulationClock.ClockRate per run. Compare elapsed DayTick, worker count and every worker’s task, X, Z, FootX and FootZ each frame. All 7,200 records matched across revisions, including 1,000 ticks per simulated minute of wall time at 1×. The 4,800-tick day still takes 288 seconds. The input multiplier, walking costs and gait code showed no acceleration. No clock adjustments. These traces cannot identify the player’s exact version, active speed or device frame pacing.

### Larger hall evidence · decisions 11, 12, 18 and 27

| Matched Mac player, 390×844 | Previous | Expanded |
| --- | --- | --- |
| Entrance | [Before](../../../captures/RoomierHall/BeforeHallPorch.jpg) | [After](../../../captures/RoomierHall/HallPorch.jpg) |
| Side | [Before](../../../captures/RoomierHall/BeforeHallSide.jpg) | [After](../../../captures/RoomierHall/HallSide.jpg) |
| Floor | [Before](../../../captures/RoomierHall/BeforeCouncil1.jpg) | [After](../../../captures/RoomierHall/Council1.jpg) |

The shell grows 10% in width and above the sill. The wall depth grows about 21% to match the proportions of the 13×12 floor. The front step stays fixed. The plot is 12 tiles instead of 9, the smallest complete rear row. The solo tent still uses an ordinary parcel. No extra storage capacity, beds or costs.

Ran ValleyBuild.ProofMac via Tools/unity-batch.sh. All nine hall, chest-scale and rack-transfers scenarios passed at 390×844, 844×390 and 1280×720. Inspected rotations, oblique views and the [landscape threshold](../../../captures/RoomierHall/Threshold.jpg). The close portrait framing can bring roof edges to the edge of the screen. Physical phone and WebGL acceptance remain open.

The rear detour from (0,1) to (0,-3) takes 72 ticks, previously 67. Moved affected mills to preserve three clear tiles, including the river restoration at (4,-10). In the six-person bakery trial, orders at tick 2500 still feed everyone. At 2600 both the mayor and the player feed four by supper. With no starting bread the second Easy seed waits for day four to admit a seventh resident. These checks retain the meal deadlines and require food before admission. The construction rush no longer happens to release a mill during another query at tick 2508. The contested mill test now explicitly samples a claim and verifies its release within one step. The full-day comparison still checks each public save field at 200-tick intervals.

## Landmark hall
- [x] 7. Expand real land, floor, access and furniture indexing at every bearing.
- [x] 8. Align exterior, preview, entrance, indoor foundation and surrounding props.
- [x] 9. Verify opening sites, routes, scenarios, replay, recovery and matched packaged views.
- [x] 10. Check first timber routing from the entrance and opening food deadlines.
- [x] 11. Verify the narrow front-lane pass with the existing seven-day movement check.

Decisions 11, 12, 18 and 27. Compare the earlier packaged [3×4 trial](../../../captures/LandmarkHall/Before.jpg) with the [5×6 hall](../../../captures/LandmarkHall/After.jpg) at the same desktop zoom and bearing. The [porch](../../../captures/LandmarkHall/Porch.jpg), [19×18 working floor](../../../captures/LandmarkHall/Floor.jpg), [steps](../../../captures/LandmarkHall/Steps.jpg) and [hall log transfer](../../../captures/LandmarkHall/Rack.jpg) show the player scale. The floor grows from 156 to 342 cells. Existing furniture still occupies some of those cells. Only the completed hall needs a 342-cell save array.

The opening cottage frame now stands at (4,1). Western seeds at (-3,4) leave the founding shelf, stone and road clear. In the Easy admission check without initial bread, seeds 1, 2 and 4 have third-dawn gaps of 3, 0 and 2 portions respectively. The seventh villager joins on days 4, 3 and 4, before the bakery opens on days 5, 6 and 4. With 12 starting bread all three admit on day 3. The first cutter accounts for the door. Checked dawn shelter and second supper on seeds 7 and 17 across the three difficulties. The original seven-day spacing check caught a harvester passing between two neighbours at tick 20613. Measuring the gap from the previous resolved feet preserves the 0.30 minimum and the existing step limit.

Verified with dotnet run --project Tests -c Release, SimulationProperties (680 cases), python3 -B Tools/VillageLab/test_lab.py, openspec validate --all --strict and python3 Tools/check-openspec.py origin/main. Built ProofMac through Tools/unity-batch.sh. Ran hall, chest-scale and rack-transfers at 390×844, 844×390 and 1280×720. Inspected all four bearings and intermediate views. Physical phone and WebGL play remain open.

Integration with the restored outdoor pace (#699) exposed a windmill threshold check that sent full running input across the door. Use Town.WalkInput for the crossing and turn, preserving the sideways rejection, entry, scale and departure assertions.

## Human-scale follow-up
- [x] 12. Check the revised floor and storage, then match the shell, doorway and furniture.
- [x] 13. Check walking distance in real time, then correct the shared indoor travel and stride.
- [x] 14. Compare packaged views and verify thresholds, recovery, controls and simulation.
- [x] 15. Check matching door heights, cutaway chest proportions and picking with the packaged player.

Decisions 11, 12, 18 and 27. Compare the [previous landmark](../../../captures/LandmarkHall/After.jpg) and [revised hall](../../../captures/HallScale/Valley.jpg) at the same camera setting. The timber shell spans 3.742 × 3.522 world tiles. The [17×16 floor](../../../captures/HallScale/Council.jpg) uses the same dimensions, with 272 cells before furniture. The 5×6 reservation still protects the gallery, overhangs and front lane. Both [door faces](../../../captures/HallScale/InnerDoor.jpg) use 1.22-tile leaves, with the original [stairs](../../../captures/HallScale/Climb.jpg). Runa measured 0.96 tiles tall in the walking sample. [Chest lids](../../../captures/HallScale/BesideChest.jpg) in cutaway buildings reach 0.32 tiles. The compact standalone rooms retain their furniture scale.

The earlier local 3.1-unit stride used the valley clock (50/175), about 0.39 world tiles per second in the landmark hall. The new walker uses real elapsed time, ordinary outdoor steering speed and distance per cycle. The packaged player measured 1.852 tiles per second during a step in both the hall and the windmill. With outdoor running selected, the hall path to the chest took 132 frames at 60 Hz including grid boundaries. Running was still selected after leaving.

Commands and scope: dotnet run --project Tests -c Release, SimulationProperties, python3 -B Tools/VillageLab/test_lab.py, openspec validate --all --strict and python3 Tools/check-openspec.py origin/main. Built ProofMac through Tools/unity-batch.sh. Ran hall, chest-scale and rack-transfers at 390×844, 844×390 and 1280×720. Physical phone and WebGL play remain open.
