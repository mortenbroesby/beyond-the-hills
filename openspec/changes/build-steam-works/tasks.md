## Steam works

- [x] 1. Add failing simulation checks for fuel, connections, adapters and restore.
- [x] 2. Implement all three yards, real hauling, finite local power, drive work and recovery.
- [x] 3. Model and animate the B buildings, links and workshop adapters.
- [x] 4. Integrate placement and operating controls with costs, status and safe cancellation.
- [x] 5. Exercise the packaged player and inspect desktop and phone layouts.
- [x] 6. Run simulation, coverage, strict validation and review. Document results and limits.
- [ ] 7. Owner evaluates in-game visuals.

### Verification

- Simulation checks passed with `dotnet run --project Tests -c Release`, including fuel accounting, adapters and recovery. Release SimulationProperties and the six VillageLab checks passed.
- Built `ValleyBuild.ProofMac`. The `steam` journey passed at 1260×800, 390×844 and 844×390. Verified ordered delivery, supply to a wire order, both adapter controls, following links and restoring state. Inspected the pipe, drive and workshop captures. The `steam-film` journey captured three staged loads over 144 frames.
- Mac regression journeys passed for utility-yards, wind-power, power-poles and builder-book in both phone orientations for the build menu. Reviewed the cumulative diff and checked OpenSpec coverage and strict validation.
- Phone sizes are Mac windows. Physical touch and a fresh WebGL candidate remain untested. Links are automatic and can cross scenery. Owner review of the silhouettes and mechanism motion remains open.

### Side connections and Steam village

- [x] 8. Replace rooftop connections on steam and drive routes with side fittings and check player captures from multiple angles.
- [x] 9. Test and build a staffed steam scenario, expose it in Settings and verify menu selection, loads and safe return.
- [x] 10. Verify three further workshop adapters, their side bearings, power demand and manual fallback.
- [x] 11. Check twin boiler costs, delivery, capacity, model, recovery and temporary village access.
- [x] 12. Verify visible pressure exhaust, stopped and reduced motion states and the powered forge crank.

### Follow-up evidence

- The windmill exclusion test failed against the earlier adapter list. After removal, Release Tests with `--steam` and `--feeder` confirmed exactly five connected workshops after restore, no windmill link or installation, active mechanical and electric loads, three additional drives and twin capacity. The full suite, SimulationProperties and VillageLab passed before the windmill exclusion.
- Packaged Mac `scenarios` and `steam` passed at 1260×800, 390×844 and 844×390 including trial exit, normal save isolation, Runa, all five adapters, twin upgrade and restored stock. Reviewed Scenarios within the settings frame, lower boiler controls and the attached Runa joystick. Battery and yard controls also passed `utility-yards` and `wind-power` before the windmill exclusion.
- Mac `forge` checked the steam crank at lift and impact through completed delivery. `steam-film` captured 144 frames across the generator, sawmill and quarry. Compared TwinBoiler and TwinReduced with exhaust on and off. Automatic connections can still overlap scenery. Physical phone and fresh candidate WebGL checks remain open, along with owner visual review.
