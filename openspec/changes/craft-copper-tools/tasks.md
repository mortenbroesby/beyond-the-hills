- [x] 1. Verify copper custody, paid trade, mining, upgrade, transfer, recovery and quarry benefit.
- [x] 2. Add deliberate cave mining and integrate the unified crafting book, upgrade comparisons and sources.
- [x] 3. Check simulation, catalog, desktop and portrait player proofs. Refresh guide and record limits.

## Verification · 21 December 2026

- `dotnet run --project Tests -c Release` passed (79 pass lines). Covered interruption and full pack, save during mining, finite veins, quarry seam, paid trade, invalid and multi-ingot batches, handoff, real worker processing (60 ticks for copper versus 80 basic), iron reforging and recycling.
- `python3 Tools/production.py --check` and `python3 -B Tools/test_production.py` passed.
- Unity 6000.3.31f1 Mac player `-valleyScenario copper` passed at 1280×720 and 390×844. Equipped at start, entered via map, mined, restored mid-swing, unloaded, smelted and upgraded through the UI, then restored the pickaxe. See [vein](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperVein.png), [book](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperBook.png), [smelt](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperSmelt.png), [upgrade](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperUpgrade.png) and [trade](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperTrade.png).
- Phone dimensions used a Mac window. Native touch and WebGL remain untested here. Playtest whether one entrance haul is enough before adding other metals.
