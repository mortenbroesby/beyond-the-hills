- [x] 1. Capture the original settlement trace and add authoring validation tests.
- [x] 2. Generate definitions, check freshness in CI and document tuning.
- [x] 3. Connect planning, menus, trade, packs and workshop processing. Verify a changed catalog.
- [x] 4. Compare default replay, run simulation and packaged checks, validate scope and record limitations.
- [x] 5. Exercise two-log direct hauling and derive study and tutorial amounts.

## Evidence and limits

Decisions 12, 16, 17 and 19. The [authoring guide](../../../Economy/README.md) lists the supported changes. Existing IDs and production chains stay fixed. New workshop behavior, artwork and industries still require code. The compiled catalog adds no runtime file reads. The simulation owns the rules for bonuses, harvesting, biscuit eligibility and logistics.

- Ran `python3 Tools/production.py --check`, `python3 -B Tools/test_production.py` and `python3 Tools/valleys.py --check`. The catalog tests cover duplicate keys, missing or replaced identities, types, ranges, job roles and references.
- In a disposable copy changed Grain to stack 33 and buy/sell 9/5, Bakery to three stone, Plank to two logs and Biscuit to three loaves, two biscuits and 37 base ticks. Stale output failed before regeneration. The changed-grain check first exposed the old pack and price tables. The two-log trial then caught a porter stopping after one delivery. Regenerated and passed `dotnet run --project Tests -c Release -- --production` with both changes, including actual processing time, delivered logs, finished goods and loaves debited in the daily report. The shipped values remain unchanged.
- Captured `dotnet Tests/bin/Release/net8.0/Tests.dll --settlement-trace` after the daily report merged at `59469f1`. The subsequent hall entrance change did not touch the simulation. Compared all 144 records with `cmp` across maps, difficulties, pauses and restores. Ran the full Release suite with .NET 8.0.428.
- Unity 6000.3.31f1 required public read-only lookups across the player and simulation assemblies. After that correction at `4b3ead3`, ran `ValleyBuild.Mac` and `-valleyProof` at 1280×720 and 390×844. Both passed including same-build recovery and foreign-build rejection. Inspected Build and QueuedStudy in landscape and BreadReport and Bakery in portrait. Default build cards show the original stone prices and studied ratios match the daily report. Local captures are in `Builds/Sightcatalog1280` and `Builds/Sightcatalog390`. Desktop portrait only. No physical phone or candidate Web run.
- Scope checks used `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main`. Next check new industries against existing supply chain constraints before extending the catalog.
