## R1 · Implementation review

- [ ] 1. Check entrance visibility, name and reach on mouse and phone with the owner. Compare one free 24-slot chest with the current backpack alone.
- [x] 2. Test two residents, limited room, stack freshness, unequipping, ore, loans, job cargo and blocked transfers. Implement private storage in the simulation.
- [x] 3. Prove role changes, camp completion, permanent departure, corrupt data rejection, same-build restore and foreign-build rejection.
- [x] 4. Connect entrance and Pack, show exact transfer amounts and test cancellation without changing stock or orders.
- [ ] 5. Replay the first harvest with hints off, all four bearings and both starting roles on desktop and phone. Attach captures, PR and build. Review capacity before placeable storage.

## Evidence for [PR #21](https://github.com/mortenbroesby/beyond-the-hills/pull/21)

`dotnet run --project Tests -c Release` passed 35 groups including private storage, partial stacks, equipment, camp completion, job custody and permanent departure. First Mac run caught a chest hit overlapping wheat in the third rotation. Give crop selection priority over chest picking. Pack access remains available from all bearings.

[Entrance](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChestGate.png) · [Paired inventories](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PersonalChest.png) · [Phone tabs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChestPhone.png)

Unity 6000.3.31f1 macOS player with `-valleyProof` at 1280×720 and 390×844 passed the harvest rerun, both roles, foreign-build rejection and cases 410–417. Three angles expose the finished hall chest. The opposite diagonal falls back to Pack access. Chrome mouse and touch emulation stored three logs, retrieved one and stored the unequipped pickaxe. Review the 24-slot trial on a physical phone before adding placeable chests.
