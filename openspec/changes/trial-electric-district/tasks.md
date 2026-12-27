- [x] 1. Check scenario layout, local power, interruptions, ordinary isolation and stock before implementation.
- [x] 2. Add the district with working hydro, evening lights, powered food work and refrigerated reserve.
- [x] 3. Render the trial equipment and compare powered, disconnected and restored states.
- [x] 4. Explain the trial and test controls, player layouts and normal play. Record checks and adoption questions.

## Trial evidence

- Initial failing simulation check expected a district API. Added EnergyChecks for a calm night, separated poles, breaker isolation, meter reads, recovery and spoiled catch. VillageScenarioChecks follows actual employees, batch costs, output and interrupted drives. Ran `dotnet run --project Tests -c Release`.
- Ran ValleyBuild.ProofMac with district at 390×844, 844×390 and 1440×900. Checked the river wheel, mill and oven drives, warehouse condenser, three family homes and ten pole lamps. The District controls stay inside Power grid. Find equipment returns to the selected location. At night, Test blackout extinguished lamps, ground light and family windows. Five seconds reduced the buffer to 1.5 hours. Restore power resumed cooling. Only one transfer of four fish succeeded.
- Ran scenarios at 390×844 and 1440×900 including Retry, checkpoint and return to ordinary play. Ran dock, electric-works and power-view at 390×844. The lower-left joystick stayed beside the action row before and after founding across rest, drag and release.
- Ran `python3 -B Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. Window sizes do not verify physical touch. No Web run or deployment.
- Open decision for the owner after playing the trial — should the river output, lighting loads, drive speed or two-hour sample become part of ordinary play? The quarry remains excluded.
- Review regression in EnergyChecks.RiverOnly failed before the shared equipment guard and passed after it. Removing all turbines and yard machines now retains both river-fed motor indicators and the staffed processing boost.
