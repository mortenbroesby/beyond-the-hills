## 1. Find the limiting order

- [x] 1.1 Test target diagnosis and compare matched expansion and recovery.
- [x] 1.2 Connect the board to the existing workshop controls.
- [x] 1.3 Check both layouts, save recovery and personal separation.
- [x] 1.4 Validate simulation, Lab and OpenSpec. Update evidence and roadmap.
- [x] 1.5 Verify reviewed main and public release. [#188](https://github.com/mortenbroesby/beyond-the-hills/pull/188) reached 06d4022 and [v213](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50999411886).

## Matched building orders

Run `dotnet run --project Tests -c Release -- --hall-growth`. On Normal seed 7 Liv manages five days with sawmill and quarry targets set to four as sites open. Take charge, build the square and complete the crossing and staffed study. From the same day-seven dawn choose each trade separately, welcome visitors and build to sixteen beds while trying to fund footings. Leave orders alone or restore automatic targets as the hall identifies a met target. Compare two days. Times are seconds at 1× rounded up, sampled once per simulation second. The control prints zero for a payment that never occurred.

| Map | Beds with low targets, either craft | Beds after lifting targets, Stonecutters / Millwrights | Footings after lifting targets, Stonecutters / Millwrights |
| --- | ---: | ---: | ---: |
| Meadow | 54 | 64 / 62 | 88 / 106 |
| Pine | 66 | 75 / 72 | 105 / 119 |
| Crown | 64 | 65 / 70 | 60 / 76 |
| Inlet | 54 | 64 / 62 | 88 / 106 |

All sixteen villages finished with nine residents, sixteen beds and no missed portions over the comparison. None of the eight controls could pay. Restoring both targets let all eight pay. It also delayed the final cottage by 1–10 seconds. Stonecutters consistently helped these stone-heavy footings. Millwrights won the housing race on three maps. This is a deliberate low-stock policy on one seed. It does not imply a general ranking or justify an automatic order change.

## Verification

- Release Tests passed 103 groups. Focused river craft checks covered multiple suppliers, held timber, automatic and suspended orders, returning cargo and restore. Eight Normal 56-day Lab starts with replay and eight Hard openings matched v212. Five Lab tests passed.
- Mac hallorders, orders, halltrade, ambition and offers passed at 390×844 and 1280×720. The prepared [eight-stone limit](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallLimit.png) survived restore. [Quarry orders](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallQuarry.png) opened without lifting the limit. Choosing Auto target gave no immediate stone. Deliveries allowed separate payment. Runa retained her personal post. Physical device and owner evaluation remain open.
