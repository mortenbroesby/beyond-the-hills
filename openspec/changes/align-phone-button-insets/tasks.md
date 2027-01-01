## 1. Padding
- [x] 1.1 Assert all four visible margins and held rim offsets in the packaged proof.
- [x] 1.2 Align compact field groups, contents and Pack actions.
- [x] 1.3 Compare captures and verify gameplay, focus, cancel and recovery.

## Verification

- Built ProofMac with Tools/unity-batch.sh. The new Cook assertion failed on the previous spacing. It passed after centring the painted face. At 390×844 the face spans x148–373 and y697–750 inside x140–381 and y689–758. The held rim begins two pixels inside each edge.
- See [Cook](../../../captures/MeadowControls/Held.png), [wide](../../../captures/MeadowControls/Wide.png), [work and letter](../../../captures/MeadowControls/ReadyCrop.png), [neighbour](../../../captures/MeadowControls/Picked.png) and [Pack](../../../captures/MeadowControls/Stack.png). Split then Cancel returns to Pack. Move and Split stay unavailable on empty slots.
- With simulated phone insets, phone passed at 320×568, 390×844 and 844×390. Both larger phone layouts passed dock, touch-kit and kit-ui. Solo and founded joystick bases stayed at the lower-left safe edge through rest, drag and release. Portrait also passed friends, role-tab, mail, satin-menu, actions and drawers. At 1280×720 touch-kit and desktop recovery passed.
- dotnet run --project Tests -c Release and dotnet run --project Tools/SimulationProperties -c Release passed. These checks cover packaged presentation and simulation. Confirm thumb comfort and browser scaling on a physical phone before acceptance.
