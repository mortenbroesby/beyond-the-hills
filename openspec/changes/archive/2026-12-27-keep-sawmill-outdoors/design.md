## Context

The gate currently depends on entry. Removing the door alone would disable deliveries. The starter public store contributes to the economy separately from log input and finished boards.

## Goals / Non-Goals

Allow outdoor use of the mill without adding an interior or changing other workplaces.

## Decisions

Split reach from room entry. Offer a walk to the mill or explicit log delivery and plank collection in the site inspector. Reuse reservation checks at commit time. Retain the public store as fixed outdoor capacity with no personal furniture. Remove sawmill room previews and replace their proofs with map checks.

## Risks / Trade-offs

A collector may reserve a plank during inspection. Reject obsolete transfers. Check recovery in the same build and keep unrelated room actions usable.

Use the same side placement as other outdoor sites on wide views. Frame the selected mill with space for its panel.

## Outdoor workplaces

Under decisions 11, 12, 17 and 27 distinguish a completed site from an accessible room. Share the timber loading panel at the woodcutter and sawmill. Keep the woodcutter’s public store fixed, separate from the 18-log rack. Retain the walk and Workplace controls at the other four. Keep mine entry explicit through Pack and camera framing clear of the controls. Preserve ordinary doors, room supplies and storage elsewhere. No save migration.
