## 1. Deeper family home
- [x] 1.1 Cover the new dimensions, bearings, gate and neighbouring routes.
- [x] 1.2 Lengthen the model through construction, update shared placement rules and check existing settlements.
- [x] 1.3 Verify simulation, recovery and packaged views.

## Verification

- Decisions 08, 18 and 27. Wall depth is 2.76 instead of 1.48. The gate stays on the short end. The plot is 3×4 including its approach.
- Passed `dotnet run --project Tests -c Release` and WinterChecks.SpaceTrial. Check all bearings, blocked access, price and the extra occupied row.
- ValleyBuild.ProofMac passed homes and scenarios at 390×844, 844×390 and 1280×720. Inspected Family0, Family1 and Family2 against the old roof and entrance. Side windows remain full size. Entry, stage bounds and recovery passed. Access, large-homes and quick-village passed in portrait. Meadow passed on desktop including foreign checkpoint rejection.
- No HUD changes. The dock stays on the bottom edge and the joystick stays in its corner in QuickRuna. Physical touch and Web remain untested. Owner can inspect the side view in Building rush.
