## 1. Quarry comparison

- [x] 1.1 Run matched local, river, remote, highland and coast trials. Record the baseline and decide on tuning.
- [x] 1.2 Show actual route estimates. Verify yield, arrivals, capacity, depletion, rotation and replay.
- [x] 1.3 Run simulation, Village Lab, OpenSpec and both player layouts. Record trade-offs in the roadmap.
- [x] 1.4 Verify review and live release.

## Matched sites

Run `dotnet run --project Tests -c Release -- --quarry-trips`. Seed 7 Easy, explored and cleared yards, one completed quarry and a single worker without fittings. One simulation minute equals 72 seconds at 1×. Each trial starts with zero public stone. Count stock at 1,200 and 2,400 ticks. Walking estimates are both legs in real seconds at 1× and exclude cutting, acceleration and delays. First arrival is measured from the start in ticks. Locations and bearings are fixed in [QuarryTripChecks](../../../Tests/QuarryTripChecks.cs).

| Site | Walk at 1× | First arrival | Delivered by 72s on 1516729 | Now at 72s | Now at 144s |
| --- | ---: | ---: | ---: | ---: | ---: |
| Meadow, Pine or Inlet inland | 2.2s | 117 | 10 | 10 | 20 |
| Meadow river | 4.2s | 151 | 7 | 7 | 15 |
| Pine river | 4.3s | 153 | 7 | 7 | 15 |
| Inlet river | 3.2s | 135 | 8 | 8 | 17 |
| Inlet coast | 25.3s | 503 | 2 | 2 | 4 |
| Pine ridge | 6.3s | 186 | 8 | 12 | 20 |
| Crown ridge | 7.6s | 207 | 6 | 10 | 19 |
| Meadow ridge | 36.4s | 687 | 1 | 2 | 6 |
| Meadow far bank | 13.9s | 313 | 4 | 6 | 14 |
| Pine far bank | 29.5s | 572 | 2 | 4 | 8 |
| Crown far bank | 22.0s | 447 | 2 | 4 | 10 |
| Inlet far bank | 18.0s | 381 | 3 | 6 | 12 |

Rich cuts previously needed a second trip. Pairing stones doubles the first minute's deliveries against an exhausted seam at each crossing. The Pine ridge wins early then ties the plain. The tested far banks still lag local rock. These are sample sites, not optimal routes. Coast applies only where present. Crown's nearby ridge is its local control.

A gold bonus stays at the quarry for pickup. Tested interruption, one free slot, validation, no premature credit, route agreement after construction and same-build recovery in transit. Mac stoneplots and access passed at 390×844 and 1280×720. The far bank test stages discovery. The 94 simulation groups passed. Physical phone and owner acceptance remain open.

Village Lab replay verified eight Normal mayor runs, 56 days each on seeds 7 and 17 across the four maps. Everyone ate and all eight beds were available at the end. Hard opening.json missed only supper one on all eight runs. Five Lab unit tests passed. Strict OpenSpec validation and cumulative coverage checked against 1516729.

Review regression on ece4d0a. Filling storage during a rich cut, restoring and freeing two slots previously split the pickup. The site now retains the pair until a worker collects it or a personal withdrawal breaks it up. Replayed the held pair and kept gold separate.

[Review and v196 verification](https://github.com/mortenbroesby/beyond-the-hills/pull/171) include mouse and emulated touch placement, cancellation and Runa handoff at 31e9308.
