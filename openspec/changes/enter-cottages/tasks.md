## Trial
- [x] 1. Test gate, floor, removal and unchanged housing.
- [x] 2. Connect walking, entry, floor and exit to resident play.
- [x] 3. Check simulation and OpenSpec.
- [x] 4. Verify player recovery and portrait play before acceptance.

## Replace the floor plan

- [x] 5. Integrate optional tutorials, projected cottage selection and chest precedence. Test walking to any free square without crossing furniture.
- [x] 6. Replace the floor-plan panel with the selected room treatment, walking resident, placement and safe exit.
- [x] 7. Check portrait and landscape captures, actual projected picks, village time, role controls, same-build restore and foreign-build rejection. Track CI on the PR head. Record outstanding human review separately.

## Evidence for [PR #28](https://github.com/mortenbroesby/beyond-the-hills/pull/28)

- Integrated main through 9e54608. The original implementation began at 6ee7256. The owner selected the 3D cutaway and black surround after seeing the floor-plan trial.
- `dotnet run --project Tests -c Release` passed 37 groups using .NET SDK 8.0.416. The room test visits every open cell around each legal stool position.
- Built with Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `ValleyBuild.Mac`. The same player passed `-valleyProof` at 844×390, 390×844 and 1440×900. Cases 394 and 420–427 exercise projected exterior selection, entry, rejected taps on black and the doorway during placement, walking around a stool, four interior bearings, time, checkpoint recovery, removal and exit at the gate. The suite also checked foreign-build rejection, village orders, optional tutorials, movement, harvest priority, private chests and Craft.
- Inspect [walking inside](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageFloor.png), [portrait placement](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageGrid.png) and the [opposite bearing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageReverse.png). The stool is the only furnishing. The house remains a two-bed cottage.

## Human review

- [ ] Try a physical phone. Walk from the threshold to the opposite corner, turn twice, place and remove the stool, then check the outside gate. Review touch comfort and the scale of the room. No Windows or WebGL proof for this slice.
