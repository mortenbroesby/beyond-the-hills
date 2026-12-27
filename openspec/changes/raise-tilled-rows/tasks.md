## 1. Raised field rows
- [x] 1.1 Check soil relief, joins and exposed edges in the player.
- [x] 1.2 Shape the terrain-following ridges, shade the soil and align grain.
- [x] 1.3 Inspect partial tilling, crops and harvest and record results.
- [x] 1.4 Soften only the outer boundary and inspect adjacent tilled squares.

## Verification

- Unity 6000.3.31f1 `ValleyBuild.ProofMac` with `-valleyScenario fields` first rejected the previous flat surface with “Expected two raised planting rows”. The new mesh passed the same test for partial tilling, staggered planting, a restored sheaf delivery and the end of one round before clearing. The player measured terrain-relative crests, trough sides and neighbouring end heights.
- Inspected Tilling, VillageBarley and FieldHarvest at 1320 × 840. Stakes remain on unworked cells, and the two soil ridges remain legible on harvested squares. The `scenarios` proof also passed. Established village and Building rush showed continuous rows with distinct fields. Captures kept outside Git.
- `dotnet run --project Tests -c Release`, `python3 Tools/production.py --check`, `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict` passed. WebGL and physical phones untested.
- Next design question is whether carrots should start in personal gardens or crew-managed fields. See the [follow-up](design.md#follow-up--more-things-to-plant).
- The first feathered version lost interior tiles during rendering. Keeping local coordinates in UV2 fixed that problem. Rechecked all eight neighbour flags and mesh coordinates in the player. Replayed both scenarios and compared the same harvested L-shaped plot and both village views. The joined soil stayed continuous while the outer 0.15 tile softened into grass.
