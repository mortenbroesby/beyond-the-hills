## Baseline

[VillageBook](../../../Assets/Play/VillageBook.cs) builds a filtered roster, computes the visible range and draws a custom rail. [ScreenLists](../../../Assets/Play/ScreenLists.cs) captures the pointer. The toolbar proof calls PeopleInput directly. Keep that baseline and exercise the candidate through the attached panel. A direct handler call cannot verify capture, focus or recycling.

## Candidate

Keep one list alive while the page is visible. Use fixed-height rows matched to the paper, bind each portrait, name and activity together and clear them on recycling. Resolve actions against the worker seen on press. Reject an activation if the visible identity changes, the gesture becomes a scroll, the panel closes or the pointer is cancelled. Preserve the active filter and scroll anchor through Free time and profile return. Clamp on resize or loss of the anchor. Reset on a deliberate filter change. Keep the existing top tabs, page art and navigation.

## Decision

Compare the same populated village, screen size, input sequence and build settings. Count created and rebound rows, record setup and steady median and p95 frame time, and allocations where available. Inspect desktop, portrait and landscape, safe insets, clipped labels, focus, scroll rail and the whole world HUD on return, including the joystick. Distinguish injected touch from physical phone use. Reject the candidate on wrong selection, input leakage, lost place, an unanchored control or a material cost regression. Require owner visual approval before replacing the current path.

## Replay controls

Use the [Village Register requirements](../illustrate-village-ledger/specs/village-ledger/spec.md). Replay the current ledger and toolbar journeys at 390×844, 844×390 and 1280×720. The custom list shows one to six complete rows using the available paper height. Compare a short roster, an overflowing 32-person roster and filters with no matches. Repeat a press while a row is recycled. Verify the selected identity as well as the name and portrait seen before the press. Repeat after changing orientation. Keep the joystick hidden under the book and anchored when returning to the map.

Use separate proof and measurement runs. In measurement runs hold the same settlement and record opening, stable idle, scrolling, return and closing separately. Warm both paths equally and alternate order. Keep the world camera fixed and collect idle and travel controls outside the book. Exclude image capture and per-event diagnostics from timing. Review any extra scrolling cost against frame tails, GC samples and binding counts on each target.

## Reproduction

Build ValleyBuild.ProofMac and run the [usual player proofs](../../../README.md#build-and-check) with -valleyScenario register-input and register-touch. Run once with the normal environment and once with VALLEY_LISTVIEW=1. The register-keys scenario selects the candidate, with simulated insets on Mac. All other proof scenarios use the original control. These are synthetic inputs dispatched to picked elements in the attached Unity panel. A touch event in a desktop player is not a device test.

For timing, in a disposable copy of Assets, Packages and ProjectSettings copy [RegisterProfile.cs](../../../Tools/Register/RegisterProfile.cs) into Assets/Play/Proof. Add REGISTER_PROFILE alongside VALLEY_PROFILE in that copy's Mac Performance and Web Performance scripting defines. Build ValleyBuild.ProfileMac and ValleyBuild.ProfileWeb. Run at 1280×720 and use Tools/profile-web.cjs for Web. No ordinary profile or production player uses these symbols together.

Start a fresh Building Rush for each path. Alternate order across three pairs. Allow 30 warmup frames per phase and record 120 frames at rest on the map, with the book open, and scrolling from first to last using normalized offsets. Measure whole frames including layout and rendering. Programmatic offsets isolate drawing from differences in gesture speed. The separate register-input and register-touch proofs check dispatch. Measure one frame around each command to open People, return from the last profile and close the book. Verify position after settling. The travel control uses the existing moving-camera measurement for 120 steps. Output PROFILE book includes creation and bind counts for ListView only. Zeroes on paper mean the custom renderer has no ListView callbacks.
