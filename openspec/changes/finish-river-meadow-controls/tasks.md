## 1. Complete the phone composition
- [x] 1.1 Check the letter and work layout with player input targets.
- [x] 1.2 Refine the phone field and pack hierarchy.
- [x] 1.3 Review packaged views, cancellation, restore and desktop behaviour.
- [x] 1.4 Compare pressed, selected and focused states and correct optical padding.
- [x] 1.5 Audit frame gutters on other routes and verify the shared service and neighbour margins.

## Verification

Built with `ValleyBuild.ProofMac` against 908e6e88 plus this change. The original notification failed the new one-row assertion. The final build passed 18 packaged `-valleyScenario` runs. Phone layouts use simulated insets.

- 390×844 and 844×390 — `touch-kit`, `dock`, `phone`. Compare [rest](../../../captures/MeadowControls/Rest.png), [Cook held](../../../captures/MeadowControls/Held.png) and [wide](../../../captures/MeadowControls/Wide.png). The lower-left movement base stays at the safe edge during drag and release. The service and [neighbour](../../../captures/MeadowControls/Picked.png) rows have six layout units either side. The Cook proof also checks the four-unit inside rim in local coordinates and switching from pointer to keyboard focus. The frame still blocks map input between buttons.
- 390×844 — `friends`, `kit-ui`, `actions`, `mail`, `satin-menu`, `drawers`, `lantern`, `forge`, `role-tab`. Checked [Settings focus](../../../captures/MeadowControls/Settings.png), [equipment](../../../captures/MeadowControls/Pack.png), [stack selection](../../../captures/MeadowControls/Stack.png), [empty slot](../../../captures/MeadowControls/LastSlot.png), Split cancellation, role changes and the journal.
- 320×568 — `phone`. 1280×720 — `touch-kit` and `recovery`. Includes fresh River Meadow, staged work and same-build recovery.
- The runs produced 211 phone PNGs. The capture diagnostic reported no horizontal gap below four units for direct game and mail plates centred within game frames on the same art layer. Custom controls, scroll children and full-screen overlays require visual inspection. This is sampled coverage.
- `dotnet run --project Tests -c Release` and `dotnet run --project Tools/SimulationProperties -c Release --no-restore` passed. A current WebGL export and physical phone reach remain untested.
