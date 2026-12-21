## Delivery
- [x] 1. Audition and credit a reusable source.
- [x] 2. Integrate and verify the repeatable warning mix.
- [x] 3. Check playback and mute in the packaged cave.
- [ ] 4. Owner listens for the desired character.

## Verification
- Auditioned the original synthetic call and two mixes of [qubodup’s CC0 excerpts](../../../Tools/spider/README.md). Chose the slower screech with a late hiss. The [game cue](../../../Assets/Resources/SpiderHiss.wav) is 0.76 s at 24 kHz mono. Peak 23064 of 32767, RMS 5484 against 5445 previously.
- Compared all excerpts against the decoded preview. Running `python3 Tools/cave_calls.py` again reproduced the game audio byte for byte. Only SpiderHiss.wav changed among shipped sounds.
- Unity 6000.3.31f1 ValleyBuild.Mac passed on base caf0aff. Packaged troll-cave at 390×844 and 844×390 confirmed playback and silence on mute. Vault at 390×844 passed with the unmuted venom attack.
- WebGL and physical devices untested. Owner listening review remains open.
