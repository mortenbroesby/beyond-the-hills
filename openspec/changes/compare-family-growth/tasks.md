## 1. Compare ordinary households

- [x] 1.1 Run matched paths on two maps with delivered bunks and restored progress.
- [x] 1.1a Show the next child in Families and verify missed meals, bed loss, maturity, restore and both player layouts.
- [x] 1.2 Report meals, arrivals, maturation and blocked beds. Update the roadmap and player guidance.
- [x] 1.3 Check simulation, Lab and OpenSpec.
- [x] 1.4 Verify reviewed main and public build. [#185](https://github.com/mortenbroesby/beyond-the-hills/pull/185) shipped in v210.

## Matched starts

Run `dotnet run --project Tests -c Release -- --family-growth`. On River Meadow Easy and Pine Steps Normal, seed 7, build manually to 12 with the square, learn Joinery and complete a carpenter on day 6. Copy that village and order two bunk upgrades per path. Observe 12 dawns to day 18. Both maps gave the same results.

| Policy | Welcomed | Born | Adults on day 18 | First day with 16 adults |
| --- | ---: | ---: | ---: | --- |
| Family growth off, welcome immediately | 4 | 0 | 16 | 10 |
| Family growth on, keep guest waiting | 0 | 3 | 15 | One bed held for guest |
| Family growth on, welcome after first birth | 3 | 1 | 16 | 12 |
| Family growth on, welcome immediately | 3 | 1 | 16 | 12 |

No missed portions after branching. In each household path the first child arrived on day 8 and could work on day 12. Replayed a dawn from a save with children. The final guest retained a bed when left waiting. Other seeds, Hard difficulty and owner judgement of the pacing remain open.

## Verification

- Release Tests passed 103 groups. Focused family checks cover an unhoused child, a missed supper, the last portion going to a child, growth with the trial stopped and recovery.
- Mac families and square passed at 390×844 and 1280×720. [Tor at three nights](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/NextWorker.png) became an adult at dawn while Astrid waited. Runa can read the forecast but cannot change the trial.
- Eight 56-day Normal Lab runs with replay and eight Hard openings matched v209. Five Lab tests passed. These compare default play. The ordinary household experiment above exercises optional growth.
