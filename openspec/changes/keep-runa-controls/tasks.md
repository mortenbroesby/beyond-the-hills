# Delivery

- [x] 1. Check stable anchors and planning choices through restore.
- [x] 2. Share Meadow controls and expose village actions safely.
- [x] 3. Verify both starts, placement, controls, recovery and Mac layouts.
- [x] 4. Review captures, strict specs and coverage.
- [ ] 5. Owner play review.

## Player review · 27 December 2026

Compared with the [previous opening](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Interaction/390x844NewVillage.png) on the Meadow route. Previously a player choosing to plan lost the stick and had to switch back. Delegating preserved control but replaced the header and moved the journal. Both choices now stay on [Runa’s map](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Continuity/SoloRest.png) through [arrival](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Continuity/Together.png) and [the finished hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Continuity/NewVillage.png). The [confirmation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Continuity/ChooseRole.png) names the planner.

Compare [solo Actions](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Continuity/Actions.png) and [after founding](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Continuity/RunaAfter.png). Build, People and Overview each take two taps in either phase. The pack, journal and near-door actions stay one tap away. Single-job Tools takes one extra tap. The initial design took two taps to enter Village and one to return. The destination switch below supersedes it. Review whether that trade feels right in sustained play. Personal energy remains paused under the current trial.

## Verification

The invitation check initially failed at automatic handoff. Both planning choices now keep Runa through delivery and preserve the chosen planner for each hall bearing. Passed `dotnet run --project Tests -c Release`, `dotnet run --project Tools/SimulationProperties -c Release --no-restore` (680 checks) and `python3 -B Tools/VillageLab/test_lab.py` (5 tests). Strict validation, cumulative coverage and whitespace passed.

Unity 6000.3.31f1 ValleyBuild.Mac scenarios `dock` and `place-hall` passed at 390×844, 844×390, 360×640 and 1440×900. Includes a fresh hints-off start, pack, journal, stop and gathering, both planner choices, restored cart and village, foreign save rejection, doors, neighbours, full quick slots, reports, explicit role switch, mouse-style building selection, map preview and cancellation. The separate `actions`, `drawers`, `quick-village`, `targets`, `hints` and `boulders` runs passed at 390×844 and 1440×900 before the final tutorial copy and daily report assertion. Phone views are Mac layouts with simulated controls. WebGL and device touch remain unverified.

Review follow-up on the combined fishing-hand build. With four occupied quick slots the stick must only rise while the bar is visible. The same visibility check now drives the solo layout and stick clearance. `targets` and `dock` passed again at 390×844, 844×390 and 360×640, including [tree inspection](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Continuity/Timber.png), shore selection, active fishing and full-bar clearance.

## Destination switch

- [x] 6. Check one-tap switching and return, hidden solo switch and contextual recentering.
- [x] 7. Implement the shared position, icon destinations and updated guidance.
- [x] 8. Verify Mac layouts, review captures and run strict validation and coverage.

After founding, [Runa](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Runa.png) and [Village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Village.png) now take one tap each way. The cottage and portrait share a position in the header. [Actions](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Actions.png) keeps Build and shows Find Runa only off-screen.

ValleyBuild.Mac passed `dock` and `actions` at 390×844, [844×390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Landscape.png), 360×640 and 1440×900. Also passed `place-hall` at 390×844 and `quick-village` on the other three layouts. Reviewed the Mac captures. Physical touch, WebGL and sustained owner play remain open.

## Shared header

- [x] 9. Replace the journal disappearance assertion with a round trip in Village and verify shared positions.
- [x] 10. Share the Meadow header and preserve time controls, care and toolbar access.
- [x] 11. Check actual portrait, compact, landscape and desktop layouts and validate the cumulative scope.
- [x] 12. Verify reading and archive in Village without accepting or changing roles.

The dock proof first failed on the extra portrait. In [Runa](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Runa.png) and [Village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Village.png) the book and cog stay beside the switch, opposite the sky clock. Opening the journal is one tap in either view. Read Edda in Village, check Archive, return to Village and open Daily report. The badge drops from three to two across the switch. Pause and speed now take two taps in Village. After founding, use Journal → Runa’s day for care.

Unity 6000.3.31f1 Mac player passed dock, actions and quick-village at 390×844, [844×390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Landscape.png), 360×640 and 1440×900. Reviewed the header, anchored stick and toolbar captures. Both phone orientations passed place-hall including restore, both planner choices and the [Actions drawer](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Actions.png). The simulation suite, 680 properties and five Village Lab tests passed with the commands above. No physical touch or WebGL check. Sustained owner play remains open.

## Panoramic navigation

- [x] 13. Group navigation, playback and actions for touch and mouse and attach the destination tab.
- [x] 14. Check one switch per gesture or shortcut, camera framing, cancellation, planner and zoom.
- [x] 15. Inspect portrait, landscape and desktop player evidence including both roles and joystick movement.

Unity 6000.3.31f1 ProofMac with -valleyScenario role-tab and dock passed at 390×844, 844×390 and 1280×720. The established start chose manual building. Vertical travel stayed in Village, the tap framed Runa and horizontal sweeps returned to the hall at the same zoom. The shortcut handler returned to Runa. The dock journey founded from personal play. SoloRest, SoloDrag, SoloRelease and the three Founded equivalents show the joystick base staying against the lower left in both touch framings. Meet and VillageRole show the curved tab meeting the tray, with desktop actions centered. Also passed meadow and village-help at 390×844 and scenarios at 1280×720. Physical input, browser playback and owner assessment of the revised composition remain open.

## Upper right tab after play review

- [x] 16. Fit concept A to the navigation rim and clear the bottom tray.
- [x] 17. Check both roles, gestures, notices and joystick across phone and desktop.

Unity 6000.3.31f1 ProofMac with -valleyScenario role-tab and dock passed on 390×844, 844×390 and 1280×720. The established start switches by tap, swipe or shortcut handler and preserves zoom. The dock journey shows both roles after founding. VillageRole and Meet show the destination under the right navigation rim, with the equipment notice below on portrait. Solo and Founded Rest, Drag and Release show the joystick base staying against the lower left. Today and village-help passed at 390×844. Desktop and landscape needed a shorter shoulder where the header splits. Physical touch, WebGL and sustained owner play remain open.
