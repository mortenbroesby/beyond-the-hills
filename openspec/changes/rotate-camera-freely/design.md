## Context

The owner selected two-finger twist alongside pan and pinch. Intermediate views preserve orthographic projection and tilt. Only the original diagonal views have equal projected ground axes.

## Decisions

Accumulate wrapped yaw independently for the map and room. Project from the original rotation each time. Track painted objects directly to avoid a whole hierarchy search per frame. Use consecutive positions ordered by finger ID for pinch and twist. Discard invalid pairs and consume trailing touches. Retain the outdoor angle on exit. Keep room framing automatic.

## Risks

Check edge-on walls, rectangular rooms, swapped touches and gestures that might otherwise tap furniture. Keep the four existing reference views for regression checks. Hold for owner review.

## Exclusive gesture trial · 28 December 2026

Decision 26 trial. Keep existing Unity touches. Lean Touch supplies pinch scale and twist angle, but the game already computes both. Changing input infrastructure would still leave us to tune how to distinguish intent.

Compare the change in span and the arc travelled by the vector between the same two fingers. Use the first pair as the reference until motion clears a small screen-scaled threshold. Wait a little longer on nearly equal signals. Once classified, apply only that motion, using consecutive samples until a contact changes. A room ignores a pinch and retains automatic framing. Reset on end, cancellation, extra fingers or an unusably short span. Preserve decision 27 walking and all keyboard controls.

Phone feel is the owner checkpoint. Keep this trial unmerged until accepted.

## Empty ground

Remove the implicit movement fallback in personal map picking before and after founding and in room and cave picking. Keep existing named actions and object approaches, including door and chest interactions. Other residents retain their existing movement. Align the movement hint and player instructions.
The vault replay found a resident renderer first. Select the named warden in proof code for arm pose and absence checks. Keep the rig and encounter unchanged.
