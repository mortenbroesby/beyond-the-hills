- [x] 1. Gate routes and voyages on player-built spans, including restore.
- [x] 2. Add coastal relief, terrain rendering, preview and fishing.
- [x] 3. Check bridge orders, workers and crossings on Mac and in simulation.
- [ ] 4. Owner playtest on phone and art review.

## Evidence on 826ccfa

- `dotnet run --project Tests -c Release` passed 30 groups. The bridge tests cover missing and duplicate spans, supply reserves, delivery, interruption, work and restore, alternate routes, wheel clearance, and sea fishing. The three valleys reached housing and bread with the steward without a bridge.
- Unity 6000.3.31f1 `ValleyBuild.Mac`, then `-valleyProof` at 1280 × 720 and 390 × 844 both logged `VALLEY PASS 30`. Frames 368–373 order the bridge, restore it during work, and fish from a real beach. Earlier travel fixtures explicitly supply the deck they exercise. The narrow view is a resized Mac window.
- [Valley choices](../../../captures/ChooseValley.png) · [Plan](../../../captures/BridgePlan.png) · [Worker](../../../captures/BridgeWork.png) · [Crossing](../../../captures/BridgeDone.png) · [Coast](../../../captures/Coast.png) · [Portrait plan](../../../captures/PortraitBridgePlan.png) · [Portrait coast](../../../captures/PortraitCoast.png)
- The sea uses the same shoreline for terrain, fishing and land checks. Widening and bending come from the three river profiles on 238862c. The first span uses a single plank for tuning. Bridges cover straight one-tile channels only. Larger spans, lakes and harbour trade remain open. The separate difficulty change owns the Easy starting bridge.
