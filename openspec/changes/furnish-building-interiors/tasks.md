## 1. Rooms
- [x] 1.1 Replace the stool with validated room layouts and private chest access.
- [x] 1.2 Extend world picking, gate entry and room interactions while keeping delivery and harvest controls.
- [x] 1.3 Check movement, transfers, saves and clock behaviour.
## 2. Evidence
- [x] 2.1 Verify the packaged player in portrait and landscape, update the guide and run strict OpenSpec and coverage.
- [ ] 2.2 Check a physical phone with the owner.
- [x] 2.3 Verify confirmed sleep to dawn, cancellation, continuing work and the two-bed housing rule.

## Evidence
- Based on timber PR #33 at `e6a85f0`. The two changes share the gate, inspector and resident picking.
- `dotnet run --project Tests -c Release` passed 41 groups. Cases cover five eligible site types, private chest custody, blocked paths, furniture limits, waking at the same gate after construction and two unchanged housing places.
- Built Unity 6000.3.31f1 with `Tools/unity-batch.sh` and `ValleyBuild.Mac`. The packaged `-valleyProof` passed at 390×844 and 844×390, including actual building picks, four interior camera bearings, chest access, cancelling and confirming sleep, same-build restore, foreign-build rejection and exit.
- Portrait [gate](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentRack.png), [placement](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageGrid.png), [furnished cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageFloor.png) and [chest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RoomChest.png). Landscape [sleep confirmation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SleepPrompt.png), [reverse view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageReverse.png) and [woodcutter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/InsideWoodcutter.png).
- Strict OpenSpec validation passed 37 items. Coverage passed against both `origin/main` and `e6a85f0`. Valley definitions and whitespace checks passed.
- The five rooms share a 3×3 cutaway. Private chests are access points for one existing inventory per resident. No extra storage capacity or separate production simulation. Physical phone usability remains open.
- [x] 2.4 Resolve the equipped-tool review on #36 with a regression check at a cottage chest.
  - Regression reproduced the missing room-aware operation. All 41 Release groups passed after sharing the chest access guard. The test stores an upgraded axe only after explicit unequip and checks remote rejection.
