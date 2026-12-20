- [x] 1. Exercise gating, travel, interruption, recovery and one-time chart on every valley.
- [x] 2. Implement search state, eligibility, checkpoint checks and chart discovery.
- [ ] 3. Connect the post, interrupted directions and cabin action. Prove the journey on both Mac layouts.
- [ ] 4. Update A9, evidence and player instructions. Check cumulative coverage and strict validation.
- [ ] 5. Assess discovery, reward usefulness and readability on a physical phone with the owner.
- [x] 6. Verify a visible surveyor, route around their cell and release it after help.

## Evidence

- Release simulation via `dotnet run --project Tests -c Release` passed 47 groups. The daily hero group exercised all valleys, a full pack, an already searched cabin, concurrent parcel expiry, interruption, a detour around the occupied cell, exit access, invalid states and single chart recovery.
- [Landscape cabin](../../../captures/SurveyShelter.png) at 844×390 shows the existing villager rig reused for the surveyor. Helping frees the cell. The surveyor leaves immediately. There is no escort leg.
