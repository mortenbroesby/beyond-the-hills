## 1. Lived-in cottages
- [x] 1.1 Exercise vacancy, move-in, shared occupancy, joinery and departure in a player proof.
- [x] 1.2 Build and cache fitted cottage details, with stable household variation.
- [x] 1.3 Inspect actual player views and verify terrain, recovery and packaged Mac. Track Web verification on the PR.
- [x] 1.4 Seat the outdoor dining set beside the gate and check both furnished cottage sizes.

## Verification
- ProofMac `home-life` failed first on missing shutters, then on unsupported outdoor furniture. Passed at 1280×720 and 590×992. Reviewed both sizes through vacancy, arrival, sharing, furnishing, a changed palette and departure. The proof controls household state for the comparison and rotates around a real start with an unfinished house.
- On the combined player with #463 and #464, `joinery`, `recovery`, `hillside`, `greetings` and `saw-feed` passed. The carpenter proof orders a set and resumes delivery from a save. Current recovery and foreign build rejection passed.
- `dotnet run --project Tests -c Release -- --hillside` passed. Physical phone and owner visual acceptance remain open. No new inventory or age progression. Gardens and larger extensions remain future design work.
