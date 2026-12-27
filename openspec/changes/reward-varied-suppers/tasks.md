## 1. Household meals

- [x] 1.1 Characterise serving order, portions, work timing, recovery and replay.
- [x] 1.2 Implement per-diner history, work rewards, validation and a role-neutral report. Check desktop and phone.
- [x] 1.3 Compare matched settlements, replay Village Lab, check OpenSpec, update evidence and roadmap.
- [x] 1.4 Verified [#165](https://github.com/mortenbroesby/beyond-the-hills/pull/165) and v190 on desktop and simulated phone in both roles.

## Stage 5a evidence

- `dotnet run --project Tests -c Release` passed 88 groups. Use `-- --meals` for the matched sawmill. From the same eight-person fixture after bread, the first plank arrived after 159 ticks with bread, 155 with fresh fish and 151 with smoked fish. The extra reduction applies to the work step. Travel is unchanged. The test supplies meals and timber directly, so it measures the benefit without measuring the cost of sustaining it.
- Tested the last portion going to a child, growth into an adult, a mixed supper with one unused half-loaf portion, rotation, no Runa allocation, cold, shortage, replay and return to staples. No extra happiness, warning or movement changes.
- Village Lab winter replay matched the four default 56-day histories from the calendar change excluding state hashes. Five Lab tests passed. These controls do not deliberately vary food.
- ValleyBuild.Mac scenarios meals, families, growth and winter passed at 390×844 and 1280×720. [Portrait supper report](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SupperTable.png) shows two homes after staged food deliveries. Verified role handoff, same-build restore, diner 32 and returning to the final home page. Physical phone and longer-term balance remain open.
