## Delivery
- [x] 1. Check boss sounds, pause, mute and restore in a packaged proof.
- [x] 2. Add generated clips and tint the boss and club without changing the simulation.
- [x] 3. Check both orientations and provide a sound preview.
- [ ] 4. Owner colour and mix review.

## Verification

- Base 3045793. The first Mac proof failed on missing WardenBellow. Regenerated the four new WAVs with `python3 Tools/cave_calls.py` and verified the original four remained unchanged.
- Unity 6000.3.31f1 ValleyBuild.Mac, `-valleyScenario vault` at 390×844 and 844×390 and `-valleyScenario troll-cave` at 390×844 passed. Checked active playback, Nature mute, paused restore, attack poses, one spear hit and return to base. The recovery proof rejected a different build and restored the current one.
- [Quake](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VaultQuake.png) and [club](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VaultClub.png). The [six-second preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VaultWarden.mp4) pairs 100 rendered frames with the boss clips at gain 0.62, using playback frames 0, 29, 51, 74, 88 and 94. FFmpeg decoded both tracks with peak audio at -5.6 dB. It excludes other sounds and is not a recording of device output.
- Physical phone and WebGL untested. Check the mix with ambient sound on phone speakers and review the club and hide colours.
