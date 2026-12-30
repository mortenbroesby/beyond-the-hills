## 1. Player interfaces

- [x] 1.1 Fit the Field kit and inspect anchored movement and actions.
- [x] 1.2 Fit the illustrated pack and verify end-to-end scroll, selection and actions.
- [x] 1.3 Show live sawmill information and check its controls.
- [x] 1.4 Illustrate the arrival and verify mail choices.
- [x] 1.5 Inspect player evidence at phone and desktop sizes and run strict checks.

## Verification

With River Meadow #530 integrated, the packaged Mac player passed dock, kit-ui and mail at 390×844, 844×390 and 1280×720. The role-tab and targets scenarios also passed at 390×844. Reviewed idle, drag and release frames in both phone orientations, the founded contextual controls, the compact solo controls, Signe’s arrival, a working sawmill and the pack at both ends. The pack proof exercises wheel and thumb scrolling and selects slot 24. No simulation changes.

Ran python3 Tools/check-openspec.py origin/main and openspec validate --all --strict. Physical touch and WebGL remain untested in this pass. Owner review of the fitted controls in motion remains open.

## 2. Phone joins

- [ ] 2.1 Align the clock and navigation, fit the smaller Village and Runa faces and preserve role gestures.
- [ ] 2.2 Ease the joystick shoulder into the Field kit and inspect packaged portrait, landscape and desktop views.

## 3. Focused controls

- [ ] 3.1 Match focus feedback to both role faces and shared screen and satin actions.
- [ ] 3.2 Inspect focus transfer in packaged views and verify unchanged gestures and commands.
