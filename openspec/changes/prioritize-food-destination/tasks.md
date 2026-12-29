## Implementation and verification

- [x] 1. Characterize preferred and unavailable stops, ties, shipment continuity and route counts.
- [x] 2. Visit preferred food customers first and stop early for availability-only checks.
- [x] 3. Compare assignments and replay, run Release, generated checks, strict validation and coverage.

## Verification

On 9bb9fba5 the focused --pickup check passed before and after the edit, including equally distant bakeries, an unreachable priority, an unrelated preference and the existing waiting carrier. Full Release, the 36-record byte comparison of --settlement-trace and all 680 generated cases passed. After integrating 1c0022d0, repeated --pickup, --busy-roster, the same settlement comparison and all 680 cases.

A temporary .NET 8 Release copy counted TravelTime calls including gate checks for two goods × six priority indices × 16 suspension masks × six reservation cases. Each trial used a fresh town with the source at (0,-5) and four receivers at x = 5, -5, 9 and -9 on the same row. All 1,152 selected destinations matched, with 2,880 calls instead of 3,448. The availability-only path matched all yes/no results with 2,080 calls. The counter was confined to the temporary copy. These counts do not measure frame time.

Strict OpenSpec and cumulative coverage checked against origin/main. No Unity, Web or physical phone run for this simulation-only change.
