## 1. Field navigation
- [x] 1.1 Exercise the new navigation contract in the player proof.
- [x] 1.2 Implement stable touch shortcuts and explicit contextual work.
- [x] 1.3 Connect real planning, personal and village routes and check return paths.
- [x] 1.4 Verify simulation, packaged journeys and layouts. Update guidance and evidence.
- [ ] 1.5 Owner reviews the phone presentation and reach on device.

## Verification

The new field check failed on the previous controls. The packaged Mac player built with `ValleyBuild.ProofMac` passed the following `-valleyScenario` runs, using `VALLEY_PHONE_INSETS=1` for phone layouts.

- `phone` at widths 320, 390, 844 and 1280. Check [fishing](../../../captures/FieldNavigation/ReadyBank.png), [harvesting](../../../captures/FieldNavigation/ReadyCrop.png) and [landscape](../../../captures/FieldNavigation/Landscape.png).
- `dock` at 390 and 844, plus `place-hall`, `work-menu`, `field-kit` and `boulders` at 390. Compare [arrival](../../../captures/FieldNavigation/MeadowArrival.png), [building](../../../captures/FieldNavigation/CampChoices.png), [Overview](../../../captures/FieldNavigation/Overview.png) and [Ledger](../../../captures/FieldNavigation/Ledger.png).
- `recovery` at 1280. Both `dotnet run --project Tests -c Release` and `dotnet run --project Tools/SimulationProperties -c Release --no-restore` passed after locked restore of the property suite.

WebGL support was unavailable in the local Unity installation. On a real phone, try finding Gather with no target, harvesting with hints off and reaching Build with a letter open. Does the letter obscure too much of the field?
