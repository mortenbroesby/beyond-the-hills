## 1. Opening
- [x] 1.1 Test every map, difficulty, handoff, stock and restoration.
- [x] 1.2 Start on Runa and remove recruitment while preserving post services.
## 2. Verification
- [x] 2.1 Update manual and exercise opening and handoffs in both Mac player orientations.
- [x] 2.2 Verify Release simulation, strict specs and coverage.
- [ ] 2.3 Confirm comfort on a physical phone with the owner.

## Evidence

- `dotnet run --project Tests -c Release` passed 58 groups. The opening assertion failed before implementation. Checked all four maps, three difficulties and both planning settings, hero lodging, village growth, fishing, post and save round trips.
- `Tools/unity-batch.sh` with Unity 6000.3.31f1, `-executeMethod ValleyBuild.Mac`, then full `-valleyProof` on 5de7f83 including #78. Both [844×390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroOpening.png) and [390×844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroOpeningPhone.png) finished with VALLEY PASS. Checked the handoff, checkpoint recovery, [post](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PostPrices.png), tutorial and contract sequences. Isolated resident scenarios can still start from the eight-worker settlement.
- `openspec validate --all --strict`, `python3 Tools/check-openspec.py origin/main` and `git diff --check origin/main` passed.
- Physical phone and live web play remain unverified. Next owner question after play is whether to keep direct villager control.
