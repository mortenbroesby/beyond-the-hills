- [x] 1. Test study costs, dependencies, pause and production effects.
- [x] 2. Implement scholar assignment, benefits and checkpoint validation.
- [x] 3. Connect the illustrated map to live Village orders.
- [x] 4. Check simulation, OpenSpec and both player layouts. Record review evidence.

## Evidence at 40cf262

The simulation test initially failed to compile without Study. The player check first failed without OpenKnowledge. After implementation, `dotnet run --project Tests -c Release` passed all 47 checks, including handoff, paused and active round trips, stacked mill gifts and actual workshop output. Both `openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed.

Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `ValleyBuild.Mac` logged VALLEY PASS at [390 × 844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/KnowledgePhone.png) and [844 × 390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Knowledge.png) with `-valleyProof`. The proof rejects early milling, completes practice, verifies the saved scholar and progress, then completes milling and checks release. The UI shows the same cost and output in either orientation.

Open review question for the owner: do the painted workshops and carved frame feel like the same village at phone size? Time costs and yield changes are trial values. Physical device testing remains open.

## Staffed research amendment

- [x] 5. Test and implement construction, travel, occupation, interruptions, saves and both placement gates.
- [x] 6. Model a schoolhouse, show occupancy, connect Build, inspector and Knowledge.
- [x] 7. Check both player layouts, build and review a browser preview and record evidence.

The Release suite now passes 48 checks, including a real unseeded Hard opening on all four maps. With no starting meals and no bridge the crew founds the hall, opens the woodcutter, sawmill and school, staffs Workshop practice and builds two fisher huts in time for all eight villagers to eat. Tests also cover denied orders, arrival, suspended work, demolition, duplicate schools, retained progress and recovery. Focused older scenes that isolate fishery or warehouse behaviour explicitly seed their prerequisite.

Unity 6000.3.31f1 `ValleyBuild.Mac` at 7e03aff passed `-valleyProof` at 390 × 844 and 844 × 390 (VALLEY PASS 110.45). Cases 472–480 build the school, verify the walk, lit and unlit lantern, study checkpoint and separate unlocks. Inspected four bearings and corrected a clipped inspector heading. See [occupied school](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LearningHouse.png), [Build before research](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBuildEnd.png) and [active map](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/KnowledgePhone.png). The earlier 40cf262 hall trial is superseded.

WebGL at 7e03aff loaded on the tunnel in Chrome phone emulation. The first test tapped an invalid yard and placement stayed blocked. A second run on the local copy placed a school on clear ground, observed delivery of the plank and reached the unstaffed school. The Mac player verifies arrival and unlocks. Final colour states are covered by [show-built-models](../show-built-models/tasks.md).
