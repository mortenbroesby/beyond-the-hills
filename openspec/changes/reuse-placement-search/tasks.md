- [x] 1. Characterize current building placement outcomes and crowded planning cost.
- [x] 2. Reuse the search within each candidate and challenge disconnected gates and changed obstacles.
- [x] 3. Compare placement, simulation and replay outcomes, timing and packaged crowd checks.

## Results on f30bbf88

One proposed yard owns a two-ended search. After a door connects, its visited cells are known to reach the anchor and its unfinished frontier joins the anchor queue. A blocked door aborts the proposal. The next proposal increments the search stamp and resets the queue. No gameplay or checkpoint data was added.

In a temporary .NET 8 Release harness with DOTNET_TieredCompilation=0, create CrowdedValley and step 1,752 times at 0.05 s. Time the next Tick only. Run eight fresh towns per process and drop the first. Two matched pairs in opposite order chose Forester (11, −10), facing 1, every time. Median elapsed time across 14 measured steps per version fell from 5.21 to 1.80 ms. This measures a particular planning step, not frame rate.

Compared CanPlace, blockedAccess and both SlopeOptions flags byte for byte for 14,400 cases. Use InhabitedVillage(9, Easy, false), CrowdedValley, NewSettlement(10, Meadow, Easy) and NewValley(32, Easy mode). Test Cottage, Farm, Forester and Warehouse on both axes from −14 to 14 in steps of two, all four bearings. All matched including 150 cases with slope options. The separate OrientationChecks fixture blocks a later door then clears it.

Release Tests with --building-rules, --earth and all groups, Tools/SimulationProperties and the 144-record --settlement-trace comparison passed. Unity 6000.3.31f1 ProofMac crowd passed at 1280×720. No Web or physical device timing.

## Integration after #439

- [x] Compared CanPlace and blockedAccess in the same 14,400 cases against the restored meadow on 1253af86 with #435. All matched (2,874 accepted). Release Tests --building-rules passed, including a blocked later door and a retry after clearing it.
