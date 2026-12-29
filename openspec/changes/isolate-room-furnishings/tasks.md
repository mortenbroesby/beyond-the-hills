## Implementation and verification

- [x] 1. Characterize all default layouts, then isolate furnishing, validation and room visits from Town and DailyLife.
- [x] 2. Verify repeat initialization, padding, duplicate addresses, inventories and level transitions against the original and extracted rules.
- [x] 3. Compare Release replay digests and run full checks, generated properties, targeted Mac scenarios in both orientations and strict OpenSpec coverage.

## Verification

On 9db25376, dotnet run --project Tests -c Release passed, including --room-orders before and after. Tools/SimulationProperties passed 680 cases. Both --crowd-profile states matched at 4,800 ticks. A local Release comparison varied one item or chest address at a time across every kind, complete and unfinished. All 62,332 decisions matched. Across 1,500 passes over those 42 original layouts, managed allocation fell from 25,488,000 to 22,536,000 bytes. Elapsed times were noisy.

ValleyBuild.ProofMac passed room-supplies, interior-work, cottages, household, square and growth at 390×844 and 844×390 before and after. No Web or physical phone claims.
