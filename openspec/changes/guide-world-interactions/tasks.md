- [x] 1. Check the current main, active owners and existing interaction journeys. Commit strict OpenSpec before implementation.
- [x] 2. Present original Hybrid Fjord icons and record explicit owner approval in the session. Hold visual implementation pending approval.
- [x] 3. Prove and implement Runa’s anchored target choices, safe walking, resource and neighbour actions, and compact equipment. Compare a crowded doorway with a single target.
- [x] 3a. Check the anchored stick at rest, drag and release before and after founding with the horizontal meter under the clock.
- [x] 4. Prove and implement illustrated construction over the map, including costs, locked projects, Road, rotation, blocked land, farm controls and cancel.
- [x] 5. Prove and implement illustrated study paths and distinct personal mastery, preserving staffing, queue and craft choices.
- [x] 6. Coordinate with the power owner. Prove and implement planning overlays for reach, connections, local deficits and exit without changing power rules.
- [x] 7. Check the integrated public start through independent living and early founding. Verify first harvest with hints off, phone portrait and landscape, compact and desktop, mouse and touch layouts, saved and foreign builds, and review actual captures. Record usability limits.
- [x] 8. Verify simulation, strict specs, coverage, current-head CI and review per increment. Record merged PRs and evidence, confirm remote main and clean worktrees, and present the integrated result for review.

Baseline at 1f8e3fe includes #245–250. Compare [the door](../../../captures/HybridFjord/Planning/Door.png), [Tools](../../../captures/HybridFjord/Drawers/Tools.png), [Build](../../../captures/HybridFjord/Planning/Build.png) and [research](../../../captures/HybridFjord/Planning/Path.png). The first question is whether players can distinguish immediate actions from destinations at phone scale.

The owner approved the Hybrid Fjord icon study in this thread after #251. Use the actual nearby resident portrait and simplify fine detail for phone sizes. First increment of task 3 covers artwork, named doorway and conversation choices and occupied quick slots. Baseline #252 moved energy beneath the clock. Keep that independent change isolated from the dock work.

With six full slots, the equipment notice must also clear the clock group. Check the actual message after selecting the axe.


### Doorway and movement review before the no-energy trial

Decision 27, after #252 and #253. Compare the [old gap](../../../captures/Stride/Arrival.png) and the numbered doorway above. Enter and Meet each take one tap from the hall. Choosing a portrait opens a conversation preview. Saying hello still needs its own press. Empty slots collapse while moving the axe to slot 5 preserves that slot's identity.

| Mac player window | Alone | After raising the hall | Six occupied slots |
| --- | --- | --- | --- |
| 390x844 | [SoloRest](../../../captures/HybridFjord/Targets/390x844SoloRest.png) · [SoloDrag](../../../captures/HybridFjord/Targets/390x844SoloDrag.png) · [SoloRelease](../../../captures/HybridFjord/Targets/390x844SoloRelease.png) | [FoundedRest](../../../captures/HybridFjord/Targets/390x844FoundedRest.png) · [FoundedDrag](../../../captures/HybridFjord/Targets/390x844FoundedDrag.png) · [FoundedRelease](../../../captures/HybridFjord/Targets/390x844FoundedRelease.png) | [FullBar](../../../captures/HybridFjord/Targets/390x844FullBar.png) |
| 844x390 | [SoloRest](../../../captures/HybridFjord/Targets/844x390SoloRest.png) · [SoloDrag](../../../captures/HybridFjord/Targets/844x390SoloDrag.png) · [SoloRelease](../../../captures/HybridFjord/Targets/844x390SoloRelease.png) | [FoundedRest](../../../captures/HybridFjord/Targets/844x390FoundedRest.png) · [FoundedDrag](../../../captures/HybridFjord/Targets/844x390FoundedDrag.png) · [FoundedRelease](../../../captures/HybridFjord/Targets/844x390FoundedRelease.png) | [FullBar](../../../captures/HybridFjord/Targets/844x390FullBar.png) |
| 360x640 | [SoloRest](../../../captures/HybridFjord/Targets/360x640SoloRest.png) · [SoloDrag](../../../captures/HybridFjord/Targets/360x640SoloDrag.png) · [SoloRelease](../../../captures/HybridFjord/Targets/360x640SoloRelease.png) | [FoundedRest](../../../captures/HybridFjord/Targets/360x640FoundedRest.png) · [FoundedDrag](../../../captures/HybridFjord/Targets/360x640FoundedDrag.png) · [FoundedRelease](../../../captures/HybridFjord/Targets/360x640FoundedRelease.png) | [FullBar](../../../captures/HybridFjord/Targets/360x640FullBar.png) |
| 1440x900 | [SoloRest](../../../captures/HybridFjord/Targets/1440x900SoloRest.png) | [FoundedRest](../../../captures/HybridFjord/Targets/1440x900FoundedRest.png) | [FullBar](../../../captures/HybridFjord/Targets/1440x900FullBar.png) |

The phone proofs draw the touch stick and call the steering handler. The base sits at the lower left or directly above the visible full row in portrait. Desktop keeps mouse and keyboard controls and hides the stick. The horizontal energy meter stays with the clock. These are scripted Mac captures. Physical touch, browser rendering, safe-area cutouts and player recognition remain unverified.

Rebuild with ValleyBuild.Mac and run -valleyScenario dock at the four sizes. Check friends, actions, meadow and work-menu in both phone orientations. Run dotnet run --project Tests -c Release, dotnet run --project Tools/SimulationProperties -c Release, python3 -B Tools/VillageLab/test_lab.py, strict OpenSpec and cumulative coverage. Task 3 continues with targeting resources from the map.

- [x] 3b. Check map selections, cancellation, walking, explicit cutting and nearest-bank fishing before and after the hall, with camp access while solo.


### Resource review

Door, neighbours, empty slots and anchored steering landed in [#254](https://github.com/mortenbroesby/beyond-the-hills/pull/254) at 7425e78. On that base, the targets proof exercises a fresh start through independent camping, the invitation, raising the hall and returning to Runa. The founding replay consumes the timber, so the final tree check adds a mature fir to the test valley. The riverbank is part of the map.

| Mac window | Solo | Founded |
| --- | --- | --- |
| 390x844 | [Timber](../../../captures/HybridFjord/Resources/390x844Timber.png) | [FoundedShore](../../../captures/HybridFjord/Resources/390x844FoundedShore.png) |
| 844x390 | [Timber](../../../captures/HybridFjord/Resources/844x390Timber.png) | [FoundedShore](../../../captures/HybridFjord/Resources/844x390FoundedShore.png) |
| 360x640 | [Timber](../../../captures/HybridFjord/Resources/360x640Timber.png) | [FoundedShore](../../../captures/HybridFjord/Resources/360x640FoundedShore.png) |
| 1440x900 | [Timber](../../../captures/HybridFjord/Resources/1440x900Timber.png) | [FoundedShore](../../../captures/HybridFjord/Resources/1440x900FoundedShore.png) |

The selection outline marks a walk destination. The right edge groups work, walking and cancel above equipment when present. Cut tree targets the selected fir in two presses instead of Actions → Gather → Cut fir picking the nearest tree. Fish nearby retains the existing nearest-bank search. A camp tap opens its menu without inviting anyone. The keyboard Back path clears the selection. Mouse coordinates and touch layouts are scripted on Mac. Physical devices and browser play remain unverified.

Rebuild ValleyBuild.Mac and run -valleyScenario targets at all four sizes. Also check dock, actions and meadow in both orientations. Validate strict OpenSpec and cumulative coverage. No simulation edits. Further review covers doors and workshops from a distance and the integrated first harvest.

The mill now takes precedence over bank selection near its projected centre. The bank proof uses an unobstructed stretch. Roof edges across all four bearings have not been exhaustively tested.

- [x] 3c. Check the separate journal and badge aligned outside the header before and after the hall, with movement, meter access, role change and adjacent buttons in compact, portrait, landscape and desktop captures.


### Journal alignment before the no-energy trial

The resource choices merged in [#255](https://github.com/mortenbroesby/beyond-the-hills/pull/255) at 68cf153. In the [previous desktop layout](../../../captures/HybridFjord/Targets/1440x900FoundedRest.png) the book occupied an extra row below the speed control. Keep the journal as its own button with six logical units of space. The unread count belongs to the book.

| Mac window | Solo, beside Settings | After returning from Village |
| --- | --- | --- |
| 390x844 | [SoloRest](../../../captures/HybridFjord/Journal/390x844SoloRest.png) | [FoundedRest](../../../captures/HybridFjord/Journal/390x844FoundedRest.png) |
| 844x390 | [SoloRest](../../../captures/HybridFjord/Journal/844x390SoloRest.png) | [FoundedRest](../../../captures/HybridFjord/Journal/844x390FoundedRest.png) |
| 360x640 | [SoloRest](../../../captures/HybridFjord/Journal/360x640SoloRest.png) | [FoundedRest](../../../captures/HybridFjord/Journal/360x640FoundedRest.png) |
| 1440x900 | [SoloRest](../../../captures/HybridFjord/Journal/1440x900SoloRest.png) | [FoundedRest](../../../captures/HybridFjord/Journal/1440x900FoundedRest.png) |

After founding, align centres beside the wide toolbar. Match the right edge under Settings on a full-width header. Keep the portrait beside the clock and energy beneath it. The dock scenario presses Role twice, checks the gap, opens the journal and checks unread count, role, time controls and the return to world actions. Compare the steering phases with task 3a. Run ValleyBuild.Mac and -valleyScenario dock at the four sizes, strict validation and cumulative coverage. These are scripted Mac windows. Physical touch, browser rendering and player recognition remain unverified.

- [x] 4a. Verify map visibility, tray bounds, road, category and full catalogue, locked return and personal versus school learning at all four sizes.


### Building and learning

[Standalone journal alignment](https://github.com/mortenbroesby/beyond-the-hills/pull/257) merged at 2ee18cc. Compare the earlier centred Build and research panels at the start of this file with these Mac player captures.

| Window | Browse | Compare | Follow prerequisites |
| --- | --- | --- | --- |
| 390x844 | [Build](../../../captures/HybridFjord/Toolbox/390x844Build.png) | [Homes](../../../captures/HybridFjord/Toolbox/390x844Homes.png) | [Path](../../../captures/HybridFjord/Toolbox/390x844Path.png) |
| 844x390 | [Build](../../../captures/HybridFjord/Toolbox/844x390Build.png) | [Homes](../../../captures/HybridFjord/Toolbox/844x390Homes.png) | [Path](../../../captures/HybridFjord/Toolbox/844x390Path.png) |
| 360x640 | [Build](../../../captures/HybridFjord/Toolbox/360x640Build.png) | [Research](../../../captures/HybridFjord/Toolbox/360x640Research.png) | [Path](../../../captures/HybridFjord/Toolbox/360x640Path.png) |
| 1440x900 | [Build](../../../captures/HybridFjord/Toolbox/1440x900Build.png) | [Research](../../../captures/HybridFjord/Toolbox/1440x900Research.png) | [Path](../../../captures/HybridFjord/Toolbox/1440x900Path.png) |

Compare personal mastery in portrait [Tools](../../../captures/HybridFjord/Toolbox/390x844Tools.png) and landscape [Tools](../../../captures/HybridFjord/Toolbox/844x390Tools.png).

The tray sits on the bottom edge in portrait and bottom right on wider maps. Browsing keeps the map visible. Selection still precedes placement and one press on Road enters planning. The illustrated school path follows actual prerequisites. Inspecting Hospitality traces Joinery and Sawing without assigning a scholar. Personal mastery keeps tool progress and exchanges separate.

Build with ValleyBuild.Mac and run planning at the four sizes, then toolbar, studies, fields, population, orientation, rivercraft and housing in both phone orientations. The catalogue test drags without selecting, follows a locked Warehouse to Sawing and returns at the same offset. Run strict OpenSpec and cumulative coverage. These are scripted windows. No hardware phone, browser, player recognition or colour-vision acceptance is implied.

- [x] 6a. Check pole and device reach, two distinct live networks, local shortage, disconnected ground, preview cancellation and removal of guides before returning to the map.

- [x] 7a. Replay the opening recovery sequence as its own scenario, then verify the four-bearing resident harvest with hints off and the integrated map tools.


### Power planning

The Build tray and illustrated study paths merged at [bf65298](https://github.com/mortenbroesby/beyond-the-hills/pull/258). The overlay projects the existing grid distances onto the map. A pole preview distinguishes the eight-tile span and six-tile device radius. For devices, gold highlights the chosen pole, teal shows other reach and the existing 3D cables preview actual connections. The attached reading uses the current grid before placement. A proposed join does not combine live totals.

| Mac window | Live supply | Unserved load | No connection |
| --- | --- | --- | --- |
| 390x844 | [Supply](../../../captures/HybridFjord/Power/390x844Supply.png) | [Shortage](../../../captures/HybridFjord/Power/390x844Shortage.png) | [OffGrid](../../../captures/HybridFjord/Power/390x844OffGrid.png) |
| 844x390 | [Supply](../../../captures/HybridFjord/Power/844x390Supply.png) | [Shortage](../../../captures/HybridFjord/Power/844x390Shortage.png) | [OffGrid](../../../captures/HybridFjord/Power/844x390OffGrid.png) |
| 360x640 | [Supply](../../../captures/HybridFjord/Power/360x640Supply.png) | [Shortage](../../../captures/HybridFjord/Power/360x640Shortage.png) | [OffGrid](../../../captures/HybridFjord/Power/360x640OffGrid.png) |
| 1440x900 | [Supply](../../../captures/HybridFjord/Power/1440x900Supply.png) | [Shortage](../../../captures/HybridFjord/Power/1440x900Shortage.png) | [OffGrid](../../../captures/HybridFjord/Power/1440x900OffGrid.png) |

Compare the post [SpanPreview](../../../captures/HybridFjord/Power/390x844SpanPreview.png) with the map after cancelling a device [Clear](../../../captures/HybridFjord/Power/390x844Clear.png).

The power-view fixture puts a log in a factory on the second line. One line produces 20 and the other has zero supply and 10 unmet. Moving a battery preview changes the local reading. Cancelling leaves the original machines, poles and planks and removes the guide layer. Run power-view in the four windows plus power-poles, wind-power and utility-yards in both orientations. No power rules, scheduling or simulation edits. Physical touch, browser rendering and large-network performance remain unverified.

The recovery scenario rejected the foreign build and recovered the current checkpoint and backup at 390×844 and 844×390. In the residents scenario all four bearings passed direct gathering, steering interruption without seed loss, planting and first harvest with lessons off in both windows. These use the existing settlement fixtures. The separate meadow and targets proofs exercise the public Runa journey. Tests, SimulationProperties and all five VillageLab checks passed.

- [x] 3d. Check direct neighbour selection against actual worker pixels, cancellation, safe ground and the existing workplace route on current main.
- [x] 7b. Capture the integrated journey after the #259 trial and compare it with prior doorway, journal, building, study and power evidence. Separate scripted checks from owner review.


### Integrated interaction review

The overlay and recovery replay merged in [#260](https://github.com/mortenbroesby/beyond-the-hills/pull/260) at 996d654 on top of the separate [energy trial](https://github.com/mortenbroesby/beyond-the-hills/pull/259). The earlier meter screenshots above describe those earlier builds. The trial leaves the clock clear and keeps the separate journal aligned with the toolbar. Open Journal → Runa’s day for care.

| Mac window | Solo | At the doorway | After selecting Erik |
| --- | --- | --- | --- |
| 390x844 | [MeadowArrival](../../../captures/HybridFjord/Interaction/390x844MeadowArrival.png) | [NewVillage](../../../captures/HybridFjord/Interaction/390x844NewVillage.png) | [Picked](../../../captures/HybridFjord/Interaction/390x844Picked.png) |
| 844x390 | [MeadowArrival](../../../captures/HybridFjord/Interaction/844x390MeadowArrival.png) | [NewVillage](../../../captures/HybridFjord/Interaction/844x390NewVillage.png) | [Picked](../../../captures/HybridFjord/Interaction/844x390Picked.png) |
| 360x640 | [MeadowArrival](../../../captures/HybridFjord/Interaction/360x640MeadowArrival.png) | [NewVillage](../../../captures/HybridFjord/Interaction/360x640NewVillage.png) | [Picked](../../../captures/HybridFjord/Interaction/360x640Picked.png) |
| 1440x900 | [MeadowArrival](../../../captures/HybridFjord/Interaction/1440x900MeadowArrival.png) | [NewVillage](../../../captures/HybridFjord/Interaction/1440x900NewVillage.png) | [Picked](../../../captures/HybridFjord/Interaction/1440x900Picked.png) |

At the hall, Enter and Meet each open their destination in one press. From the world, tap a visible neighbour and choose View. Inspecting the profile leaves the player in control of speaking, walking over and suggesting a walk. Cancel returns to the available actions above Pack. A moving or sleeping neighbour can change which conversations are available. When two figures overlap, compare the selected name and portrait or use the nearby list. This needs human playtesting.

Run ValleyBuild.Mac and the friends scenario at all four sizes. It taps Erik's rendered position, cancels and reopens, checks the profile without moving or greeting, then greets Marta separately. The public route starts with Runa, lives at a temporary fire and raises the hall by invitation. Recheck nearby, workplaces, dock, targets, planning and residents in both phone orientations. The nearby scenario opens the carpenter's workplace orders, returns to the door, enters and uses interior storage. Compare the earlier Build, mastery, school and power tables. The combined build after #259 also passed recovery, including a different-build rejection and backup restore.

These are scripted screen-coordinate and UI submissions on the Mac player. The phone layouts use the touch stick in the friends and dock proofs. Physical mobile gestures, browser safe areas, assistive technology and player acceptance remain unverified. Keep this change active for owner review. Record final head checks and the merge in the delivery PR.

### Journal follow-up

- [x] 9. Separate letters and activities, filter read letters into Archive, verify both empty states, reopening, recovery, daily mail and access after founding in Mac player layouts. Record captures, strict validation and coverage.

[Integrated checks and merge](https://github.com/mortenbroesby/beyond-the-hills/pull/261#issuecomment-8105660060) at 4de6aea. The owner asked to put read mail away. Previously a single mailbox button resembled an individual request. The two letter folders now sit together above Activities. Reading takes the same two choices after opening the book. Back removes opened mail from the unread list and preserves access to the request.

ValleyBuild.Mac and the actions scenario passed in [portrait](../../../captures/HybridFjord/Journal/390x844Journal.png), [landscape](../../../captures/HybridFjord/Journal/844x390Journal.png), [compact](../../../captures/HybridFjord/Journal/360x640Journal.png) and [desktop](../../../captures/HybridFjord/Journal/1440x900Journal.png). Check [empty Unread](../../../captures/HybridFjord/Journal/390x844CaughtUp.png) and [Archive](../../../captures/HybridFjord/Journal/390x844Archive.png) after opening both invitations. The lantern and friends scenarios passed in both phone orientations, including restore, next-day mail and the village letter. These are scripted windows. Physical touch and owner acceptance remain open. Run openspec validate --all --strict and python3 Tools/check-openspec.py origin/main.
