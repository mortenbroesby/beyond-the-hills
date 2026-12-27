- [x] 1.1 Derive calendar and weather from the existing day and verify rollover and recovery.
- [x] 1.2 Render seasonal terrain, trees, daylight and weather in the existing valley.
- [x] 1.3 Show both roles the season, outlook, winter crop behaviour and food preparedness.
- [x] 1.4 Run simulation, four-season visual checks, both orientations, OpenSpec and coverage. Record evidence and remaining owner acceptance.

## Evidence

- Decisions 23 and 28. Run `dotnet run --project Tests -c Release -- --seasons` for the calendar, seasonal daylight, forecast, cottage sleep into winter, growth, thaw estimates, food reserves and recovery.
- Run the Mac player with `-valleyScenario seasons` and `-valleyScenario daylight` separately. Both passed at 390×844 and 844×390. The seasons proof restores Autumn 14, opens the outlook through both roles, advances into snow, checks reduced motion and reaches year two.
- [Same view in four seasons](../../../README.md#seasons-and-winter-stores) and [portrait outlook](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Seasons/WinterOutlook.png). Physical phone and browser acceptance remain open. Check whether 14 days feels long enough to prepare and whether the reserve warning is legible outdoors.
- Fuel, heating, route changes and festivals remain outside this slice. Keep the broader winter milestone in develop-village-economy open.
- `dotnet run --project Tests -c Release` passed 75 groups. Full Mac replays passed in both sizes (`VALLEY PASS 168.75`). `openspec validate --all --strict` passed 92 items and `python3 Tools/check-openspec.py origin/main` passed.

## Outdoor rain

- [x] 2.1 Reproduce the dry corners in a rainy outdoor view.
- [x] 2.2 Cover the viewport while preserving fog and snow behavior.
- [x] 2.3 Compare player frames across phone orientations and desktop, including reduced motion.

Unity 6000.3.31f1 ValleyBuild.ProofMac with `-valleyScenario rain` compared renders with the weather pass disabled and enabled after panning, rotating and zooming out. The original renderer left 12 of 16 regions dry at 1280×720. After the change all 16 passed at 390×844, 844×390 and 1280×720. Inspect Rain, WideRain, StillRain and Snow captures. Fog conceals the terrain, reduced motion and clear weather disable precipitation, and snow retains its mask. Strict validation and cumulative coverage checked. Physical phone and browser appearance remain unverified.
