- [x] 1. Extend the compiled catalog, preserve existing study IDs and verify access paths.
- [x] 2. Implement and test bakery cadence, accounting, hauling, capacity and checkpoint recovery.
- [x] 3. Apply and verify shorter builder assignments with unchanged material prices.
- [x] 4. Measure growth and winter against controls on the biscuit-free economy before adoption.
- [x] 5. Inspect the research, comparison and workplace views in three layouts and update player documentation.

## Verification · 27 December 2026

- `python3 -B Tools/research.py --check`, `python3 -B Tools/test_research.py` (eight cases) and `python3 -B Tools/production.py --check` passed. The two new IDs follow the original ten.
- `dotnet run --project Tests -c Release` and the focused `-- --research` checks passed. They cover staffing, queues, separate ovens, guest forecasts, invalid and interrupted saves, delivery and builder timing before and after the lesson.
- [Ten first winters](../../../Tools/ResearchBalance/README.md) passed with normal staffing costs, four seven-day seasons and 280 dawn checks. The higher order saved one flour and supplied one more stored loaf. Neither study changed final population or building count on these seeds.
- In the Mac proof player, `planning` and `research-rewards` passed at 390×844, 844×390 and 1440×900. Compare goals shows twelve choices. Selecting either path leaves the scholar and queue alone. The bakery shows its upcoming bonus, restores a full rack after real baking, shows all three loaves inside and delivers exactly three after carrier recovery.
- Checked the [player guide](../../../README.md#village-knowledge) against the tree and timing. Inspected `studies`, `drawers` and `dock` in portrait, including joystick rest, drag and release before and after founding. Checked `rivercraft` in short landscape.

These are desktop player windows. Physical touch, deployed Web and severe food shortages remain untested. The next balance question is whether players choose either lesson early enough to matter when supplies run low.
