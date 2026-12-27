## Context

The gate currently depends on entry. Removing the door alone would disable deliveries. The starter public store contributes to the economy separately from log input and finished boards.

## Goals / Non-Goals

Allow outdoor use of the mill without adding an interior or changing other workplaces.

## Decisions

Split reach from room entry. Offer a walk to the mill or explicit log delivery and plank collection in the site inspector. Reuse reservation checks at commit time. Retain the public store as fixed outdoor capacity with no personal furniture. Remove sawmill room previews and replace their proofs with map checks.

## Risks / Trade-offs

A collector may reserve a plank during inspection. Reject obsolete transfers. Check recovery in the same build and keep unrelated room actions usable.

Use the same side placement as other outdoor sites on wide views. Frame the selected mill with space for its panel.
