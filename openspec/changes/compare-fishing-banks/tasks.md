## 1. Compare banks

- [x] 1.1 Characterise six sites across four maps and compare real deliveries with the same deadline.
- [x] 1.2 Match preview and dispatch, rotation, invalid sites and future walls.
- [x] 1.2a Compare a pinned plan with another bank and restore its orientation.
- [x] 1.3 Add the placement guidance, trial pair and player checks with recovery and role boundaries.
- [x] 1.4 Run simulation, Village Lab, OpenSpec and both layouts and update roadmap.
- [x] 1.5 Verify reviewed main and public release. [#196](https://github.com/mortenbroesby/beyond-the-hills/pull/196) reached v221 on 3e606b2.
- [ ] 1.6 Owner evaluates the incentive to settle on the coast.

## Six supper deadlines

Run `dotnet run --project Tests -c Release -- --banks`. One prepared seed per map, built hall, starting bridge, three planks, Workshop practice, cleared yards, eight diners and three loaves. Order one hut at 09:00. Times at 1× include both directions of walking in the preview. Actual first delivery also includes construction, dispatch and casting. Only fish at the hall feed anyone.

| Valley | Hut | Cast | Hall walk | First fish | Delivered by 20:00 | Fed |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| Meadow river | 3, 0 | 7, −1 | 8.5s | 27.5s | 7 | 8 |
| Pine river | −3, −1 | −8, −1 | 9.6s | 28.8s | 7 | 8 |
| Crown river | 1, −3 | 6, −6 | 13.4s | 34.0s | 5 | 8 |
| Crown sea | 12, −13 | 12, −18 | 44.6s | 79.1s | 1 | 7 |
| Inlet river | 3, 0 | 7, 0 | 8.0s | 27.0s | 8 | 8 |
| Inlet sea | 0, −18 | 3, −23 | 28.6s | 57.2s | 3 | 8 |

Only Crown and Inlet have sea. The two measured beaches took longer. This does not rank every site or establish a distinct coastal reward. A delayed order or changed staffing can change supper. No catch bonus, harbour or change to resident casting.

## Checks

All legal rotations at these sites matched the constructed route. Actual dispatch matched the selected bank. Mac banks passed at 390×844 and 1280×720 including [river](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverWalk.png), [sea](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SeaWalk.png), pin and swap with rotation, cancel, restore during the trip, supper and regular checkpoint isolation. Fisher and stoneplots passed at both sizes. The trial starts one bearing around from the default to keep the hall clear of the plan.

104 simulation groups and five Village Lab tests passed. Eight 56-day Normal histories with replay and eight Hard openings matched v220. Physical phone and owner assessment remain open.
