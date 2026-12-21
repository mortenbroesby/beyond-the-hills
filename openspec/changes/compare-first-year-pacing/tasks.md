## 1. Pacing trial

- [x] 1.1 Characterise season edges, projections, restore and ordinary later years.
- [x] 1.2 Implement opt-in first year and readiness, check desktop and phone layouts.
- [x] 1.3 Run paired years and default Lab controls. Record limitations and update roadmap.
- [x] 1.4 [Review and four live browser journeys](https://github.com/mortenbroesby/beyond-the-hills/pull/164) verified on v189.
- [ ] 1.5 Owner reviews pacing and severity before a change to defaults.

## Stage 4c evidence

Run `dotnet run --project Tests -c Release -- --pacing`. Seed 7, mayor planning on River Meadow and Pine Steps, heating from hall completion. The table shows each individual run's outcome, identical on the two maps. No manual invitations or player deliveries.

| Difficulty | Season length | Missed portions in week one | Missed thereafter | Winter fuel used / needed | Spring day |
| --- | --- | --- | --- | --- | --- |
| Easy and Normal | 14 | 0 | 0 | 28 / 28 | 57 |
| Easy and Normal | 7 | 0 | 0 | 14 / 14 | 29 |
| Hard | 14 | 8 | 0 | 28 / 28 | 57 |
| Hard | 7 | 8 | 0 | 14 / 14 | 29 |

All 12 reached the thaw with eight people, eight beds and 22 loaves. The shorter calendar halves time to first winter and total winter demand. These stable settlements do not establish balance for larger villages or manual builders. Avoid attributing the early Hard shortage to winter.

- Release simulation passed 87 groups, including the first two years and next-day weather and sunrise. Village Lab winter replay matched the four default 56-day histories excluding state hashes. Five Lab tests passed.
- ValleyBuild.Mac pacing, mayor, seasons and winter passed at 390×844 and 1280×720. The first pacing fixture jumped to autumn with an invalid unserved starter meal. Serving that meal before staging the boundary fixed the fixture. The repeated pacing scenario verified both restores, year two and a fresh standard start. Save validation is unchanged.
- Inspected setup, short and full outlooks, winter and following spring. Only a staged Mac boundary test and headless full years so far. Physical phone, owner playthrough and default choice remain open.
