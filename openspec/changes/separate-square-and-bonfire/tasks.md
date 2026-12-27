## Separate civic and evening life

- [x] 1. Protect square placement, farm boundaries, planner and scenario layouts.
- [x] 2. Add independent bonfire construction, starter location, evening visits and restore checks.
- [x] 3. Show distinct paving, benches, flame and grouped placement controls.
- [x] 4. Exercise simulation and packaged views, inspect joystick and whole screens, validate coverage and record limitations.

- [x] 5. Open the starting view and verify real building choices, cancellation, restore and independent play.

- [x] 6. Clear decorative bushes from the centre, inspect all bearings and verify the cart from the new forecourt.

## Evidence

Follow-up to the first-hour ledger on main in #346 (a0e5b8d9). Decisions 01, 08, 16, 18, 19, 27 and 30. The owner selected separate entertainment and asked for an open first view.

- `dotnet run --project Tests -c Release` passed. VillageScenarioChecks exercised all four entrances, the farm and painted field in either order, busy and clear sites, actual visitors, shared memories and restore. The six first-hour runs reached day 13. Both planners fed 14 of 14 and celebrated on day 8 (Normal 2002 seconds, Easy 2031). Manual villages kept six residents and solo stayed independent. No frame or fire consumes the four remaining planks.
- Packaged Unity ProofMac at 390×844, 844×390 and 1280×720. Under Builds/Hour-{width}-quick-village, VillageStart, FirstSite, Stories and Morning0–3 show the clearing, movable site, fire and rotated layout. Tested cancel, confirm, reload, two storytellers and a saved friendship. Under place-square, SquareCard, SquarePlan, SquareDay, BonfirePlan and BonfireDay cover independent placement and save. Village controls and construction cards sit against the bottom edge.
- Inspected QuickRuna and the dock scenario Solo and Founded Rest, Drag and Release on both mobile layouts. The base stays at the lower left beside the action bar. Mouse has no joystick. Also ran square, first-gathering and after-work at 390×844. Cart-day now uses a walk from the trading road and opens stock directly when already within reach of the hall forecourt.
- `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and staged whitespace check. No physical device or web acceptance and no manual deployment. Owner playtest question remains whether the opening spacing feels right. Vegetation clearing for confirmed building plans follows separately.
