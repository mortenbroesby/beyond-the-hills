## 1. Windmill
- [x] 1.1 Share the continuous gate and cutaway camera while isolating hall equipment.
- [x] 1.2 Build the braced grinding floor and connect its spindle to the existing drive.
- [x] 1.3 Check gate, rotation, stock, work and hall regression in packaged play and record evidence.
- [x] 1.4 Inspect the wall tools from both sides of the mill without extra stock or blocked movement.

## Verification

- Built with `ValleyBuild.ProofMac` at dab9df0b. Ran `rack-transfers`, `bread-work` and `chest-scale` at 390×844, 844×390 and 1280×720. All nine passed. Reviewed the gate, eight bearings, grain delivery, active miller, rear rigging and hall regression. [Player views](../../../art-direction.md#building-interiors).
- The first pass cut the spindle support away with the wall. The revised bearing stays on the station. The hatch is decorative. At walking zoom the far side may leave the portrait frame. Village inspection fits the floor. The background is cached, as in the hall.
- `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. Physical phone and WebGL not tested. Owner feedback on the room at walking scale remains open.
