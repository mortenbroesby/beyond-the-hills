- [x] 1. Test cast forecasts, movement, recovery, control, wins and losses.
- [x] 2. Implement deterministic tracking and checkpoint validation.
- [x] 3. Add illustrated responsive play, input handling, player guidance and packaged proof.
- [x] 4. Validate simulation, layout, controls and ordinary fishing.
- [ ] 5. Owner feel and visual acceptance.

## Evidence

- Decisions 08 and 27. `dotnet run --project Tests -c Release -- --angling` passed. Tests sample lift every four simulation ticks, land all four fish and verify constant input loss, expiry, cancellation, delivery, records, invalid progress and velocity, recovery in motion and automatic bank work. The initial silver trout timed out with sampled input, so its leg duration increased from 20 to 22 ticks.
- Full Release simulation passed including six Easy and Normal first-hour cases. ProofMac long-cast and reeling passed at 390×844, 844×390 and 1280×720. The scripted journeys check foreign-build rejection, restored fight, pause, lift, release outside the control, landing, lost fish, journal records and ordinary solo, village and recurring work.
- Reviewed Builds/Hour-{390,844,1280}-long-cast including Cast, Fight, Run, VillageLine, Lost, Landed and Records. Rechecked the shorter portrait instructions and countdown. The joystick stays at the lower left before and after the dedicated challenge. The focused panel hides unrelated controls.
- Packaged checks drive the input handlers on macOS. No physical touch or web playtest. Species tests use simulation, the packaged fight capture shows perch. Owner difficulty and visual feedback remain open.
