## 1. Keep services outside
- [x] 1.1 Limit the room camera and steering to modeled interiors.
- [x] 1.2 Move existing services, stock and furniture access to the building.
- [x] 1.3 Update packaged checks and guidance for the new routes.
- [x] 1.4 Verify personal and village actions, other destinations and converted interiors.

## Verification

- Built with `ValleyBuild.ProofMac`. At 390×844, `interiors` swept every building and two special destinations. Only the hall and mill rendered rooms. Both passed floor projection checks at four bearings.
- `village-rooms`, `cottage-services`, `warehouse-chests` and `chest-transfer` exercised ordering, delivery, save and restore, paid placement, sleep, ownership and transfers. `chest-scale`, `cabin-life`, `nearby`, `hearth`, `rack-transfers`, `room-supplies`, `bread-work`, `interior-work` and `service-work` checked access, real stock and staff. Inspect the [portrait captures](../../../captures/BuildingServices).
- Ran `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. No physical phone or WebGL run. The next modeled building is a separate decision.
