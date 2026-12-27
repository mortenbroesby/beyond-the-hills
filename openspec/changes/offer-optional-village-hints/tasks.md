# Delivery

- [x] 1. Verify quiet defaults, reversible preference and welcome lifecycle.
- [x] 2. Integrate Settings and contextual Village guidance with existing views.
- [x] 3. Check simulation, same-build restore and Mac player across phone and desktop layouts.
- [x] 4. Review captures and validate strict specs and coverage.
- [ ] 5. Owner play review.

## Evidence on c8353cd plus this change

Unity 6000.3.31f1 ValleyBuild.Mac, scenarios `hints` and `demolition`, passed at 390×844, 844×390, 360×640 and 1440×900. Reviewed [off by default](../../../captures/HybridFjord/Hints/Default.png), [Village dock](../../../captures/HybridFjord/Hints/Dock.png), [checklist](../../../captures/HybridFjord/Hints/Guide.png) and [guest review shortcut](../../../captures/HybridFjord/Hints/Visitor.png). A fresh Runa journey covers solo actions, foreign save rejection, optional founding and timber. The test switches hints on, off and back on, opens the square and home categories, supplies test planks and bread, verifies pending beds and public shortage, advances to dawn, checks explicit welcome and restores the save. Proof preferences use a temporary key.

Passed `dotnet run --project Tests -c Release`, `dotnet run --project Tools/SimulationProperties -c Release --no-restore` (680 cases), `python3 -B Tools/VillageLab/test_lab.py` (5 tests), strict validation and cumulative coverage. WebGL and physical touch remain untested. Owner review remains open for how easily a new player finds the switch.
