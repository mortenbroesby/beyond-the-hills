## Context

The owner selected two-finger twist alongside pan and pinch. Intermediate views preserve orthographic projection and tilt. Only the original diagonal views have equal projected ground axes.

## Decisions

Accumulate wrapped yaw independently for the map and room. Project from the original rotation each time. Track painted objects directly to avoid a whole hierarchy search per frame. Use consecutive positions ordered by finger ID for pinch and twist. Discard invalid pairs and consume trailing touches. Retain the outdoor angle on exit. Keep room framing automatic.

## Risks

Check edge-on walls, rectangular rooms, swapped touches and gestures that might otherwise tap furniture. Keep the four existing reference views for regression checks. Hold for owner review.
