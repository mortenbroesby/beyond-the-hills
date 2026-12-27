## 1. Housing and lanes
- [x] 1.1 Exercise mixed occupancy, access and working streets.
- [x] 1.2 Arrange both scenarios with the original workloads.
- [x] 1.3 Verify simulation, saves, stress and playable captures.

## Verification

- Decisions 08, 18, 19 and 30. Passed `dotnet run --project Tests -c Release` and focused VillageScenarioChecks.Run including occupancy, roads, gate access, project completion and food deliveries.
- ValleyBuild.ProofMac scenarios passed at 390×844, 844×390 and 1280×720. Inspected Buildingrush and BuildingrushFields. The two sides of the street face each other. The square opens off the hall. The portrait crowd proof passed including 180 simulated seconds and the separate checkpoint. Inspected CrowdMorning and CrowdReload. Rebaseline performance before comparing changes to the old sixteen-home scene.
- Separate issue outside these two starts. The optional growth proof stopped at “Save before last welcome”. Replayed its Easy seed 7 opening with planning, square at (0,3), goal 32 and daily invitations using the simulation before and after the patch. Identical resident and bed counts through step 65, including 30 residents at step 28 instead of the expected 31. Investigate food and arrivals in the ordinary mayor run separately. No proof thresholds changed.
- Physical phone and Web remain untested. Owner review of the new neighbourhood is pending.
