## Painted visit
- [x] 2.1 Replace walking with direct interaction, responsive framing and phone panning.
- [x] 2.2 Verify six gifts, gem barter, clues, planting, checkpoint validation, repeat visit and exit paths.
- [ ] 2.3 Check the packaged player, absence of movement controls, ordinary title and Web interaction, document limitations.

## Evidence

- `dotnet run --project Tests -c Release` passed. A further `-- --gem-mine` run verified actual planting of all six varieties, the ordinary seed cost, initial progress and rejection of unearned unlocks.
- `ValleyBuild.ProofMac` with `-valleyScenario red-door` passed at 390×844, 844×390 and 1280×720. The journey enters through the ruins, mines quartz, examines a wrong object, drags the painting, chooses the kettle, takes the gift, cancels and then confirms a paid restock, exits through the painted door, revisits and returns home. Full frames show the joystick before entry and after leaving, with none in the shop. The gallery was checked at phone width. Physical phone and owner acceptance remain open.
