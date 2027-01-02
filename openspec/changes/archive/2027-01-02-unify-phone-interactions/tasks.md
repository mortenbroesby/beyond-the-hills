## 1. Audit and trial
- [x] 1.1 Audit ten areas using player captures and handlers.
- [x] 1.2 Compare two interactive alternatives and current controls. Verify navigation, feedback and reset.
- [x] 1.3 Record visual selection and constraints.

## 2. Shared controls
- [x] 2.1 Clarify mine guidance and verify destinations and return.
- [x] 2.2 Verify work, interruptions, safe movement and unavailable states.

## 3. Pack
- [x] 3.1 Apply selected density and selection hierarchy.
- [x] 3.2 Clarify contextual operations, Smith and dismissal.
- [x] 3.3 Verify all slot and recovery paths in #717.

## 4. Button hierarchy
- [x] 4.1 Review primary, secondary, navigation and warning treatments.
- [x] 4.2 Verify legibility, focus, states and stable geometry.

## 5. Motion
- [x] 5.1 Trial press and contextual transitions.
- [x] 5.2 Trial collection, selection and completion with reduced motion.

## 6. Finish
- [x] 6.1 Check clutter, scenery and light.
- [x] 6.2 Check icon treatment, contrast and anchors.

## 7. Acceptance
- [x] 7.1 Reconcile A–J of #717 on integrated main and record remaining platform limits.
- [x] 7.2 Exercise the four home inspectors and demolition cancellation with valid proof placements.
## Evidence
The [ten-area review](../../../../interface-review.md) links player captures and records owner choice B. The isolated browser study passed selection, invalid split, cancel, split, move to slot 24, Smith, Back, shortcuts and reset in Chromium at 320×568, 390×844, 844×390 and 1280×720. The current view is a static baseline.

Unity ProofMac passed 13 Guide checks with simulated phone insets. Ran mine-header at all four sizes, gem-mine, dock and touch-kit in both regular phone orientations, red-door in portrait and phone at 390 and 1280. Reviewed Guide and its return path. No hardware phone or WebGL acceptance implied.

Layout B passed ProofMac with simulated insets. Ran kit-ui at 320×568, 390×844, 844×390 and 1280×720. Ran touch-kit in both regular phone orientations and on desktop, storage-ui and smith-order at 390, recovery at 1280. Verified all 24 positions without scrolling in regular portrait, last-slot gestures, split and rejoin, cancel, Smith and return, keyboard focus, reduced motion and same-build recovery with foreign-build rejection. See [visual guide](../../../../art-direction.md). A full 24-item player check remains for integrated replay.

## Follow-up checks
- [x] 4.3 Verify the mill and neighbour each have a single lead choice. Check the founded Pack and disabled captions.
- [x] 5.3 Verify repeated collection and interruption in both motion settings.
- [x] 4.4 Distinguish the active Pack tab from an available transfer.

## Hierarchy and feedback evidence

The follow-up on d6a8e0b8 ran 13 packaged checks covering building-taps, friends and storage-ui in portrait, landscape and desktop, both mill-rounds and mill-yard at 390, plus kit-ui and touch-kit. The full Pack test then exposed competing tab and action highlights. With the new underline, storage-ui passed at 320, 390, 844 and 1280, including tab switching and leaving without changing quantities. Rechecked kit-ui, touch-kit, building-taps and friends at 390. See the [lead choice and transfer captures](../../../../art-direction.md).

Reviewed the clock and notice regions with a pending letter, role switch, hints, chapter tabs, settlement reports and mine menus. Compared SkyDawn, SkyNoon, SkySunset and SkyNight from daylight, mine arrival and held Cook. The joystick remained anchored at the lower left through dock rest, drag and release before and after founding in portrait and short landscape. The shared Cook proof checks stationary bounds, keyboard focus and reduced motion. The phone fixture rejects stale work presses. The colour pair checks and remaining label questions are in the [review](../../../../interface-review.md).

The isolated motion trial passed Chromium at 390×844, 320×568 and 844×390. Verified initial reduced motion, toggling, leaving and re-entering range, rapid collection, a count of 20 and a disabled full stack. Selection feedback is in the Pack trial. Extra motion remains outside production.

## Demolition verification

The bacc6665 gameplay tree passed 28 runs. The additional home-fittings fixture failed at the original seed 9 longhouse position, reproduced with the b2b9a45d simulation. The one-tile proof-only repair passed home-fittings at 390×844, including [confirmation](../../../../captures/MeadowControls/Demolish.png) and Back for the longhouse, loft house, cottage and family cottage. Replayed adventure-ui for the [protected hall](../../../../captures/MeadowControls/ProtectedHall.png), interface-motion for reduced motion, and dialogs for the inspector command, stale target, Back and recovery. No placement rules changed.

## Acceptance on main · #717

[Phone audit](../../../../interface-review.md) · [Capture guide](../../../../art-direction.md) · [Pack and shortcut trial](../../../../Tools/PhoneStudy/index.html) · [Field feedback trial](../../../../Tools/PhoneStudy/motion.html)

The owner selected layout B. #718 delivered the Pack and Guide at d6a8e0b8. #719 delivered single lead choices, contrast and full-stack checks at bacc6665. #720 corrected only the test longhouse placement. The final player code is identical to bacc6665 outside proof. No new visual identity or motion choice was assumed.

### Route matrix

Built with Unity 6000.3.31f1 via ValleyBuild.ProofMac. Run with VALLEY_PHONE_INSETS=1, -valleyProof and -valleyScenario. A width of 390 denotes 390×844, 320 denotes 320×568, 844 denotes 844×390 and 1280 denotes 1280×720. The proof uses the public River Meadow opening for phone routes and controlled fixtures for specific player states. Captures demonstrate geometry and behaviour under script control. They do not measure first-time player comprehension.

| Area | Packaged checks on the integrated gameplay tree | Result checked |
|---|---|---|
| A · Movement | dock at 390 and 844, targets at 390 and 1280, hints and role-tab at 390 | Lower-left base through drag and release before and after founding. Hints off and on. |
| B · Field work | phone at 390 and 1280, reeling at 390 | Stale tree press rejected. Walking and work separated. Correct harvest address, destination and reeling controls. |
| C · Cooking and crafting | touch-kit and kit-ui at 390 | Cook inset and press, recipe preview, no early work, forge quote unchanged. |
| D · Inventory | storage-ui at all four sizes, kit-ui at 390, recovery at 1280 | Full, empty, equipped and stacked states. Tab switching, cancellation, Smith, focus, reduced motion, last slot and build-specific recovery. |
| E · Underground | gem-mine and red-door at 390, mine-header at 844 | Shared row, six levels, pause, instructions, door, chart and return. |
| F · Construction | building-taps, dialogs, corrected home-fittings and adventure-ui at 390 | Preview, stale inspector submission, four removal confirmations and Back. Protected hall remains unavailable. |
| G · Village | ledger, daylight and role-tab at 390 | Reports and construction detail. Clock legibility at dawn, noon, dusk and night. |
| H · Trade | halltrade and red-door at 390 | Review the order, see price, pay deliberately and inspect receipt. |
| I · People | friends and mail at 390 | Greeting and optional outing. Letter, invitation and journal return. |
| J · Navigation | satin-menu at 390 and 844, dialogs and interface-motion at 390, recovery at 1280 | Original opening, settings, book, reduced motion, fresh and saved entry. |

The initial integrated run passed 28 of 29. The corrected home-fittings, adventure-ui, interface-motion and dialogs all passed. No gutter diagnostics appeared. The 320 and 844 Pack tests in #718 also cover scrolling. The trial uses local data only. Phone sizes and insets were simulated in the packaged Mac player. No physical iPhone, fresh Unity WebGL build or manual deployment.

The final f80c21db player tree also passed 18 replays. The 390 runs covered phone, dock, kit-ui, storage-ui, mine-header, reeling, red-door, building-taps, ledger, friends, mail and hints. The 320 run covered phone. The 844 runs covered phone and gem-mine. The 1280 runs covered touch-kit, targets and recovery. No new player code is included in this archive.
