- [x] 1. Exercise gating, travel, interruption, recovery and one-time chart on every valley.
- [x] 2. Implement search state, eligibility, checkpoint checks and chart discovery.
- [x] 3. Connect the post, interrupted directions and cabin action. Prove the journey on both Mac layouts.
- [x] 4. Update A9, evidence and player instructions. Check cumulative coverage and strict validation.
- [ ] 5. Assess discovery, reward usefulness and readability on a physical phone with the owner.
- [x] 6. Verify a visible surveyor, route around their cell and release it after help.

## Evidence

- Release simulation via `dotnet run --project Tests -c Release` passed 47 groups. The daily hero group exercised all valleys, a full pack, an already searched cabin, concurrent parcel expiry, interruption, a detour around the occupied cell, exit access, invalid states and single chart recovery.
- [Landscape cabin](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SurveyShelter.png) at 844×390 shows the existing villager rig reused for the surveyor. Helping frees the cell. The surveyor leaves immediately. There is no escort leg.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh`, `ValleyBuild.Mac` and `-valleyProof` at 844×390 and 390×844 logged “VALLEY Trusted courier search and chart recovery passed” and “VALLEY PASS” on the code in 23dd20c. The proof earns standing over three days, defers and accepts, reloads from Village, checks touch regions, visits the [shelter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SurveyShelterTall.png), [helps](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SurveyRescue.png) and reloads the [chart](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SurveyChart.png). Skipping supper in the initial proof produced an invalid save. Running normal overnight ticks fixed the fixture without weakening checkpoint validation.
- `openspec validate --all --strict`, `python3 Tools/check-openspec.py origin/main` and `python3 Tools/valleys.py --check` passed. [PR #55](https://github.com/mortenbroesby/beyond-the-hills/pull/55) tracks integration.
- Physical phone and browser play remain unverified. Does charting one distant patch feel useful if the player already explored that area?
