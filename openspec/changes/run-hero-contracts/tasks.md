- [x] 1. Test the first journey on each valley, including refusal, interruption, dawn and reloading.
- [x] 2. Add the contract and reputation to the simulation and same-build checkpoint checks.
- [x] 3. Connect the post board, directions and explicit hand-in. Verify the player journey on both Mac layouts.
- [x] 4. Validate strict OpenSpec, cumulative coverage and Release groups. Record captures and update A8.
- [ ] 5. Play on a physical phone and assess reward balance and deadline clarity.

## Evidence at 41b10b3

- `dotnet run --project Tests -c Release` passed 47 groups. Each valley exercised wrong character, unfinished hall, full pack, rejected stale terms, expiry at dawn, role change, duplicate hand-in, payment overflow, checkpoint recovery and three days of deliveries. Six coins and the Trusted courier title survived restore.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh`, `ValleyBuild.Mac` and `-valleyProof` logged “VALLEY sealed contract, handoff and single payment passed” and “VALLEY PASS” at 844×390 and 390×844 with the integrated checkpoint changes. Reviewed [terms](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MerchantNotice.png), [hand-in](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroDelivery.png) and [receipt](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroStanding.png). The player started with one coin from a timber trade and finished with three.
- `openspec validate --all --strict`, `python3 Tools/check-openspec.py origin/main` and `python3 Tools/valleys.py --check` passed. [PR #52](https://github.com/mortenbroesby/beyond-the-hills/pull/52) records integration.
- The merchant and title rotate daily on one route. Is the deadline easy to read on a phone and does the reward feel worthwhile? Physical phone and WebGL testing remain open.
