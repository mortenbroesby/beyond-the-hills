## Context

Runa uses Traveller and a baked GLB. Other outdoor adults use ResidentSkin and WalkingRig. Their scaled sibling transforms are unsuitable as hierarchical IK chains.

## Decisions

Keep the existing gait and grip targets. Use a separate Animator hierarchy to test two-bone constraints and head aim, then map solved positions to existing skin segments. Keep scale and clothing fixed. Render the same actions at the same camera, lighting and scale. Compare warmed wall time for identical pose submissions with and without graph evaluation, plus setup and object costs. Report limits separately from whole-frame performance.

## Risks / Trade-offs

Test reach, planted feet and gaze numerically and visually. Reject broken contacts or uncompensated per-person overhead. Preserve reusable proof inputs outside the game if the candidate is not ready. Compare Animancer only for an observed clip blending constraint. No new identity or broad rendering change without owner review. Keep temporary hooks out of normal players.

## Face study

Sample the face surface of the approved skinned Runa mesh. Fit lip contours in surface coordinates and follow the same deformation at every exported frame. Test matched light at close and gameplay sizes, preserve the mesh budget and never overwrite the shipped asset for this review.

## Paintable material amendment

Per owner direction use separate editable colour and grayscale height artwork for Runa instead of extra lip geometry. Derive a tangent normal map, bind the coordinates in the neutral frame and keep them stable through motion. Reuse resident lighting and compare to the untouched model.

## Modular comparison

Use only the CC0 Standard kits, verify both included licenses, compare the non-legacy joint names and rest frames and fit only the visible base head under hair and clothing. Use a separate local viewer for asset selection. Keep downloads, viewer dependencies and non-game mockups out of the shipped game. Distinguish viewer and player evidence.

## Whole cast and heads

The owner wants replacement across the human cast including Runa, and rejected the kit faces. Keep the reusable clothed rigs for the study, discard their faces, and attach original heads to the head joint. Use the existing portrait sheets and the editable high-resolution sculpt as starting points. Check shoulders, wrists and head seams and distinguish approval of a visual direction from a production migration. Keep the actual game on its current cast while the look is under review.

Compare three original Runa heads on the same outfit with matched lighting and camera. Vary facial proportions, features, complexion and expression. Keep the existing sculpt export reproducible.
