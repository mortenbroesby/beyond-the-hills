## Context

The [rig](../../../Assets/World/ResidentRig.cs) uses a common radial resolution for all parts. The template stops at 1.5 device pixels per CSS pixel. Building roofs and later construction stages must stay aligned.

## Goals / Non-Goals

Preserve the recognisable cast and Nordic materials. Improve silhouettes, hair, facial expression, clothing and joinery. No change to occupied land, costs or interaction.

## Decisions

Spend vertices on the head and large contours. Use continuous curves for small features, garment seams and hair. Keep textile shading anchored to the rest pose. Raise the roof line modestly, preserving door thresholds and the waterline. Allow denser phone rendering with an upper pixel budget for larger displays.

## Risks / Trade-offs

Avoid shimmer at district zoom. Bound resident geometry and check the same walking poses and boot contacts. Compare actual phone-shaped and wide views, including reduced motion and cargo.

## Owner correction

The first close-up retained exaggerated features. Use the adult proportions, fitted kerchief, braid, wool yoke, work trousers and boots in the [resident study](../../../art/references/3d/resident-and-screens.png). Replace the enlarged head and bright dot eyes across all eight characters. Keep the existing names, cargo contacts and personal controls. Compare at the same camera setting with the rejected trial.

The full-body silhouette is the primary acceptance check. Show all eight at matched scale. Narrow shoulders, waist, sleeves and legs, place the hip slightly higher and preserve the original boot and load contacts.
