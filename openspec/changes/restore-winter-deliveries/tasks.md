## 1. Act on a short reserve

- [x] 1.1 Test the boundary, diagnosis, restored delivery and ordinary growth through winter.
- [x] 1.2 Add two forecast horizons and a Village-only hauling action using current dispatch rules.
- [x] 1.3 Verify desktop and phone layouts, Runa and recovery.
- [x] 1.4 Compare Lab, simulation and replay, publish evidence and update roadmap.
- [x] 1.5 Verify reviewed main and public release. [#186](https://github.com/mortenbroesby/beyond-the-hills/pull/186) shipped in v211.

## Evidence

Run `dotnet run --project Tests -c Release -- --winter-growth`. On River Meadow Normal seed 7, manually build and welcome to 16, enable heating and interrupt shared hauling at the start of autumn. On the final autumn morning both calendars had 0 of 9 reserve logs. Compare copies of each save through thaw.

| Day of decision | Haulers | Logs burned | Cold nights | Missed winter portions |
| --- | ---: | ---: | ---: | ---: |
| 21 | 0 | 0/21 | 7 | 0 |
| 21 | 1 | 21/21 | 0 | 0 |
| 42 | 0 | 0/42 | 14 | 0 |
| 42 | 1 | 42/42 | 0 | 0 |

All four retained 16 residents. This deliberate transport interruption measures recovery, not typical winter difficulty. Other seeds and larger winter settlements remain tuning questions.

- Release Tests passed 103 groups including a blocked rack, full stores, inbound claim, first winter fires, delivered fuel and cold recovery. Eight Normal 56-day Lab starts with replay and eight Hard openings matched v210. Five Lab tests passed.
- Mac firewood, winter and pacing passed at 390×844 and 1280×720. [Last autumn morning](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/AutumnMeals.png) and [crew action](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WinterCrew.png) used a prepared eight-person village. Runa saw the shortage and could still donate without crew controls. The reserve reached six logs after delivery. Physical phone and owner pacing are open.
