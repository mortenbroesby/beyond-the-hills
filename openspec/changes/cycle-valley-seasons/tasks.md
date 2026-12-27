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

- [x] 2.1 Reproduce the cutoff and compare full coverage with the fog fade. The owner selected B.
- [x] 2.2 Verify the mist receives rain and the black distance stays dry.
- [x] 2.3 Implement the selected fade and verify phone orientations, desktop, reduced motion and snow.

Unity 6000.3.31f1 ValleyBuild.ProofMac with `-valleyScenario rain` rejected A for drops over black distance. B passed at 390×844, 844×390 and 1280×720. After a pan, turn and zoom out the proof compares dry, rainy and stencil-clipped renders for coverage on land and in mist with dry black pixels. Inspected WideRain across all three sizes. Clear weather and reduced motion disable precipitation. Snow retains the discovery stencil. Strict OpenSpec and coverage passed. Physical phone and browser appearance remain unverified.
