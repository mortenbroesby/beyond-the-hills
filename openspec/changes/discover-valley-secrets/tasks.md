## 1. First detour
- [x] 1.1 Test all valleys, seeds, reachability, occupancy, refusal, full pack and both outcomes.
- [x] 1.2 Implement seeded placement, one-time choices and same-build recovery.
- [x] 1.3 Add original world prop, optional rumour, personal approach, explicit actions and revisit text.
## 2. Verify and learn
- [x] 2.1 Verify Unity player checks in both phone orientations, four bearings and checkpoint recovery.
- [x] 2.2 Publish evidence, run Release simulation, strict validation, coverage and PR checks.
- [ ] 2.3 Owner playtest on a phone. Can you find the clue, understand the choice and return home?
## 3. Owner expansion
- [x] 3.1 Test stable randomized locations, clue order, loot and independent claims across maps.
- [x] 3.2 Implement walkable sites, cabin interior and pack rewards with full-pack rejection.
- [x] 3.3 Verify all three journeys with real player controls and checkpoint restore.
- [x] 3.4 Inspect the abandoned cabin on Pine Steps and Stone Crown.
- [x] 3.5 Inspect an open chest and revisit both exhausted sites.

## Evidence for decisions 03, 05, 06, 20 and 27

- `dotnet run --project Tests -c Release` passed 42 groups with SDK 8.0.416. The sample covers eight seeds on each of four maps, both rune outcomes, refusing a parcel with a full pack, changing residents and restoring the same build. It does not exhaust every layout.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh`, `ValleyBuild.Mac` and `-valleyProof` logged “three discoveries, four bearings and single rewards passed” and “VALLEY PASS 42” at 390×844 and 844×390.
- Portrait journey from [rumours](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Rumour.png) to [the choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RuneChoice.png) and [the cabin chest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LostCabin.png). Landscape checks cover [Pine Steps](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrailCabinPine.png), [Stone Crown](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrailCabinCrown.png), [the open coffer](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/EmptyCoffer.png) and [the searched room](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CabinFind.png).
- `openspec validate --all --strict`, `python3 Tools/check-openspec.py origin/main` and [PR #40 checks](https://github.com/mortenbroesby/beyond-the-hills/pull/40/checks) cover the change. Mac automation leaves human touch and WebGL acceptance open.
