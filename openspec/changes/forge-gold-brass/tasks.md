- [x] 1. Test and implement ore custody, paid trade, depth restrictions and smelting.
- [x] 2. Verify fitting, recovery, work times and quarry production.
- [x] 3. Integrate crafting, mine, trade, cave and inventory controls. Verify the player journey and update guidance.

## Verification · 21 December 2026

- `dotnet run --project Tests -c Release` passed (79 pass lines). Checks include a paid purchase, insufficient resources, invalid combinations, private tool handoff, faster work, recycling, a worker cutting two stones with separate pickups, cave gold, a full bonus haul and a final fragment without a bonus. A settlement without an adventurer also serializes.
- `python3 Tools/production.py --check` and `python3 -B Tools/test_production.py` passed.
- Unity 6000.3.31f1 Mac player, `-valleyScenario copper` at 1280×720 and 390×844. Used the [book](../../../captures/CopperBook.png) to fit both metals, restored each tool and reclaimed the brass before fitting gold. Tested the [ores tab](../../../captures/CopperTrade.png), [alloy](../../../captures/BrassRecipe.png), [smelt](../../../captures/GoldRecipe.png), [inlay](../../../captures/GoldInlay.png) and [quarry](../../../captures/GoldQuarry.png). Restored during a gold swing, received four pieces and used three seam units.
- Full landscape player regression passed before final log and haul wording edits. Portrait checks used a Mac window. Physical touch input remains untested. WebGL gameplay and long-term price balance remain unverified. Check whether the extra stone pickup competes too strongly with other work in a busy village.
