- [x] 1. Default to free play and remove lesson restrictions on world actions.
- [x] 2. Add opt-in role lessons, dismissal, saved state and re-entry.
- [ ] 3. Check simulation, phone and mouse play, restore and role-specific captures.
- [ ] 4. Owner playtest of pacing and readability.

## Verification

- Game code at `162553f` includes the 24-slot backpack and six quick slots from #17. The subsequent release workflow merge changed no game assets. Decisions 01, 04, 08, 27 and 30.
- `dotnet run --project Tests -c Release` passed 33 groups. Across all three difficulties on all three maps, day-one fishing survived starting and dismissing a lesson and restoring the save. Residents then walked without first gathering seeds.
- Unity 6000.3.31f1 `ValleyBuild.Mac`, then `-valleyProof` at 1280 × 720 and 390 × 844, both logged `VALLEY PASS 0`. Cases 377–383 cover free play, casting, starting a lesson, page recovery, dismissal, exploration and both role choices. Skipping the full village guide left camp unbuilt and all three planks in stock. The suite also checked foreign-build rejection, direct harvest at four bearings and the six quick slots. Portrait used a Mac window.
- [Role choice](../../../captures/ChooseRole.png) · [Free play](../../../captures/FreeResident.png) · [Walking lesson](../../../captures/ResidentWalk.png) · [Resident fishing](../../../captures/PortraitResidentLesson.png) · [Village](../../../captures/PortraitVillageLesson.png) · [Tutorial menu](../../../captures/PortraitTutorials.png)
