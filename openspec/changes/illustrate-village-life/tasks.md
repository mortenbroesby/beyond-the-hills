- [x] 1. Extend player proof for schedule access, authority and actions.
- [x] 2. Implement scrolling People and leadership controls.
- [x] 3. Illustrate the schedule and campfire recipes.
- [x] 4. Check simulation and packaged player flows in portrait, landscape and desktop.
- [ ] 5. Owner visual acceptance.

## Verification

- Decisions 04, 19 and 27. Release simulation passed via `dotnet run --project Tests -c Release` including Easy and Normal first-hour cases for solo, manual and mayor play.
- ProofMac toolbar, mayor, meadow-map and dock all passed at 390×844, 844×390 and 1280×720. The roster test drags, opens and closes Free time, scrolls by wheel and selects the last resident. Runa can open the schedule from People. Appointed and paused mayor checks cover read-only access. Manual hours persist on restore. The dock run covers foreign-build rejection and cooking one serving of each recipe before eating porridge.
- Inspected Builds/Hour-{390,844,1280}-{toolbar,mayor,meadow-map,dock} including People, MayorProfile, PlanningPause, MayorTime, FreeTime and FireMenu. The roster fits five complete rows. The camp menu stays anchored to the bottom. Checked Solo and Founded joystick rest, drag and release in the phone layouts.
- Input checks use the packaged macOS proof and simulated gestures. Browser, physical touch devices and owner visual acceptance remain open.
