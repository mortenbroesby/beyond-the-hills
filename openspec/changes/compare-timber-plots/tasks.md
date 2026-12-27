## 1. Timber sites

- [x] 1.1 Characterise a matched pair of mills, timber sources, rotation and tree eligibility.
- [x] 1.2 Implement water power and source advice. Check actual production, delivery, replay and default Lab controls.
- [x] 1.3 Check both player sizes, invalid plots, rotation and cancellation. Update the roadmap and validate.
- [x] 1.4 Review and [v193 browser verification](https://github.com/mortenbroesby/beyond-the-hills/pull/168) on desktop and emulated phone.

## Stage 6a.i evidence

- `dotnet run --project Tests -c Release` passed 90 groups. Use `-- --timber` to reproduce first delivery and mid-cut restore on Easy Meadow seed 7. With one public log and no household bonuses, (-5,4) and (5,4) both took 80 work ticks and delivered on tick 213 before the change. The wheel at (5,4) now cuts in 60 ticks and delivers on 193. The treadle at (3,0) delivers on 135. All made two planks. The test starts with completed mills.
- Tested priority and suspended racks, reservation, rotation, immature and claimed trees, fog and river access. The estimate excludes construction, assignments and detours. The 25% trial remains open to tuning.
- Village Lab winter.json compared with 5b, four cases replayed for 56 days each, five Lab tests passed. Meadow 17 changed timing. Across the four runs baking ticks fell by 36 and idle samples rose by five. Both versions recorded 968 loaves, 1,792 diners, no missed meals and no departures. The other three histories matched. No inference about other maps.
- ValleyBuild.Mac scenarios timber, orientation and hearth passed at 390×844 and 1280×720. [Wheel](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WaterPower.png) and [rotated gate](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ShortHaul.png) show nine then seven grid steps. Checked blocked bridge, no logs and cancellation. Physical phone remains unverified.
