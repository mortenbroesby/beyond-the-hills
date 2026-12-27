## Context

Workers use ResidentRig.Pose. TravellingGear samples Runa frames. WalkingRig sets support and swing, and ResidentSkin applies the ordinary worker pose. Keep those as production controls. The owner rejected stock heads and has not adopted the study in #322.

## Goals / Non-Goals

Show Runa, Marta and Erik in a loop and compare faces, clothing, silhouette and stance. No live model replacement or blanket Animator cost.

## Decisions

Retarget upper body motion from the editable Runa master. Drive the feet with the existing support fraction, solve bends with measured lengths and keep a single skeleton vocabulary across outfits. Use independent head shapes on open anatomical topology. Let the mantle overlap the shoulders and move below its attachment. Measure reach and inspect more than a front still. Keep third-party source files external and record rights and exact inputs.

## Risks / Trade-offs

A viewer cannot establish Unity performance or all collisions. Review contact and garment fit before converting. An owner choice precedes production art and explicit approval precedes any merge.
Use separate core facial targets and an independent clock for blink and expression. Check a close motion loop for eye exposure and mouth distortion.
