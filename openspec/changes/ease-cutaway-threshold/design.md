## Context

The walking HUD comparison shows a hard cut. The visitor is rebuilt facing the camera, with no stride. The outdoor follow camera can also move while the room is visible.

## Decisions

Transfer facing in the rotated building's coordinates, gait phase and weight. Align the return camera to the door. Reuse the building shader's screen coverage pattern for a quick opening from the sill. Keep the environment live, without a screen fade, still image or forced delay. Finish immediately for reduced motion. Clean up when the player reverses course or changes view.

## Risks

Check both buildings and multiple orientations. Look for an orphaned roof, a second visitor, interruption of movement or controls, and a visible jump in the camera or feet.

## Motion review

The first player frames showed the ridge hanging above an empty wall. Clear from the roof down instead, with a shorter feather. Reverse the same cut when leaving. Use the actual rotated sill anchor when returning and dispose the closing floor before opening a different destination.
