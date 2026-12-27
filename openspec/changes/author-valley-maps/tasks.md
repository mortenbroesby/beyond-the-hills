- [x] 1. Capture original geography and verify an unchanged baseline.
- [x] 2. Add authoring data, generation, invalid input checks and freshness verification.
- [x] 3. Share profiles across simulation, survey and world. Exercise the fourth map headlessly.
- [x] 4. Browse the catalog and verify role starts, restore and projection in Unity.
- [x] 5. Document authoring, evidence and limitations. Validate OpenSpec and coverage.
- [x] 6. Remove the obsolete Guidance assignment blocking the 9e54608 player build and rerun chest, maps and tutorials.

## Reproduction and decision

- Recorded height, channel centre, half-width and coast fingerprints on ab66d1f before extraction. All three 690 × 690 comparisons match. [Headless tests](../../../Tests/ValleyTests.cs) also walk to the new shore before checking fishing. A remote fishing check failed as expected while the shore was undiscovered.
- Run `python3 Tools/valleys.py --check` and `dotnet run --project Tests -c Release`. Duplicate IDs, a crossing at the hall, too short a straight, excessive river slope, coast at the origin and excess logs failed validation in isolated trials. Changing the card name in a copy failed freshness checking until regeneration.
- [Authoring guide](../../../Maps/README.md) · [Tool comparison](design.md#tool-choice). The fourth preset uses existing relief with a separate coastline. No map-specific generation or economic branch. Portability and the small field count favour JSON for now. Painted layers and an interactive editor comparison remain outside this trial.
- On 9e54608 with this change, .NET 8.0.428 Release passed including all 12 starts, three steward seeds per map, crossing, resource and lesson checks. The Unity 6000.3.31f1 Mac build via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac` passed after removing the stale Guidance assignment.
- Packaged `-valleyProof` logged VALLEY PASS at 1280 × 720 and 390 × 844. Both runs exercised both roles and four bearings per map, same-build restore, unknown map and foreign-build rejection, chest and tutorial checks. [First page](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChooseValley.png) · [Second page in portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MoreValleys.png) · [Inlet settlement](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TerrainInlet.png). The proof sets the page and choice directly. Physical taps, Web player builds and owner acceptance remain unverified.
- `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main` passed. Next review question — does the low coast feel sufficiently distinct from the original meadow?

## Combined verification with #28, #30 and #31

- Kept the cottage and chest checks, both the valley catalog and delegated growth tests, and the continuous guide. [Choosing a home](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitToday.png) now describes all four valleys.
- Across all twelve starts, `dotnet run --project Tests -c Release` passed 40 groups. Catalog generation check, cumulative coverage and 35 strict OpenSpec validations passed.
- Unity 6000.3.31f1 `ValleyBuild.Mac` and `-valleyProof` logged `VALLEY PASS 46.74998` at 1280 × 720 and 390 × 844 on the integrated game at `e55587c`. Checked the updated portrait guide and Willow Inlet picker. Physical phone testing remains open.
