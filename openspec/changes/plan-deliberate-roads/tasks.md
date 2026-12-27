## Work

- [x] 1. Test duplicate, partial, reverse, blocked and zero-length roads, junctions, crossings, restoration, parallel gaps and measured plank arrival.
- [x] 2. Implement explicit edges, route estimates and atomic validation in the simulation. Check saved state.
- [x] 3. Render separate paved and worn edges and a full preview with alternate bend, timing, correction and cancellation.
- [x] 4. Exercise planning, rejection, restoration and preview clearing in player proof, touch and mouse. Check combined settlement behaviour and update the manual.
- [x] 4.1 Verify the hall shortcut and a workplace gate as route endpoints.
- [x] 4.2 Verify an open preview refreshes on felling and replanting.
- [x] 5. Owner review of version 36 found layered paths and duplicate connections.
- [x] 6. Reproduce alternate routes and test direct, staged, intermediate, reversed and restored loops.
- [x] 7. Enforce a single route and remove automatic tracks from the meadow, chart and checkpoint.
- [x] 8. Verify delivery, walking, branches and rejection in simulation and player. Update decision 02 and onboarding.
- [ ] 9. Owner review of the corrected road network.

## Evidence

- `dotnet run --project Tests -c Release` reproduced a stale blocked preview after felling. The suite passed after tracking forestry changes, including the opposite transition when the same square is replanted.

- `dotnet run --project Tests -c Release` caught the old reverse duplicate. The new six-step route takes 1.2 seconds instead of 2.7. In a separate delivery test, paving half a second after dispatch reduced the remaining journey from 36 to 16 ticks (1.8 to 0.8 seconds). Production still depends on staffing and supplies.
- Unity Mac `-valleyProof` at 1280 × 720 and 390 × 844 passed gate selection, cancellation, same-build restore, foreign-build rejection, settlement fields, hero travel and role switching. Compare the [gate preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GateRoad.png), [blocked retrace](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RoadOverlap.png) and [finished junction](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RoadJunction.png).
- After integrating b458bfc, all 24 simulation groups and both Mac orientations passed. The adventure map still marks paved cells and the three landmarks retain their building exclusions.
- WebGL through Chrome and Playwright at 390 × 844 (touch emulation) and 1000 × 660 (mouse). Choose Village, start at the hall gate, pick (4,1), check 1.8 s → 0.8 s and commit. Repeat, observe disabled confirmation, change to (2,3) to see partial overlap, [flip the bend](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RoadBendPhone.png) and lay the second branch. Both input paths produced the same junction. Physical phones, Safari and Windows remain untested.
- Owner question for decision 02. Can you spot a busy delivery, judge the saving and choose where to pave without instructions?

## Version 36 correction

- The public manifest identified 62e40df. The alternate elbow regression failed before the fix. After integrating ff4660d, all 27 groups passed with `dotnet run --project Tests -c Release`. Check the reverse elbow, staged detour, two interior crossings, invalid checkpoint, free walking and unchanged delivery comparison in [Program.cs](../../../Tests/Program.cs).
- Unity Mac `-valleyProof` passed at 1280 × 720 and 390 × 844 including both save checks, forestry, gate delivery, refusal of a second route, terrain and slope costs. See the [busy meadow](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ClearMeadow.png) and [blocked workshop loop](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SingleRoad.png). The broken red outline is a proposal only. The adventure chart reads confirmed roads directly.
- Owner review remains open. Check whether branches and the refusal message make the one-route rule clear. Physical devices, Safari and Windows remain unverified.
