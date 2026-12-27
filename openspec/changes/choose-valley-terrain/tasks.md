# Choose a valley · delivery

- [x] 1. Test distinct starts, equal stock on reload, grade, road times, level sites, expeditions and the steward through bread.
- [x] 2. Connect the terrain to rendering, visitors, movement, map selection, save validation and previews.
- [x] 3. Check Mac portrait and landscape, both role flows, projected ground, resume and foreign saves.
- [x] 4. Update the manual and captures. Validate the full spec set, main ancestry and CI.
- [ ] 5. Owner review of difficulty, landforms and readability on phone.

Baseline 62e40df includes deliberate roads and growing firs. Coordinate with Nordic buildings around the same fixed river. [Design](design.md) · [Scenarios](specs/valley-terrain/spec.md)

## Verification

- `dotnet run --project Tests -c Release` passed. Three seeds per map reached housing and bread. A separate simulation sweep of seeds 0–23 on each map reached both by 600 seconds in 72 of 72 runs. The first Crown trial stalled before a windmill. Widening the upper shelf and searching every four steps there fixed it.
- Both hill routes use the planner and match measured tick counts. The [five-step uphill preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/UphillRoad.png) from (6,1) to (1,1) on Stone Crown shows 3.25 seconds before paving and 1.4 after. The [farm preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SlopePreview.png) explains level ground.
- `Tools/unity-batch.sh` with `ValleyBuild.Mac`, then the packaged game with `-valleyProof` at 390 × 844 and 1280 × 720 passed. [Portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChooseValley.png) · [Landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChooseValleyWide.png) · [All starts](../../../README.md#first-valley). Checked both roles, returning to the map list, same-build restore, foreign rejection, four bearings, keeper, expeditions and harvest.
- Try the three maps on a phone. Do the grades explain the red site preview? Are the extra logs worth the restricted floor? The three maps share river geometry, landmarks and the hall origin. Earthworks remain open.
- [PR #9](https://github.com/mortenbroesby/beyond-the-hills/pull/9) contains main at `62e40df`. Local cumulative coverage and 15 strict validations passed, as did [PR CI](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50633352001) on `b1eba3a`.
