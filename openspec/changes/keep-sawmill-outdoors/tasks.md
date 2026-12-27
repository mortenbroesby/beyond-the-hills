## Outdoor sawmill

- [x] 1. Check access, delivery, reservation, pickup, fixed storage and restore.
- [x] 2. Separate mill access from entry and replace room controls with outdoor loading.
- [x] 3. Replace interior-only proofs, verify active work and inspect phone and desktop captures.
- [x] 4. Update the manual and run simulation, coverage and strict validation.
- [x] 5. Inspect the selected mill with side controls in landscape and on desktop.

## Evidence against bb2003d

The new outdoor check failed on the old room rule. Passed `dotnet run --project Tests -c Release`, `dotnet run --project Tools/SimulationProperties -c Release --no-restore` (680 checks) and `python3 -B Tools/VillageLab/test_lab.py` (5). Covers all bearings, fixed storage after restore, reservations, suspension, full pack and single-unit pickup. Ran strict OpenSpec and cumulative coverage.

Unity 6000.3.31f1 ValleyBuild.Mac scenarios architecture, room-supplies and interior-work passed on 390×844, 360×640, 844×390 and 1440×900. Repeated both narrow layouts after widening portrait framing. Inspected [outdoor loading](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Sawmill/Loading.png), [wide controls](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Sawmill/Wide.png) and the [remaining reserved board](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Sawmill/Reserved.png). In these development villages Runa walks to the sawmill, stays outside, delivers a log or takes a board and can still enter the warehouse. The earlier interiors sweep passed at 390×844 before framing adjustments. No WebGL or physical touch test. Other outdoor candidates await owner selection.

## Five more workplaces

- [x] 6. Check the five outdoor sites, other doors, log custody and recovery.
- [x] 7. Implement outdoor selection and loading, retire superseded room controls and update guidance.
- [x] 8. Verify mining, simulated player layouts, remaining rooms, strict validation, coverage and simulation.

The original access rule failed on the woodcutter. The full simulation suite, 680 properties and five Village Lab tests passed using the commands above, including mine access, depth, refining, reserved logs and restored public capacity. Unity Mac player rack-transfers and room-supplies passed at 390×844, 844×390, 360×640 and 1440×900. Also passed rack and interiors at 390×844. Reviewed [restored rack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Outdoor/Rack.png), [wide controls](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Outdoor/Wide.png) and [quarry](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Outdoor/Quarry.png) using development fixtures before the unrelated barn update in #285. WebGL and physical touch remain untested.
