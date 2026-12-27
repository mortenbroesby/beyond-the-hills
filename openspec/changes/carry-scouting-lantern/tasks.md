- [x] 1. Test pickup, movement, handoff, storage, recovery, departure and equipment restrictions.
- [x] 2. Implement the cabin action, inventory feedback and bounded scouting.
- [x] 3. Verify Release tests, strict specs, coverage and Mac player recovery in both orientations.
- [ ] 4. Check the discovery and range balance with a player on a phone.

## Evidence

- `dotnet run --project Tests -c Release` passed 44 groups. Compared the same seeded walk with the lantern equipped and put away, including a routed destination followed by direct steering. Checked private storage, exchange, a departing carrier, salvage, a full pack and restore.
- `Tools/unity-batch.sh` with `ValleyBuild.Mac` and `-valleyProof` logged “VALLEY lantern equip and recovery passed” and “VALLEY PASS 42” at 390×844 and 844×390. Reviewed the [offer](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternOffer.png), [receipt](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternFound.png) and [equipped pack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternPack.png).
- `openspec validate --all --strict` passed 44 items. `python3 Tools/check-openspec.py origin/main` and `python3 Tools/valleys.py --check` passed.
- Physical phone and WebGL play remain unverified. Can a first-time visitor find the second action and recognise the extra scouting distance without a tutorial?
