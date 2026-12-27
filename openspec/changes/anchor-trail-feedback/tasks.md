- [x] 1. Reproduce the gap, quiet entrance and separate spear movement.
- [x] 2. Dock passive messages and inspect three layouts with controls.
- [x] 3. Check cave music through entry, encounters, mute and exit.
- [x] 4. Verify the spear pose across the action and preserve mining.
- [x] 5. Document evidence, run strict validation and coverage.

## Verification · 27 December 2026

“I want to see what Runa is doing without covering the walk home.” At 94e72eb9 the entrance check required the ordinary playlist. The new checks on the old player found a separate 72-unit toolbar and a walking wrist at (0.12, 0.58, 0.01) against a spear origin at (0.14, 0.63, 0.12). The thrust also slid the weapon independently by up to 0.32 units.

Built the [packaged Mac player](../../../README.md#build-and-check) with Unity 6000.3.31f1 and `-executeMethod ValleyBuild.ProofMac`. Use `-valleyScenario` with these cases and a fresh `-valleyProof` folder.

- `carry-fish` passed at 390×844, 844×390 and 1440×900. Trout4 shows the status above two occupied slots in one bottom-right panel. Trout6 fills six slots. On portrait the stick sits directly above the full bar and stays at the lower-left edge with two slots. Delivery still completes.
- `dock` and `targets` passed at 390×844. Checked SoloRest, SoloDrag, SoloRelease, FoundedRest, FoundedDrag and FoundedRelease for the anchored base and moving thumb.
- `troll-cave` passed at 1000×850. CaveEntrance and TrollGuard retain the health rules. Checked the playing audio source and levels on entry, in combat, after combat, on mute and resume, on title and after retreat. Checked wrist distance at entry, guard and through ten steps of counter and recovery.
- `fishing-hands` passed at 844×390. Compared Sharpened ash spear, Stride, Guard, Extend, Point and Recover. The spear measures 1.556 times standing height with a 0.022 shaft diameter in model units. The hand extends forward and returns to rest. The rod and other equipment still pass. `copper` at 390×844 passed the pickaxe and save checks.
- `openspec validate --all --strict` and `python3 -B Tools/check-openspec.py origin/main` passed.

Scripted controls on Mac only. Physical touch, Web and listening through speakers remain untested. Does the looping track suit long exploration sessions?
