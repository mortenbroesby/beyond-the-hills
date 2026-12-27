## Vault boss
- [x] 1. Check source, licence, mesh and weighted import reproducibility.
- [x] 2. Verify articulated movement and distinct windups in the packaged game.
- [x] 3. Check restore, exit, ordinary encounters and phone framing.
- [ ] 4. Owner review of boss silhouette and animation.

## Verification

- Base deae4c0. [Source, CC0 licence and import](../../../README.md#art-and-sound-sources). Ran `python3 Tools/rig_warden.py /tmp/boss.glb` twice with byte-identical output. Checked 14,010 vertex weights sum to 255 each, all 12 bones contribute and the 1,195 sampled club vertices carry full grip weight.
- The packaged test first failed on the old model with “Missing textured warden rig”. Built Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `ValleyBuild.Mac`. The first trial faced away during a quake and hid the club under the landscape HUD. Aim now uses Runa for quakes and the camera frames both combatants during the wager.
- `-valleyScenario vault` passed at 390×844 and 844×390 including pose restore, reduced motion, defeat and exit. `-valleyScenario troll-cave` passed at 390×844. [Portrait quake](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VaultQuake.png), [landscape club](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VaultClub.png) and [100 consecutive player frames](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VaultWarden.gif) at 560×540. The six-second GIF is silent. Runa stands still to demonstrate both hits.
- Physical phone and WebGL remain untested. Does the boss read clearly enough at phone scale?
