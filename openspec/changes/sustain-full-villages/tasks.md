## 1. Connect growth to winter
- [x] 1.1 Exercise both planning paths from an ordinary start and characterize the first winter.
- [x] 1.2 Compare player orders on matched saves and verify every winter supper and replay.
- [x] 1.3 Run the simulation suite, validate OpenSpec and record evidence, limitations and the next owner decision in the economy roadmap.
- [x] 1.4 Verify review, remote main and automatic release. [#197](https://github.com/mortenbroesby/beyond-the-hills/pull/197) reached v222.

## 2. Prepare deliveries
- [x] 2.1 Check the staffing boundary and update Winter fires with remaining coverage and explicit preparation.
- [x] 2.2 Verify personal and Village controls on desktop and phone layouts, replay, and Village Lab comparisons.

## Evidence at v222

For the later shelter preference see [the matched follow-up](../shelter-expansion-homes/tasks.md).

Run `dotnet run --project Tests -c Release -- --full-winter`. Normal River Meadow, seed 7, full-length first year. Invite at the square with a 32-bed goal. Manual orders add a second bakery at 24. Interrupt shared hauling in autumn after reaching 32. On day 42 compare each save with one shared hauler restored in Winter fires. Count all 14 winter suppers and compare serialized replay at spring.

| Planning | Sheltered homes | Day 42 logs / target | No crew, logs burned / needed | Cold nights | Restore one, logs burned / needed | Cold nights |
| --- | --- | --- | --- | --- | --- | --- |
| Manual | 16 | 0 / 12 | 0 / 56 | 14 | 56 / 56 | 0 |
| Mayor | 2 | 24 / 24 | 24 / 112 | 11 | 112 / 112 | 0 |

All four branches served 448 portions, with no furnished homes and 32 neighbours at thaw. The initial reserve-only action could not staff the second village. The [new option](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/LaterFires.png) worked before demand resumed. Compare interventions within each pair. The two layouts also differ in construction and cannot isolate a planning advantage. Other seeds and owner pacing remain open.

The full Release suite passed 104 groups. Village Lab matched 3e606b2 daily records including state hashes across four maps and seeds 7 and 17, Normal 56 days and Hard five days. Normal replay and five Lab tests passed. These Lab openings have no invitations. Mac firewood and winter scenarios passed at 390×844 and 1280×720 including the Village action and personal view. This is simulated phone layout evidence.
