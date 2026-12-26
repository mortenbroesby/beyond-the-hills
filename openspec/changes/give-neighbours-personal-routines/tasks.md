- [x] 1. Characterise the current four-profile limit and cover the full pool, household ties and daily choices in simulation.
- [x] 2. Implement named stories, personal routines, book and inn continuity and home visits.
- [x] 3. Replay friends, inn, families and recovery. Inspect phone and desktop captures, run strict specs and coverage and record evidence.

## Playing two days

Start River Meadow with hints off and found the village. Open Meet by the hall and greet [Marta](../../../captures/HybridFjord/Neighbours/Marta.png). Her stone towers gain [a roof](../../../captures/HybridFjord/Neighbours/Friends.png) on the next visit after a save and reload. Compare [wide](../../../captures/HybridFjord/Neighbours/Wide.png) and [desktop](../../../captures/HybridFjord/Neighbours/Desktop.png). [Erik’s page](../../../captures/HybridFjord/Neighbours/Erik.png) separates household membership from friendship. The centred book retains its existing View, Close and walk controls. Only greeting in reach advances the story in the book. At the Lantern, sit with Erik for [the offcut](../../../captures/HybridFjord/Neighbours/Boat.png), then return for [the boat](../../../captures/HybridFjord/Neighbours/Return.png).

The new name-pool regression first failed on Liv in a shared slot. Tests now exercise 64 unique interests and pairs of lines, time bounds, rotating turns, household and friend priority, a child's move, a real village greeting continued at the inn, and restore. Profiles follow names. Two authored lines per person lead to reusable contextual replies. Housemates do not imply kinship. No new save fields. The two founders retain Erik’s automatic visit while both are available at Runa’s table.

ValleyBuild.Mac passed friends at 390×844, 844×390 and 1440×900. Both phone windows passed lanternday, families and recovery including different-build rejection and current save restoration. Inspected book and inn captures. The UI remains inside the existing panels. These scripted windows do not establish device, browser, assistive technology or player acceptance.

Passed dotnet run --project Tests -c Release, dotnet run --project Tools/SimulationProperties -c Release --no-restore and python3 -B Tools/VillageLab/test_lab.py (five). Ran python3 Tools/check-openspec.py origin/main with staged files and openspec validate --all --strict (197 items). Record head review and remote merge on the PR.
