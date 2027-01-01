## 1. Interaction feedback
- [x] 1.1 Exercise a held control, disabled action and the Pack arrival path.
- [x] 1.2 Bind feedback to the active key and distinguish unavailable controls.
- [x] 1.3 Add stationary Pack arrival and selection response with reduced motion.
- [x] 1.4 Verify packaged layouts, simulation and evidence.

## Evidence

Built with `ValleyBuild.ProofMac` against 716ee5d4 plus this change. The new Cook assertion failed before implementation. Twelve packaged `-valleyScenario` runs passed on the final build. Phone layouts used `VALLEY_PHONE_INSETS=1`.

- `touch-kit` at 390×844, 844×390 and 1280×720. The scripted pointer checks three horizontal positions and holds Cook at the centre. Compare [rest](../../../captures/ButtonFeedback/Rest.png), [hold](../../../captures/ButtonFeedback/Held.png), [wide](../../../captures/ButtonFeedback/Wide.png) and [recipes](../../../captures/ButtonFeedback/Recipes.png). The lower-right action stays grouped opposite the anchored dial on phones. Desktop has no dial. The Pack check covers the selected four-stone stack, available Split, cancellation and reduced motion.
- `kit-ui` and `dock` at 390×844 and 844×390. Scroll capture, empty slot, crafting, joystick drag and release before and after founding. See [axe](../../../captures/ButtonFeedback/Pack.png), [stack](../../../captures/ButtonFeedback/Stack.png) and [empty slot](../../../captures/ButtonFeedback/LastSlot.png).
- `phone` at 320×568 and 1280×720, `interface-motion` and `satin-menu` at 390×844 and `recovery` at 1280×720. Includes the public River Meadow opening and staged scenarios.
- `dotnet run --project Tests -c Release` and `dotnet run --project Tools/SimulationProperties -c Release --no-restore` passed. No physical iPhone or new WebGL export. Check drag-off cancellation, thumb occlusion and rapid presses on device.
