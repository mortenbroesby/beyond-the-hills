## Implementation and verification

- [x] 1. Pin clock, supper and recovery boundaries before separating the batch, fixed step and day schedule.
- [x] 2. Share plate allocation and child order between the supper plan and family forecast and test priority, shortages and packed meals.
- [x] 3. Verify the full Release and property suites, three crowd replays, matched Village Lab daily records, packaged Mac in both orientations, strict validation and cumulative coverage.

## Verification

On 10c6e3b3, dotnet run --project Tests -c Release -- --checkpoint-rules passed before and after the extraction, including fractional recovery, one accelerated batch vs 1,421 single ticks and 24 packed or fresh supper cases. Full Release, Tools/SimulationProperties (680 cases), and --crowd-profile opening, crowded and rush matched. Village Lab opening, busy and winter produced identical runs arrays over all 352 days. ValleyBuild.ProofMac plus -valleyProof reached VALLEY PASS at 390×844 and 844×390.
