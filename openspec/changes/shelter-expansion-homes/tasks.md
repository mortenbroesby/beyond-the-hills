## 1. Compare ordinary growth
- [x] 1.1 Characterize two Normal seeds on each map before changing placement.
- [x] 1.2 Test selection, consent, fallback, access and replay and implement a bounded preference if supported.
- [x] 1.3 Repeat matched growth and full winter, check Lab, simulation and players, document evidence and limitations.
- [x] 1.4 Verify review, remote main and automatic release.

## Matched growth

Use `dotnet run --project Tests -c Release -- --shelter-growth` with the planner from 04a4427 and then the shelter preference. Day 42, standard Normal calendar, mayor, square, 32-bed goal, adult invitations and winter fires. Each row gives the same beds, population and day of reaching 32 in both runs. Nightly demand reflects occupied homes on day 42.

| Map | Seed | People / beds | Full on day | Sheltered homes before → after | Logs per night before → after |
| --- | --- | --- | --- | --- | --- |
| Meadow | 7 | 32 / 32 | 33 | 2 → 13 | 8 → 5 |
| Meadow | 17 | 32 / 32 | 29 | 8 → 16 | 6 → 4 |
| Pine | 7 | 32 / 32 | 29 | 14 → 16 | 5 → 4 |
| Pine | 17 | 32 / 32 | 29 | 13 → 13 | 5 → 5 |
| Crown | 7 | 18 / 18 | – | 9 → 9 | 3 → 3 |
| Crown | 17 | 20 / 20 | – | 10 → 10 | 3 → 3 |
| Inlet | 7 | 32 / 32 | 33 | 2 → 13 | 8 → 5 |
| Inlet | 17 | 32 / 32 | 29 | 8 → 16 | 6 → 4 |

No missed portions through day 41 or unreachable gates at measurement. Crown had no clear cottage site in the new run despite 40 and 41 planks. Test expansion options there separately. These comparisons do not establish an optimum for other seeds or account for all later uses of space.

Use `--full-winter` for the [paired winter](../sustain-full-villages/tasks.md) with an autumn hauling interruption. Meadow seed 7 under the mayor now needed 70 logs across 14 fires, down from 112. With deliveries off, 15 logs heated three nights. Restoring one shared hauler supplied 70/70 logs. Manual planning still needed 56. Both paths served all 448 portions with and without deliveries and replayed to spring.

## Verification

The full Release simulation passed 104 groups. The optional expansion run also restores a real cottage order and checks a repeated review. Village Lab matched 04a4427 across 448 Normal and 40 Hard village days without winter fires, including serialized state hashes. Normal replay and five Lab tests passed.

Packaged Mac scenarios winterhomes, firewood and stoneplots passed at 390×844 and 1280×720. The new scenario saved and reloaded on day 12 and reached [32 residents](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WinterHomes.png) with [four logs per night](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ShelteredReserve.png) on Normal Meadow seed 17. These runs use scripted invitations and a desktop phone layout. Owner assessment of the layout and timing remains open.

[Reviewed and merged #198](https://github.com/mortenbroesby/beyond-the-hills/pull/198). 5df1612 reached v223 after one owner-approved retry. The first export failed at startup.
