## 1. Continuous camera
- [x] 1.1 Implement independent outdoor and room yaw, framing and projection updates.
- [x] 1.2 Share held keys and twist handling while preserving pan, zoom and tap safety.
- [x] 1.3 Amend decision 26 and controls, verify intermediate views, wrapping, picking and release in the player and record limitations.

## Evidence · 28 December 2026

- Release simulation passed. ProofMac passed village-rooms at 390×844, 844×390 and 1280×720. The checks integrate held turns past 360°, hold 22.5° on release, compare ground picking and tilt, combine pinch and twist, exchange and replace contacts, suppress trailing touch and allow the next tap. The room twist reaches an axis-aligned view, then an intermediate view supports chest placement, delivery and completion.
- ProofMac also passed interiors, large-homes, dock in both phone orientations, place-hall and recovery. Inspected Inspect, Axis, Preview, four Longhouse bearings, VerandaRoom and dock captures. No clipping of room corners or detached controls observed.
- Touch samples and key states were synthetic. Web and physical devices were not tested. Owner review remains open.

## 2. Exclusive gesture trial

- [ ] 2.1 Classify one intent per pair and suppress the other movement outdoors and in rooms.
- [ ] 2.2 Verify drift, ambiguity, direction changes, replacement, cancellation and release in the Mac player.
- [ ] 2.3 Build a separate Web preview, check browser touches and provide comparison links.
- [ ] 2.4 Owner evaluates physical phone feel before adoption.
