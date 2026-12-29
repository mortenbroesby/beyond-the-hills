## 1. Continuous camera
- [x] 1.1 Implement independent outdoor and room yaw, framing and projection updates.
- [x] 1.2 Share held keys and twist handling while preserving pan, zoom and tap safety.
- [x] 1.3 Amend decision 26 and controls, verify intermediate views, wrapping, picking and release in the player and record limitations.

## Evidence · 28 December 2026

- Release simulation passed. ProofMac passed village-rooms at 390×844, 844×390 and 1280×720. The checks integrate held turns past 360°, hold 22.5° on release, compare ground picking and tilt, combine pinch and twist, exchange and replace contacts, suppress trailing touch and allow the next tap. The room twist reaches an axis-aligned view, then an intermediate view supports chest placement, delivery and completion.
- ProofMac also passed interiors, large-homes, dock in both phone orientations, place-hall and recovery. Inspected Inspect, Axis, Preview, four Longhouse bearings, VerandaRoom and dock captures. No clipping of room corners or detached controls observed.
- Touch samples and key states were synthetic. Web and physical devices were not tested. Owner review remains open.

## 2. Exclusive gesture trial

- [x] 2.1 Classify one intent per pair and suppress the other movement outdoors and in rooms.
- [x] 2.2 Verify drift, ambiguity, direction changes, replacement, cancellation and release in the Mac player.
- [x] 2.3 Build a separate Web preview, check browser touches and provide comparison links.
- [ ] 2.4 Owner evaluates physical phone feel before adoption.

## Gesture trial evidence · 28 December 2026

- Release simulation and six ProofMac runs passed. Village-rooms at 390×844, 844×390 and 1280×720 checks wobble, ambiguous starts, a reversing pinch, a twist with changing span, reordered and replaced contacts, cancellation, release and a suppressed room pinch. Interiors, dock and recovery passed.
- Built ValleyBuild.Web. Replayed two-contact Chrome touch events on both the original and trial Web players at 390×844 and 844×390. Reviewed the map before, after spreading with slight angular drift, and after twisting with increasing span. The public trial HTML, framework, WebAssembly and data matched the local export. Temporary comparison links shared with the owner.
- Thresholds are provisional. A six-unit change in span or arc at HUD scale starts a clear movement. If neither leads by 25%, wait until one reaches 16 units. The first accepted sample includes the initial motion. Judge the delay and ease of switching on a physical phone before adopting.

## 3. Direct Runa movement

- [x] 3.1 Remove implicit empty-ground travel for Runa, keep explicit actions and update hints.
- [x] 3.2 Verify map, room and cave inputs and update the phone trial.
- [x] 3.3 Verify the complete chest route with the warden-specific pose and return checks.

## Empty ground evidence

- ProofMac passed nine runs. Targets before and after founding in portrait and desktop, interiors in portrait and landscape, copper, vault in landscape and desktop, dock and village-rooms. The vault replay originally mistook another skinned character for the warden. Selecting the named warden fixed both pose and absence checks.
- Built Web and replayed mouse and touch input in Chrome. Runa stayed still after an empty-ground tap or click and moved with D. Inspected resource, dock, room and cave views. The public WebAssembly and data matched the local export. Physical phone acceptance remains open.

Owner approved adoption of #446 on 29 December 2026 after the Mac and browser checks, without requiring a physical phone test first. Task 2.4 remains unverified on hardware.

Review follow-up for 3.1 and 3.2 covers the First harvest card before walking. Capture FirstWalk in targets to inspect the movement hint alongside its controls.
