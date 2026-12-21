## 1. Household heating trial

- [x] 1.1 Test winter demand, hauling, processor competition, same-build recovery and Easy.
- [x] 1.2 Implement opt-in reserve, supper and Village controls. Check Mac desktop and phone scenarios.
- [x] 1.3 Compare annual controls and interventions and run simulation.
- [x] 1.3a [Review and desktop and phone browser evidence](https://github.com/mortenbroesby/beyond-the-hills/pull/162). [v187](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50894597863) published fa2ff32 including the #161 school paths.
- [ ] 1.4 Owner reviews timing and severity before changing defaults.

## Stage 4a evidence

- Run `dotnet run --project Tests -c Release` (87 groups), or select `-- --winter` for the targeted checks. Three rack logs became six planks in 90 seconds or three reserved logs. Releasing the reserve restarted milling. Four occupied homes needed two logs or one with furnishings. Each difficulty compared a working hauler to no hauler, replayed the trip, restored a shortage and recovered. Easy kept its bonus.
- Select `-- --winter-year` for paired branches from day 29 on seed 7 Normal Meadow and Pine. Both supplied 28/28 logs, 112/112 meals and reached spring with eight people and 40 planks, matching controls on meals, population and planks. These villages had ample timber. This is no proof of balance at 32.
- Village Lab run and replay of `Tools/VillageLab/winter.json` matched all four 56-day default control histories from the school increment apart from serialized state hashes. The added fields change the hashes.
- ValleyBuild.Mac and `-valleyScenario` winter, families and residents passed at 390×844 and 1280×720. The winter case builds cottages, advances to a staged winter supper, restores the cold night, stops the trial and navigates back. Inspected phone reserve and desktop shortage captures. No physical phone check.
