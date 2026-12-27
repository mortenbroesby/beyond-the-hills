- [x] 1. Test map variation, access, capacity, role changes, both gamble outcomes and restore.
- [x] 2. Implement the seeded site, reward, save checks and sight.
- [x] 3. Connect the protected arch, rumour, choice and keeper display. Check four bearings and both Mac layouts.
- [x] 4. Record evidence, roadmap, strict validation and cumulative coverage.
- [ ] 5. Confirm physical phone readability and compass balance with the owner.

## Evidence at 66ccb08

- `dotnet run --project Tests -c Release` passed 48 groups after integrating chest capacity. The ruin group checked eight seeds on each of four maps for location variation and access. It exercised both seeded results on every map, ordinary visitors, a full pack, safe supplies, repeat attempts, save restoration, forged outcomes, handoff and a lantern with the compass.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh`, `ValleyBuild.Mac` and `-valleyProof` logged “VALLEY four ruin bearings, choice and compass recovery passed” and “VALLEY PASS” at 844×390 and 390×844. The proof reached the [arch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrailRuins.png) after the surveyor, picked it at all four bearings, left the [choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RuinChoice.png), restored, won the seeded roll and restored the [pack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CompassPack.png). No courier prerequisite.
- `openspec validate --all --strict`, `python3 Tools/check-openspec.py origin/main` and `python3 Tools/valleys.py --check` passed. [PR #57](https://github.com/mortenbroesby/beyond-the-hills/pull/57) tracks integration.
- The vault is a choice at the arch. The compass stays in the hero record and does not occupy a slot. Browser and physical phone play remain open. Is a 12-tile sight radius worth risking the supplies?

- [x] 6. Reproduce fractional steering at the arch, verify the whole approach tile and reject an adjacent tile.

Review follow-up in PR #57 reproduced a missed entrance after one steering tick. The Release test now accepts a fractional position on the approach, permits the bread choice there and rejects the adjacent tile. All 48 groups passed before integrating village studies.
