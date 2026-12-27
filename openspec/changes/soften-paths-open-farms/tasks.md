## 1. Rural layout
- [x] 1.1 Cover farm clearance and maintain it when the mayor places farm, neighbour or another field.
- [x] 1.2 Replace road masonry with worn earth and remove automatic field fences.
- [x] 1.3 Verify simulation, path and harvest views and update the guide.

## Evidence

- The initial clearance check failed in Building Rush beside the farm at (-10,5). A second check caught crops touching even after separating building yards. The final layout passes both checks in the demo villages and at the mayor's first farm order and fourteen game days after restore. The stress scenario retains all twelve orders and completes them within 120 seconds.
- `dotnet run --project Tests -c Release`, `python3 Tools/production.py --check`, `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict` passed.
- Unity 6000.3.31f1 ProofMac at 1320 × 840 passed `splines`, `fields` and `scenarios`. Inspected Footpaths, BridgeRoad, VillageBarley, EstablishedvillageFields and BuildingrushFields. Earth paths meet the deck and follow the branch. Workers harvest open rows and grass separates neighbouring plots. Captures remain outside Git. WebGL and physical phones remain unverified.
