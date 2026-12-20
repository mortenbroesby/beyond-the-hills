- [x] 1. Check card geometry, first and last choices, drag cancellation and reopening in the player proof.
- [x] 2. Replace the mixed-size controls with a scrollable set of uniform cards and preserve placement behaviour.
- [x] 3. Check both player sizes and refresh the menu captures and guidance.

## Verification

The packaged player checks equal card dimensions and scroll bounds, drag release without selection, wheel access to Warehouse, opening at the top again, and choosing Bridge without spending a plank. The pre-hall prompt and existing placement actions are unchanged.

- [Wide opening](../../../captures/Build.png) and [last row](../../../captures/BuildEnd.png)
- [Portrait opening](../../../captures/PortraitBuild.png) and [last row](../../../captures/PortraitBuildEnd.png)

Unity 6000.3.31f1 `ValleyBuild.Mac` and packaged `-valleyProof` passed at 1280 × 720 and 390 × 844. Inspected the first and last rows in both layouts. The gestures use synthetic pointer events. Physical touch feel remains unverified.
