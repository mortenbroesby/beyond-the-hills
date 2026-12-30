## Work
- [x] 1. Tune the outdoor touch response without changing keyboard or simulation.
- [x] 2. Refine the anchored dial and give the player pace feedback.
- [x] 3. Verify movement, reset and the full HUD in packaged phone and desktop layouts.

## Verification

Built with ValleyBuild.ProofMac on 5dea56f3 plus this change. Started a fresh River Meadow as Runa. Passed runa-pace, dock, chest-scale and river-opening at 390×844, 844×390 and 1280×720. The scripted 60 Hz pull walks before running, holds a 46 unit drag at walking speed, reaches 1.1 tiles in five ticks at full stretch, then checks stopping, panning, keyboard, easing off, reversal and centring. Same-build save and foreign checkpoint rejection remain covered.

The [32-frame sequence](../../../captures/Joystick/Pace.gif) samples the packaged player every 50 ms. Rechecked runa-stride and runa-pace at 390×844 after adding the proof dial to the sequence. Compare [rest](../../../captures/Joystick/Rest.png), [walk](../../../captures/Joystick/Walk.png) and [run](../../../captures/Joystick/Run.png). The base stays in the lower-left saddle [after founding](../../../captures/Joystick/Founded.png), at the safe edge on [landscape release](../../../captures/Joystick/Landscape.png) and off the [desktop](../../../captures/Joystick/Desktop.png). Check stretch comfort and timing on a physical phone. These were scripted gestures on Mac, without local WebGL playback.
