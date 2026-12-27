## 1. Cottage forecast

- [x] 1.1 Test occupancy, queued beds, reserve, restore and actual construction.
- [x] 1.2 Implement forecast in placement with existing controls.
- [x] 1.3 Check projects and cottage previews on desktop and phone layouts.
- [x] 1.4 Compare Lab, run simulation, record evidence and validate.
- [x] 1.5 Verify reviewed main and public release.

## Evidence

- Release Tests passed 102 groups. Use `--projects` for current residents, paused and resumed construction, bunk delivery, tonight and packed food, same-build restore, completed cottages and the 32-neighbour limit.
- Mac housing, projects and winter passed at 390×844 and 1280×720. The housing case prepares four cottages and adjusts bread from ten to fourteen. Compare [short](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HousingSite.png), [covered](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HousingReady.png) and [queued](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HousingQueue.png). Rotate, inspect Projects, return, confirm, save and restore. Eight residents had ten completed beds and no open housing order at the end.
- Village Lab eight Normal starts over 56 days with replay and eight Hard openings matched v205 exactly. Five Lab tests passed. No family policy, seasonal or material changes. Physical phone and owner comprehension remain open.
