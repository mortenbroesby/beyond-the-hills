## Context

Rooms currently require personal proximity and a local walker. Reuse the live floor plan, reachability checks, furniture limits and camera without inventing a visitor.

## Goals / Non-Goals

Enter and leave from Village with no change to control, orders or zoom. Stairs and rotation remain available. No remote sleep, personal inventory access, crafting, new furniture or additional housing capacity.

## Decisions

Give the building inspector a labelled Inside action. Use one pending order per building, addressed by floor and square. Show the planned footprint and builder status. Permit removal of beds for rearrangement without altering home capacity. Personal room visits can still use existing furniture and walk around the planned footprint.

Schedule any available idle villager with no carpenter prerequisite. A chest requires one spare plank, collected on dispatch, carried to the gate and consumed once on completion. A bed uses the existing zero-plank rule. Keep waiting if nobody is free. Let the player cancel and return any carried plank by the normal delivery route. Preserve jobs across same-build saves.

## Risks / Trade-offs

Validate placement both at confirmation and completion. Prevent overlap, stale selection and double spending. Account for suspension, demolition, reassignment, a changing floor and loads already in transit. Refresh the active room when the job finishes.
