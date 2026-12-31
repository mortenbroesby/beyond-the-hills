- [x] 1. Check direct pace against the old real-time baseline and preserve collision and clock behaviour.
- [x] 2. Implement boot input, gait feedback and keyboard control.
- [x] 3. Exercise release, interruptions, toggle and travel in packaged views and record evidence.

## Verification

Against 50491fbd. The new direct pace assertion failed before implementation. Release Tests passed both --runa-pace and the full suite. Three collision sweeps cover a full step. Lantern visibility and ruin checks use the same short distances as before.

ValleyBuild.ProofMac with VALLEY_PHONE_INSETS=1. River Meadow → Start as Runa. Passed runa-pace and dock at 390×844, 844×390 and 1280×720. The dock checks cover idle, drag and release before and after founding. Only the cap moves in its lower-left cradle on portrait and along the safe edge on landscape. No touch dial on desktop. The pace proof runs inland to avoid measuring a riverbank slide. It checks slow taps, cancellation, drag, double tap both ways, steering and keyboard displacement, stop, muted and active foot contacts, pan and save. Inspected runa-stride on portrait over 32 frames at 50 ms intervals. Some views cross a shrub. No physical input, WebGL or listening check. Remaining question is comfort of the 350 ms gesture on device.
