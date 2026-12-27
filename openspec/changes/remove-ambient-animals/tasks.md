- [x] 1. Check for the retired sheet and sightings in the packaged player.
- [x] 2. Remove temporary animals and wandering troll, obsolete captures and stale player instructions.
- [x] 3. Verify both Mac layouts, normal harvest and keeper removal, OpenSpec coverage and CI.
- [x] 4. Remove the hill keeper, both benefits, carrier, territory reservation, controls and checkpoint state. Test ordinary growth and food custody.

## Verification at cae1e1a

- The initial player check detected the old animal artwork. A second regression failed on saved keeper fields before removing the encounter.
- `dotnet run --project Tests -c Release` passed 55 groups. The farm checks cover tending without accelerated growth, delivery, seed custody, no charge or distant reveal, checkpoint fields and ordinary site placement at the former keeper position.
- `Tools/unity-batch.sh` with Unity 6000.3.31f1, ValleyBuild.Mac and `-valleyProof` passed at 844×390 and 390×844. Both runs reported the [hall after harvest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallAfterHarvest.png), no woodland visitors across four intervals, both retired atlases absent, foreign build rejection, same-build restore and VALLEY PASS. The title and app icon remain unchanged.
- `openspec validate --all --strict` passed 72 items. `python3 Tools/check-openspec.py origin/main`, `python3 Tools/valleys.py --check` and [PR #74](https://github.com/mortenbroesby/beyond-the-hills/pull/74) coverage, simulation and replay checks passed. Physical phones and WebGL were not manually tested.
