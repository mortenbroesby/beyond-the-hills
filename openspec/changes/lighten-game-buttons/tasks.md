## 1. Light buttons
- [x] 1.1 Audit the common and custom controls including the mine.
- [x] 1.2 Regenerate flat faces and align custom controls and feedback.
- [x] 1.3 Check rendered journeys, state changes, anchoring and navigation. Record limitations.
- [x] 1.4 Verify school attendance changes and the shared tavern activity in the room controls.

## Verification · 2 January 2027

Reviewed the panel, trail and inn routes, shared buttons, direct action targets, grouped dialogs, village controls, inspector keys and menu atlas. Retained the illustrated world, inventory, book tabs, dialogue and pace dial. Their selection, progress and scroll affordances serve different purposes from command faces.

- Regenerated with `node Tools/satin-menu.cjs`, then with `--controls` and `--inspector`. Sampled the solid interiors of six shared and inspector PNGs. Each now has one colour. Nominal text contrast is 10.55:1 for ivory on midnight, 12.83:1 for ink on honey and 7.33:1 for inspector warning text. These are palette calculations.
- Compare [Cook at rest](../../../captures/MeadowControls/Rest.png), [held](../../../captures/MeadowControls/Held.png), [Pack](../../../captures/MeadowControls/Stack.png), [empty slot](../../../captures/MeadowControls/LastSlot.png) and [workshop](../../../captures/MeadowControls/Workshop.png). Verified keyboard focus, Split then Cancel and no cooking on press. The lower-left joystick stayed at the safe edge at rest, during drag and on release before and after founding in portrait and short landscape.
- [Underground](../../../captures/MeadowControls/Mine.png) and [wide](../../../captures/MeadowControls/MineWide.png) keep the kit opposite steering. Checked six mine levels, excavation, ladders, map, pause, recovery and return. Checked the [quarry](../../../captures/MeadowControls/Quarry.png), [shop](../../../captures/MeadowControls/Visit.png), [payment](../../../captures/MeadowControls/Offer.png) and [trading](../../../captures/MeadowControls/Filled.png). Locked drawers still explain their requirements.
- The school test reproduced a single-worker status. A capture then exposed a furniture hint masking attendance. Verified the rendered [school label](../../../captures/MeadowControls/SchoolThree.png) with three and then two scholars after reload, and [both tavern guests](../../../captures/MeadowControls/Guests.png). The 3D school still depicts one worker. This pass only changes the UI.

## Packaged checks

46 distinct scenario and viewport combinations passed across local ProofMac builds via `Tools/unity-batch.sh`, `VALLEY_PHONE_INSETS=1` and `-valleyScenario`. Includes both start flows and development fixtures. Reran the affected journeys as findings were fixed. The last room revision reran knowledge and hearth in portrait and landscape, plus village-rooms, mine-header and touch-kit in portrait.

- 320×568 — `mine-header`, `phone`
- 390×844 — `actions`, `builder-book`, `building-taps`, `copper`, `dialogs`, `districts`, `dock`, `drawers`, `forge`, `friends`, `gem-mine`, `halltrade`, `hearth`, `kit-ui`, `knowledge`, `lantern`, `ledger`, `mail`, `mine-header`, `phone`, `red-door`, `reeling`, `role-tab`, `satin-menu`, `scenarios`, `storage-ui`, `targets`, `toolbar`, `touch-kit`, `village-choices`, `village-rooms`, `work-menu`
- 844×390 — `dock`, `gem-mine`, `hearth`, `knowledge`, `mine-header`, `phone`, `touch-kit`
- 1280×720 — `mine-header`, `phone`, `recovery`, `targets`, `touch-kit`

`dotnet run --project Tests -c Release` and `dotnet run --project Tools/SimulationProperties -c Release --no-restore` passed. Checked v1.0 in the static web loading template at 390×844 and 844×390. Physical iOS, a fresh WebGL player and exhaustive combinations of game states are unverified. Next check is thumb comfort and legibility on device.
