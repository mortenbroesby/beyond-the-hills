## Context

The [rig](../../../Assets/World/ResidentRig.cs) uses a common radial resolution for all parts. The template stops at 1.5 device pixels per CSS pixel. Building roofs and later construction stages must stay aligned.

## Goals / Non-Goals

Preserve the recognisable cast and Nordic materials. Improve silhouettes, hair, facial expression, clothing and joinery. No change to occupied land, costs or interaction.

## Decisions

Spend vertices on the head and large contours. Use continuous curves for small features, garment seams and hair. Keep textile shading anchored to the rest pose. Raise the roof line modestly, preserving door thresholds and the waterline. Allow denser phone rendering with an upper pixel budget for larger displays.

## Risks / Trade-offs

Avoid shimmer at district zoom. Bound resident geometry and check the same walking poses and boot contacts. Compare actual phone-shaped and wide views, including reduced motion and cargo.
