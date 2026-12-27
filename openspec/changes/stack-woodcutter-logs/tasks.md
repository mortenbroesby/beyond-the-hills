## 1. Delivery
- [x] 1.1 Route cutters and carriers through finite stores, validate saves and test conservation.
- [x] 1.2 Add explicit resident transfers and inspectable stock.
- [x] 1.3 Replace decorative logs with a live animated stack.
## 2. Verification
- [x] 2.1 Check empty, delivery, pickup, full and restore in the player and run simulation and OpenSpec checks.
- [ ] 2.2 Verify physical phone usability with the owner.
- [x] 2.3 Verify direct mill trips, configurable haulers and manual collection for mining.
- [x] 2.4 Inspect centre-first stacking, stable staffing and phone layouts.

## Evidence
- Integrated main `bd1a724`. `dotnet run --project Tests -c Release` passed 41 groups, including two mills contending for one log, two haulers, suspension, seed custody, salvage, direct deliveries and mining. A dedicated hauler skips social visits on duty so the brisk opening still reaches four loaves. The hammer exchange waits for a free builder after exploration.
- `Tools/unity-batch.sh` with Unity 6000.3.31f1, `ValleyBuild.Mac`, then the packaged player with `-valleyProof` at 844×390 and 390×844 reported `VALLEY timber rack passed` and `VALLEY PASS`. Includes saves in transit and at capacity, foreign-build rejection, cottage and chest regressions.
- Landscape at size 2.4, first bearing. [Empty](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackEmpty.png) · [settling](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackLanding.png) · [one](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackOne.png) · [two](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackTwo.png) · [full](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackFull.png) · [pickup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackPickup.png). Portrait at size 4.6 in [Village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageRack.png) and [Resident](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentRack.png).
- `openspec validate --all --strict` passed 36 items. `python3 Tools/check-openspec.py origin/main` and `git diff --check origin/main` passed.
- Remaining question for phone play is whether the first log and the two gate actions read clearly at normal zoom. No device or live WebGL acceptance claimed.
