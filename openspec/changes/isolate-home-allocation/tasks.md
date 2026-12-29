## Implementation and verification

- [x] 1. Characterize household assignment and extract a shared lookup, vacancy allocation and membership validation from daily routines.
- [x] 2. Verify stable claims, full and sparse rosters, ineligible housing, mixed ages and invalid saved membership.
- [x] 3. Compare Release replay results and run the complete suite, property checks, Mac household and growth proofs in both orientations, strict validation and cumulative coverage.

## Verification

On 9c7a5dbf the original and new rules passed dotnet run --project Tests -c Release -- --families with 141 valid household arrangements. The full Release suite and 680 SimulationProperties cases passed. Both --crowd-profile digests matched at 4,800 ticks. ValleyBuild.ProofMac passed household, growth and square at 390×844 and 844×390.

Local .NET 8 Release microbenchmark with tiered compilation off, Town.CrowdedValley(), 32 people, 17 sites, three paired runs after warmup. Median for 100,000 calls to FillHomes with home masks cleared each pass fell from 292.2 to 25.7 ms. Already settled fell from 64.8 to 13.5 ms. Same eight occupancy masks, zero measured managed allocations in both. This measures a housing routine, not frame rate.
