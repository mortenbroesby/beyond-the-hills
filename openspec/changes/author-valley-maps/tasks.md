- [x] 1. Capture original geography and verify an unchanged baseline.
- [x] 2. Add authoring data, generation, invalid input checks and freshness verification.
- [x] 3. Share profiles across simulation, survey and world. Exercise the fourth map headlessly.
- [ ] 4. Browse the catalog and verify role starts, restore and projection in Unity.
- [ ] 5. Document authoring, evidence and limitations. Validate OpenSpec and coverage.

## Reproduction and decision

- Recorded height, channel centre, half-width and coast fingerprints on ab66d1f before extraction. All three 690 × 690 comparisons match. [Headless tests](../../../Tests/ValleyTests.cs) also walk to the new shore before checking fishing. A remote fishing check failed as expected while the shore was undiscovered.
- Run `python3 Tools/valleys.py --check` and `dotnet run --project Tests -c Release`. Duplicate IDs, a crossing at the hall, too short a straight, excessive river slope, coast at the origin and excess logs failed validation in isolated trials. Changing the card name in a copy failed freshness checking until regeneration.
- [Authoring guide](../../../Maps/README.md) · [Tool comparison](design.md#tool-choice). The fourth preset uses existing relief with a separate coastline. No map-specific generation or economic branch. Portability and the small field count favour JSON for now. Painted layers and an interactive editor comparison remain outside this trial.

- [ ] 6. Remove the obsolete Guidance assignment blocking the 9e54608 player build and rerun chest, maps and tutorials.
