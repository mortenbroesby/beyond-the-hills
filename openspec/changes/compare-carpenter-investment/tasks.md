## 1. Compare household investment

- [x] 1.1 Run matched Normal branches over several days across four maps.
- [x] 1.1a Compare four bunk upgrades with four furniture orders and link the existing bunk decision.
- [x] 1.2 Check eligible and paused residents, destinations and order safety.
- [x] 1.3 Show the benefit and verify controls, recovery and both layouts.
- [x] 1.3a Verify the temporary one-plank trial and regular save isolation.
- [x] 1.3b Verify role-specific controls and correct bunk order status.
- [x] 1.4 Validate OpenSpec, simulation and Village Lab and update the roadmap.
- [x] 1.5 Verify reviewed main and automatic public release.
- [ ] 1.6 Owner evaluates whether the tradeoff warrants expansion.

## Five days after Joinery

Run `dotnet run --project Tests -c Release -- --carpenter-return`. On seed 7 of each Normal map, Liv planned five days, then the player built a school and studied Practice, Sawing and Joinery. Each day-seven start had eight adults. The first opening used automatic sawmills throughout. The second targeted four planks during setup, then returned to automatic at comparison time. No visitors were accepted. This excludes the common research cost, potential new workers and winter heat savings.

Seconds at 1× to complete all orders and hold at least 40 available planks, sampled each simulation second and rounded up. Each row starts four copies of the same valley.

| Map | Starting planks | Keep stock | Shop alone | Shop and four tables | Shop and four bunk sets |
| --- | ---: | ---: | ---: | ---: | ---: |
| Meadow | 41 | 0 | 10 | 70 | 70 |
| Pine | 41 | 0 | 14 | 99 | 100 |
| Crown | 41 | 0 | 14 | 101 | 101 |
| Inlet | 41 | 0 | 10 | 70 | 70 |
| Meadow | 5 | 413 | 420 | 467 | 468 |
| Pine | 5 | 456 | 460 | 518 | 518 |
| Crown | 5 | 454 | 460 | 480 | 514 |
| Inlet | 5 | 413 | 420 | 467 | 468 |

All 32 branches ended with 22 loaves and no missed diners. The first two policies made 0 or 36 planks and spent 0 or 1, ending at 41 or 40 respectively. Both full investments made 6 or 42 and spent 5, ending at 42. A sawmill starts below 40 and delivers three at a time after Sawing. The extra plank follows from batch size. Tables gave eight residents a work benefit, while bunks added eight beds. These measurements do not establish a general payback period.

## Player and regression evidence

Mac joinery, meals, bunks and hearth passed at 390×844 and 1280×720. [Order](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OnePlank.png), [inspect a second cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ReviewBunks.png) and [check the table](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/TableBenefit.png). Both purchases survived restore. Checks include a recovered set, correct status, paused benefits, children, the tavern, Runa's workplace and regular progress after trial exit.

103 simulation groups and five Village Lab tests passed. Eight 56-day Normal histories including replay and eight Hard openings matched v219. Physical phone and owner assessment remain open.

[Reviewed #195](https://github.com/mortenbroesby/beyond-the-hills/pull/195) landed at 6c44a7a. [Automatic v220](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/51031616715) matched the public manifest. Desktop and phone-sized Chrome showed four beds after delivery or 20% for the furnished pair and 15% for the others.
