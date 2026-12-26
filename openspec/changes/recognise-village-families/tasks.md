- [x] 1. Bind original illustrated portraits across the full roster and named encounters. Verify allocations and screen crops.
- [x] 2. Show children outdoors and at home. Verify growth, reload and absence of duplicate figures.
- [x] 3. Check simulation, phone and desktop Mac captures, recovery, strict validation and coverage. Record PR evidence and request owner review.
- [x] 4. Replay Nils’s conversation with the refunded shelter log and with that log deposited for the village, retaining the yard withdrawal check.

## Mac player evidence

ValleyBuild.Mac on the integration branch from a87e2da. Run actions and childhood at 390×844, 844×390 and 1440×900. Start River Meadow and read [Signe’s letter](../../../captures/HybridFjord/Families/Letter.png). The childhood fixture grows an existing household, checks all 38 sheet regions against the seeded crowd, reloads, pauses the toy with reduced motion, removes and restores housing, checks the night boundary and visits three interiors. The original model portrait cameras were retired.

- [Daylight](../../../captures/HybridFjord/Families/AtPlay.png) and [desktop](../../../captures/HybridFjord/Families/Desktop.png) show the pinwheel beside the door. [Night](../../../captures/HybridFjord/Families/InsideHome.png) and [wide room](../../../captures/HybridFjord/Families/WideHome.png) show the same coat after correcting indoor lighting. Test rooms also show the [merchant](../../../captures/HybridFjord/Families/MerchantRoom.png) and [surveyor](../../../captures/HybridFjord/Families/SurveyorRoom.png) beside the room clock.
- In friends, [select Erik](../../../captures/HybridFjord/Families/Picked.png) and choose View. Compare [his profile](../../../captures/HybridFjord/Families/Erik.png) and [landscape](../../../captures/HybridFjord/Families/WideErik.png). The choice stays above the dock, with the movement control low on the left. Back or Cancel returns without greeting. In families, four fed nights produce one adult and no remaining child figure.

The 32 designs are distinct within one valley. Colours can differ from a seeded sweater. Figures play in place and do not navigate independently. No change to growth settings, navigation or household simulation. These are scripted Mac windows. Physical touch, WebGL, screen reader and human acceptance remain open.

[Guest at the square](../../../captures/HybridFjord/Families/Guest.png) and [new adult](../../../captures/HybridFjord/Families/NewAdult.png). The families, friends, lantern, square, halltrade and recovery scenarios passed at 390×844 and 844×390. Both recovery runs rejected a foreign build and restored the current save. Passed dotnet run --project Tests -c Release, dotnet run --project Tools/SimulationProperties -c Release --no-restore and python3 -B Tools/VillageLab/test_lab.py (five tests). Staged coverage via python3 Tools/check-openspec.py origin/main and openspec validate --all --strict (195 items).

Both millstory and mill-yard passed at 390×844 and 844×390 after splitting the fixture. The first run exposed the stale woodcutter assumption from before #262. Both now check [Nils](../../../captures/HybridFjord/Families/Nils.png) by actual sheet and crop on delivery. The second stores the shelter refund and withdraws a yard log. Both spend one log and deliver two flour.
