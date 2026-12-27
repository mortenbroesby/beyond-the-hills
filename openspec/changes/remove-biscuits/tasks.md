## 1. Simplify the bakery
- [x] 1.1 Cover the retained bread route, Iron tor and civic opening and remove alternate production and data.
- [x] 1.2 Remove presentation, controls and obsolete guidance, then verify the affected paths.

## Verification

- Iron tor initially failed the one-loaf expectation. The Release suite now verifies payment, recall, ore, bread-only inputs, batch accounting, seasonal opening without food loss and recovery. Both ResearchBalance programs passed after integrating #308.
- Ran `python3 Tools/production.py --check`, `python3 -B Tools/test_production.py`, `dotnet run --project Tests -c Release`, cumulative OpenSpec coverage and strict validation.
- Unity 6000.3.31f1 Mac player proofs passed. Checked BakeryControls in bread-staff at 390×844, 844×390 and 1280×800. The Staff button fills the remaining row. Reviewed Stock, BakeryFlour, ChainEntry, HallOpening and Open in goods, room-supplies, chain and stave at 390×844. The frame proof replenishes its own stock because the timber reserve leaves only 22 spare planks before the 24-plank frame.
- Meadow at 390×844 checked the lower-left joystick at rest, founding, foreign build rejection and same-build recovery. No steering changes. Physical phone, WebGL, live rotation and drag were not retested. Evidence stayed in local build output.
- Underground review only. The quarry opens a three-level mining dialog. The cave uses interior movement with combat and retreat. No underground gameplay or input changes.
