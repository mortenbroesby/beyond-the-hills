# The long valleys
- [x] 1. Test boundaries, distant routes, bank continuity, bridge-only traversal, keeper, yields and bread.
- [x] 2. Implement shared terrain data, large-map navigation and compact recovery.
- [x] 3. Draw distinct relief, water and isometric previews. Verify terrain and camera far from home.
- [x] 4. Check simulation, same-build saves, foreign rejection, Mac portrait and landscape, phone-sized web where feasible and main ancestry.
- [ ] 5. Owner landscape review. Keep [harbours](design.md#later-harbour-trial) separate.

## Evidence for 3850bc7

Decisions 02, 05, 06, 09, 11, 21, 24, 26 and 27. Compare [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChooseValley.png), [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChooseValleyWide.png), [the three starts](../../../README.md#first-valley) and [the remote road](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/DistantRidge.png).

- `dotnet run --project Tests -c Release` passed 28 groups. Includes adjacent water overlap on every row, corner-to-corner travel, walking and restoring beyond the old edge, road reciprocity and loop rejection. A supplied housing fixture had put a cottage across the bridge exit. Its fourth cottage now stands on dry land.
- A separate 600-second simulation with seeds 0 through 23 on each map reached four bread and at least two beds in all 72 starts. No fishing orders.
- `ValleyBuild.Mac` and packaged `-valleyProof` at 390 × 844 and 1280 × 720 logged VALLEY PASS. Both rejected a foreign build, restored the current one, picked slopes at all four bearings and recovered a road and camera at (−116, 83).
- `openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed. Track the post-merge build and browser check in [PR 13](https://github.com/mortenbroesby/beyond-the-hills/pull/13). Physical phone performance and long sessions with extensive road networks remain unmeasured.

[PR 13](https://github.com/mortenbroesby/beyond-the-hills/pull/13) merged at 238862c, including bc05aec and ec2b311. [Main CI](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50635809611) and [publication](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50636387220) passed. Both public manifests matched. In 390 × 844 Chrome touch emulation the v1.0.39 loader, map choice and role opened. The first catch reached skill 1, but the camera stayed behind. See the [follow-up](../choose-starting-difficulty/tasks.md).
