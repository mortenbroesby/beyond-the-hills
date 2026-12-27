## 1. Stone and shelter

- [x] 1.1 Characterise geology, replenishment prevention, yield, winter costs, shelter and replay.
- [x] 1.2 Implement town and player feedback. Verify both roles and player sizes.
- [x] 1.3 Run matched Lab controls, full simulation, OpenSpec and record evidence in the roadmap.
- [x] 1.4 Verify review and live browser checks.

## Stage 6a.iii evidence

- `dotnet run --project Tests -c Release` passed 92 groups. Use `-- --stoneplots`. Meadow seed 7 with discovery staged and trees cleared, completed quarries at (−13,0) and (13,0) previously produced one stone each. First cuts at 198 and 206 ticks now produced one and two. That comparison measures production. A separate Crown trial delivered sixteen stones from eight cuts. Interrupted work spent nothing, rebuilding on the same seam gave ordinary yield and a gold fitting stacked. Verified reserve bounds, replay and personal ore separation.
- Four occupied homes in the heat fixture cost two logs exposed or one sheltered. Three stored logs covered one or three nights respectively. Checked actual winter consumption, disabled heating, furniture, empty homes, a neighbour disappearing and a discovered Pine ridge. These are isolated fixtures, not a town layout recommendation.
- Village Lab winter.json against 6a.ii, four 56-day replays and five Lab tests passed. Meadow 7 and 17 matched excluding hashes. Pine day-two stone rose from 15 and 14 to 18 each. At day 56 Pine 7 stored 40 instead of 41, Pine 17 stored 41 both times. Totals stayed at 968 baked, 1,792 diners, zero misses and zero departures. Default trials do not enable heating.
- ValleyBuild.Mac stoneplots, winter, families and hearth passed in 390×844 and 1280×720. [Highland preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HighlandSeam.png) showed eight cuts, the inspector and another highland plot after restore showed five. Checked bridge rejection, rotation, [shelter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallShelter.png), named residents and Runa handoff. Physical phone and tuning remain open.

[Review and public checks](https://github.com/mortenbroesby/beyond-the-hills/pull/169) on v195, 1516729. Physical phone remains untested.
