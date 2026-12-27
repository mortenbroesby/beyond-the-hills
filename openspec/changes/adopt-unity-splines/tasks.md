## 1. Adopt Unity Splines
- [x] 1.1 Resolve and lock Unity Splines in the production project.
- [x] 1.2 Render constrained banks, paths and field rails from spline samples.

## 2. Verify
- [x] 2.1 Check route connectivity, crossings, bank alignment and fence clearance against the simulation.
- [x] 2.2 Inspect player views and record verification and platform limits.

## Verification

- `dotnet run --project Tests -c Release` passed including road travel, clearance, bridges and checkpoint recovery. `python3 Tools/production.py --check`, `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict` passed.
- Unity 6000.3.31f1 `ValleyBuild.ProofMac`, then `-valleyScenario splines` and `-valleyScenario fields` at 1320 × 840 passed. Checked every River Meadow row, the full route mask against Town, all 16 combinations of exits and transformed fence vertices against tilled soil.
- Inspected OpenWater and BridgeRoad at the same camera. No paving crossed open water. Both paved ends met the deck. Footpaths showed the hall branch and rounded elbow. The first RiverBend capture showed steps at width changes. Constraining smoothing to a quarter tile softened them while preserving exact crossing centres. VillageBarley showed the opening and harvest alongside the barn.
- Reproduce with those scenarios. Captures stay outside Git. WebGL and physical phones remain unverified. Next check is bank filtering on mobile hardware.
