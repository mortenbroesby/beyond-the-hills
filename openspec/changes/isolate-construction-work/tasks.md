## Construction work

- [x] 1. Check staging, timing and crew behavior directly and preserve the original settlement trace.
- [x] 2. Move local construction rules into ConstructionWork and keep production separate.
- [x] 3. Run focused and integrated simulation, player, parity and performance checks and review.

## Focused evidence

SettlementPolicyChecks.Run passed independently against the simulation. The two-plank example requires 720 ticks by hand, 240 with a loan, 160 with a personal hammer, 120 with iron and 108 with trained iron before settlement savings. An adjusted duration of 99 gives 50 ticks at half progress and one near completion. The partial load was retained, practice went only to working builders and an unrelated worker stayed assigned. Original Release test executable preserved for the coordinated replay.

## Integrated verification for #294–298

The five extractions were exercised together against f8afe843. The intervening changes through e8d6fb18 did not change Assets/Simulation. The proof uses the corrected sawmill location from #294. No changes to player rules or the save format were intended.

- Compared Release Tests.dll --settlement-trace using cmp. All 144 records (36,925,354 bytes) matched, SHA-256 3705de42bfed8c94c7e1e9b1582d5eac76364edc463e3772926ff615cd6de373.
- Full .NET 8 Release regression passed. Tools/SimulationProperties passed 300 inventory, 300 supper and 80 delivery checks. All six Tools/VillageLab/test_lab.py tests passed.
- ValleyBuild.ProofMac passed recovery, village-rooms, goods, projects, crew and orientation at 390×844, 844×390 and 1440×900. Each recovery run rejected a foreign build and restored the current save. Inspected the furnished loft, rotated placement and Goods stock in both phone layouts (five planks, one free and four held). These were Mac windows. Physical phones and WebGL were not exercised here.
- Compared --crowd-profile for 4,800 ticks with DOTNET_TieredCompilation=0, six runs per build alternating AB and BA. Reusing the immutable layouts removed the roughly 3% median slowdown seen in an earlier run. Median batch times went from 27.85 to 27.20 ms for eight residents and 130.55 to 128.75 ms for 32. Median p99 tick times went from 25.75 to 26.25 µs and 90.1 to 92.6 µs. State digests matched and median allocations held at 85,784 and 388,704 bytes. This is a local regression check. Timing variation limits conclusions about speed.
- Each PR records its own current-head CI and review. Use python3 Tools/check-openspec.py origin/main and openspec validate --all --strict for cumulative coverage and validation.
