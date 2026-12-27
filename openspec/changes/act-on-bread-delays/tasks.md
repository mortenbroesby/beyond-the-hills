## 1. Follow the delay

- [x] 1.1 Test two empty ovens through supper with matched control saves.
- [x] 1.2 Add inspection shortcuts and guard against historical actions.
- [x] 1.3 Check both layouts, explicit interventions, named appointments, selected site and food options.
- [x] 1.4 Run simulation and Lab, update roadmap and verify coverage.
- [x] 1.5 Verify reviewed main and automatic public release.

## Evidence

- Release simulation passed 101 existing groups plus the pickup and delay comparisons. Run Tests with `--delays` for two prepared empty bakeries, each compared with an unchanged copy of its own checkpoint from tick 2620 through supper at 3400. Controls delivered no bread. Resuming the mill cut missing flour from 800 to 555 ticks, first loaf at 3017. Prioritising the bakery over a quarry with one available worker cut labour waits from 800 to 170 ticks, first loaf at 2941. Both actions fed four of eight against zero in the controls. Counts include 20 ticks before intervention.
- Mac delay, chain and rescue passed at 390×844 and 1280×720. The delay scenario stages sites and staffing, presses controls, checks inspection leaves orders intact and verifies both outcomes. It also checks named staff, absent farms, yesterday and comparisons. See [flour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayNoFlour.png), [labour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayNoWorker.png) and [service](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayFed.png).
- Village Lab eight Normal 56-day cases with replay and eight Hard openings matched v202 exactly. Five Lab tests passed. No dispatch or timing change. Owner diagnosis time, physical phone and tuning remain open.
