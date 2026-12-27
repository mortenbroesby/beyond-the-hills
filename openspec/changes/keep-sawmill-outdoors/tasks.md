## Outdoor sawmill

- [x] 1. Check access, delivery, reservation, pickup, fixed storage and restore.
- [x] 2. Separate mill access from entry and replace room controls with outdoor loading.
- [x] 3. Replace interior-only proofs, verify active work and inspect phone and desktop captures.
- [x] 4. Update the manual and run simulation, coverage and strict validation.
- [x] 5. Inspect the selected mill with side controls in landscape and on desktop.

## Evidence against bb2003d

The new outdoor check failed on the old room rule. Passed `dotnet run --project Tests -c Release`, `dotnet run --project Tools/SimulationProperties -c Release --no-restore` (680 checks) and `python3 -B Tools/VillageLab/test_lab.py` (5). Covers all bearings, fixed storage after restore, reservations, suspension, full pack and single-unit pickup. Ran strict OpenSpec and cumulative coverage.

Unity 6000.3.31f1 ValleyBuild.Mac scenarios architecture, room-supplies and interior-work passed on 390×844, 360×640, 844×390 and 1440×900. Repeated both narrow layouts after widening portrait framing. Inspected [outdoor loading](../../../captures/HybridFjord/Sawmill/Loading.png), [wide controls](../../../captures/HybridFjord/Sawmill/Wide.png) and the [remaining reserved board](../../../captures/HybridFjord/Sawmill/Reserved.png). In these development villages Runa walks to the sawmill, stays outside, delivers a log or takes a board and can still enter the warehouse. The earlier interiors sweep passed at 390×844 before framing adjustments. No WebGL or physical touch test. Other outdoor candidates await owner selection.

## Five more workplaces

- [ ] 6. Check the five outdoor sites, other doors, log custody and recovery.
- [ ] 7. Implement outdoor selection and loading, retire superseded room controls and update guidance.
- [ ] 8. Verify mining, simulated player layouts, remaining rooms, strict validation, coverage and simulation.
