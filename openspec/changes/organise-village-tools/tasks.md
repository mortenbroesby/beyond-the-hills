- [x] 1. Check resident steering and door and conversation actions. Anchor the gauges and unify nearby controls.
- [x] 2. Verify and implement purpose groups, full construction list, research return and road access.
- [x] 3. Verify and implement personal skills and connected school progression including craft selection.
- [x] 4. Verify and implement guided power planning with network-specific reporting.
- [x] 5. Exercise the journeys in Mac player on desktop and both phone layouts, inspect captures, update guidance and record outstanding device checks.

Mac player evidence (Unity 6000.3.31f1)

- `dock` and `planning` passed at 360×640, 390×844, 844×390 and 1440×900. Compare [arrival](../../../captures/HybridFjord/Planning/Arrival.png), [door](../../../captures/HybridFjord/Planning/Door.png), [neighbour](../../../captures/HybridFjord/Planning/Meet.png) and [wide dock](../../../captures/HybridFjord/Planning/DoorWide.png). The player cycles between a person and the hall and enters only after an explicit press. These phone-sized proofs draw the touch stick using live input geometry. They do not generate hardware touch events.
- The toolbar test caught loss of Road before hall completion. The corrected version passed on both phone layouts, including scrolling the complete catalogue, checking the position after viewing a lock, and the original founding restriction for electricity. Compare [Build](../../../captures/HybridFjord/Planning/Build.png) and [Homes](../../../captures/HybridFjord/Planning/Homes.png).
- Population, studies, rivercraft, wind-power and power-poles passed in both phone layouts. Compare [skills](../../../captures/HybridFjord/Planning/Skills.png), [research](../../../captures/HybridFjord/Planning/Path.png), [components](../../../captures/HybridFjord/Planning/Machines.png), and [supplied](../../../captures/HybridFjord/Planning/Grid.png) and [isolated](../../../captures/HybridFjord/Planning/SecondGrid.png) lines.
- Release Tests, 680 generated cases and five Village Lab tests passed. No simulation changes. Current WebGL, physical touch comfort and newcomer comprehension remain untested.
