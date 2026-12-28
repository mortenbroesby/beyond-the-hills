- [x] 1. Reproduce opening work and household travel with simulation checks.
- [x] 2. Split bounded food work across eligible neighbours and validate recovery.
- [x] 3. Stagger travel and verify daily routines.
- [x] 4. Check regression suite, packaged play and record limitations.

## Evidence

- Decisions 19, 27 and 28. Seed 9 at four seconds originally showed four residents visiting, one in construction and one foraging. The established start was replaying move-in visits for every existing cottage resident.
- The same opening now shows separate construction, harvest, berry and bank jobs by second four, with no goods credited yet. Seed 9 Normal trace at 29 seconds had six root servings, two berries and two fish in the hall. Runa can still help separately.
- Ordinary dispatch runs first. From 07:00 until 15:00, one free adult per second may start a trip. Stop at one root serving per resident, half a berry or fish per resident (berries round down and fish up, both capped at four). Whole crops can overshoot. No automatic replanting. The two founders in a Runa start use available sources after hall construction and have no pre-planted communal beds.
- Tests/ProvisionChecks.cs checks both difficulties, both planning choices in Village, Runa founding, reserved builders, private beds, resumed deliveries and staggered night shifts. Tests isolating personal catches, greetings and walks now reserve workers or stock the kitchen. The Lantern story waits for Erik to return.
- The automatic farmer shortage test caught early waking outside founded villages. Restricted staggered wake-up to open neighbourhoods and reran dotnet run --project Tests -c Release -- --root-crops successfully.
- dotnet run --project Tests -c Release passed. At day 13 in the first-hour runs, Easy and Normal each recorded 6/6 fed under direct control and 15/15 with a planner. Solo remained independent.
- ValleyBuild.ProofMac passed quick-village at 390×844, 844×390 and 1280×720. Portrait place-hall, meadow, recovery (rejected foreign build and restored current save) and first-gathering passed. Simulated task traces establish concurrent work. Packaged checks cover the player journeys, not subjective crowding in every layout. Web and physical devices were not tested.
- Owner playtest remains open for the size of the reserves and whether the stagger feels natural.
