## 1. Opening
- [x] 1.1 Restore title-only rendering and compare against the original.

## 2. Field
- [x] 2.1 Strengthen ready actions and shortcut artwork, retaining secondary styles.
- [x] 2.2 Verify packaged entry, play, interaction states and safe edges. Record limits.

The title region of SatinMenu.png pixel-matches 39975afb. All rows below the opening still match 07432de5. The journey and landscape Back keys keep a flat surface.

## Verification
- Regenerate artwork with `node Tools/satin-menu.cjs --field`. The Cook proof requires the badge inside the ready button and checks the eight-unit margins and two-unit pressure inset.
- Ran `dotnet run --project Tests -c Release` and `dotnet run --project Tools/SimulationProperties -c Release -- 1739`. Built with `ValleyBuild.ProofMac` and simulated phone insets. All 19 final runs passed. Replay using `-valleyScenario` with the following fixtures.
  - 390×844 and 844×390 — touch-kit, phone, gem-mine, dock, satin-menu and mine-header.
  - 390×844 — reeling and targets. 320×568 — phone.
  - 1280×720 — targets, touch-kit, phone and satin-menu.
- Inspected rest, drag and release before and after founding in both phone orientations. The joystick stays at the lower left. See [field and menu captures](../../../art-direction.md). The smaller portrait still shows the turnip and destination. The initial badge check could match Pack, so the final run checks Cook specifically.
- Owner review remains open on the ready action styling. No physical iPhone test or fresh WebGL run.
