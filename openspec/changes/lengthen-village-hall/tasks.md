- [x] 1. Extend hall, roof and side bays within walking clearance.
- [x] 2. Use the actual models for building portraits and remove superseded illustration paths. The [grouped interface](../adopt-grouped-interface/tasks.md) uses the full day control without an icon.
- [x] 3. Check bearings, both roles, locks, variants and phone and desktop layouts in the player.
- [x] 4. Validate simulation, coverage, OpenSpec and record evidence.

## Verification

The Mac player built with `ValleyBuild.Mac`. The `hall` and `dialogs` scenarios passed at 390 × 844 and 1280 × 720. The hall scenario checks single-site founding, captures four bearings, walks Runa around to the entrance and opens both inspectors. Dialogs checks the model cache, location-specific variants and locked choices. Compare the [front](../../../captures/LongHall/Front.png), [rear](../../../captures/LongHall/Rear.png), [Village](../../../captures/LongHall/Village.png), [Runa](../../../captures/LongHall/Runa.png) and [study locks](../../../captures/LongHall/Studies.png).

`dotnet run --project Tests -c Release`, `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check` passed. Portrait checks used a Mac window. Physical phone and owner assessment of proportions remain open. The extra 0.4 walking steps of length are visual. The construction grid, floor plan and route map stay unchanged.
