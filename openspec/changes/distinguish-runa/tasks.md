- [x] 1. Add pose and four-bearing proof for the on-foot hero.
- [x] 2. Build the cloak, braid and gear on the shared rig and check the portrait.
- [x] 3. Check both player layouts, strict validation, coverage and the visual references.
- [ ] 4. Owner recognition check at normal phone zoom.

## Evidence at 3b7b282

The Unity Mac check failed on the original mesh with “Missing travelling cloak”. With the new wardrobe, `Tools/unity-batch.sh` using `ValleyBuild.Mac` and `-valleyProof` logged “VALLEY travelling cloak, carrying and tending passed” and “VALLEY PASS” at 844×390 and 390×844. The automated test samples the hem, settling and load grip. Reviewed [four bearings](../../../art-direction.md), the [portrait layout](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaPortrait.png), [adventure map](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroOrders.png) and hall after checkpoint restore. The same constructor supplies rooms. No separate indoor capture of Runa.

`openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed. [PR #50](https://github.com/mortenbroesby/beyond-the-hills/pull/50) includes simulation and replay checks. Physical phone and WebGL recognition remain open. Can you pick her out at the hall before looking at the nameplate?
