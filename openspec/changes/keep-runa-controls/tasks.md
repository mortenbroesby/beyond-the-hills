# Delivery

- [x] 1. Check stable anchors and planning choices through restore.
- [x] 2. Share Meadow controls and expose village actions safely.
- [x] 3. Verify both starts, placement, controls, recovery and Mac layouts.
- [x] 4. Review captures, strict specs and coverage.
- [ ] 5. Owner play review.

## Player review · 27 December 2026

Compared with the [previous opening](../../../captures/HybridFjord/Interaction/390x844NewVillage.png) on the Meadow route. Previously a player choosing to plan lost the stick and had to switch back. Delegating preserved control but replaced the header and moved the journal. Both choices now stay on [Runa’s map](../../../captures/HybridFjord/Continuity/SoloRest.png) through [arrival](../../../captures/HybridFjord/Continuity/Together.png) and [the finished hall](../../../captures/HybridFjord/Continuity/NewVillage.png). The [confirmation](../../../captures/HybridFjord/Continuity/ChooseRole.png) names the planner.

Compare [solo Actions](../../../captures/HybridFjord/Continuity/Actions.png) and [after founding](../../../captures/HybridFjord/Continuity/RunaAfter.png). Build, People and Overview each take two taps in either phase. The pack, journal and near-door actions stay one tap away. Single-job Tools takes one extra tap. The full Village workspace takes two taps to enter, one to return. Review whether that trade feels right in sustained play. Personal energy remains paused under the current trial.

## Verification

The invitation check initially failed at automatic handoff. Both planning choices now keep Runa through delivery and preserve the chosen planner for each hall bearing. Passed `dotnet run --project Tests -c Release`, `dotnet run --project Tools/SimulationProperties -c Release --no-restore` (680 checks) and `python3 -B Tools/VillageLab/test_lab.py` (5 tests). Strict validation, cumulative coverage and whitespace passed.

Unity 6000.3.31f1 ValleyBuild.Mac scenarios `dock` and `place-hall` passed at 390×844, 844×390, 360×640 and 1440×900. Includes a fresh hints-off start, pack, journal, stop and gathering, both planner choices, restored cart and village, foreign save rejection, doors, neighbours, full quick slots, reports, explicit role switch, mouse-style building selection, map preview and cancellation. The separate `actions`, `drawers`, `quick-village`, `targets`, `hints` and `boulders` runs passed at 390×844 and 1440×900 before the final tutorial copy and daily report assertion. Phone views are Mac layouts with simulated controls. WebGL and device touch remain unverified.

Review follow-up on the combined fishing-hand build. With four occupied quick slots the stick must only rise while the bar is visible. The same visibility check now drives the solo layout and stick clearance. `targets` and `dock` passed again at 390×844, 844×390 and 360×640, including [tree inspection](../../../captures/HybridFjord/Continuity/Timber.png), shore selection, active fishing and full-bar clearance.

## Destination switch

- [ ] 6. Check one-tap switching and return, hidden solo switch and contextual recentering.
- [ ] 7. Implement the shared position, icon destinations and updated guidance.
- [ ] 8. Verify Mac layouts, review captures and run strict validation and coverage.
