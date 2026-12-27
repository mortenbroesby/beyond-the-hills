- [x] 1. Capture the original carry and reproduce the automatic fishing restriction in tests.
- [x] 2. Support timed pulls, automatic delivery, view changes and restore with regression coverage.
- [x] 3. Expose the card only while playing Runa and preserve cancellation and timber work.
- [x] 4. Correct the trout carry, compare multiple views and inspect portrait, short landscape and desktop.
- [x] 5. Document controls and verification, validate coverage and run the simulation and player checks.

## Verification · 27 December 2026

“I want to join Runa’s cast without cancelling her work.” While following her, wait for the bank and press Reel on the cue. Taking over stops village help. Stop ends the repeating order. Switching from Village follows her existing help trip.

- `dotnet run --project Tests -c Release -- --banks` initially failed at “Join automatic fishing”. The focused checks and full Release suite passed after implementation. Matched missed and unattended casts both finish in 160 ticks. A successful pull subtracts 20 ticks, with one catch and one practice increment. Checked cancellation, delivery, repeated work, role handoff and checkpoint recovery.
- [Mac proof player](../../../README.md#build-and-check) with `-valleyScenario village-help` and `reeling` passed at 390×844, 844×390 and 1440×900. Helping shows the Reel and Take over buttons over the pack to the right of the joystick. RepeatPull shows a successful pull without stopping the order. The Village view has no Reel button. A spent attempt stays spent through both checkpoints and the trip back into Runa view.
- `dock` at 390×844 showed the joystick fixed at the lower-left safe edge in SoloRest, SoloDrag, SoloRelease, FoundedRest, FoundedDrag and FoundedRelease. Timber keeps its own Take over action.
- `carry-fish` at 1000×850 reproduces the original long reach and gives four matching views (Trout3–6). The new pose supports a distinct forked tail and silver flank close to Runa’s torso. Eight stride samples check reach and both palms against the fish. The final step verifies delivery and release. `trout` covers the hut worker. `fishing-hands` checks the rod and equipment.

These are scripted controls in Mac windows. Physical touch and Web were not tested. No deployment. One question remains for playtesting. How does the closer grip read at the zoom used for ordinary play?
