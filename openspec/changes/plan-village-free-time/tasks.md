## 1. Village day
- [x] 1.1 Exercise daytime work, venue order and timing.
- [x] 1.2 Implement spare trips, return and evening visits.
- [x] 1.3 Add and persist independent sliders.
- [x] 1.4 Verify simulation, save safety and packaged input across layouts.
- [x] 1.5 Verify mayor authority, defaults, pause and return to self-rule.

## Verification · 27 December 2026

Decisions 17–20 and 27. dotnet run --project Tests -c Release passed. VillageScenarioChecks covers stock only on delivery, preserving trees and seed finds, public venues, late company, saved timers, mayor control through pause, shortages and dismissal. The initial first-hour runs reached day 13 in both modes. Solo remained solo, direct villages fed six and delegated settlements fed 14 on Normal and 15 on Easy. Their first gatherings occurred on days eight and seven.

Same packaged build and layouts as open-meadow-map. Sky clock → Free time from Village, then Daily report → Free time as Runa. Inspect local Builds/Hour-{390,844,1280}-meadow-map/{MayorTime,FreeTime,DailyTime}.png. Mayor view has no editable tracks. Direct rule has two separate tracks with native hit targets and restores 90 minutes and Off. The dialog hides movement controls. quick-village/Stories shows both residents facing the fire. UI event replay and hit testing do not verify physical drags. Next tuning question is whether a rotating pair feels busy enough as the town grows.
- [x] 1.6 Include outbound travel, late arrivals and the 18:00 handoff in timing checks.

Timing follow-up. VillageScenarioChecks restored the pair before 18:00. Both leave at 18:00 and another pair starts games immediately under direct rule. In the mayor case workers free one game interval later received 80 of 100 ticks, ending on schedule. Targeted VillageScenarioChecks, FriendshipChecks and InnGuestChecks passed.

After counting outward travel, the six first-hour runs again reached day 13. Both delegated villages fed all 14 residents and held their first gathering on day eight. Direct villages still fed six, and solo stayed independent.
