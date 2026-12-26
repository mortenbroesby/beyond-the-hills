# Tune village production

Edit [production.json](production.json), then run these commands from the repository root and commit both the JSON and generated C#.

```sh
python3 Tools/production.py
python3 Tools/production.py --check
python3 -B Tools/test_production.py
dotnet run --project Tests -c Release
```

The same compiled catalog feeds Unity and the simulation. The game does no JSON loading at startup. CI rejects stale output. Keep the existing IDs and enum order because stock slots, art and specialized jobs depend on them.

| Table | Editable values |
| --- | --- |
| goods | Pack stack size and trading post buy and sell prices, from 1 to 99. Selling cannot earn more than buying costs. |
| buildings | Menu name (20 characters) and job (30). Windmills, bakeries, kilns, blacksmiths taverns and warehouses accept 0–4 stone. Warehouses accept 1–4 planks. The sawmill costs three planks and one stone to match the founding cart. Family cottages need two planks and one stone. A longhouse takes three planks and one stone. A loft house takes four planks and two stone. Turf cottages and other basic projects need one plank. |
| recipes | Each key is the finished good. Set the input amount (1–4, or zero for quarrying), base yield (1–99, fixed at one for finite copper) and base time (1–12,000 simulation ticks at 20 per simulation second). |

For example, lowering Flour ticks from 80 to 60 shortens a base milling job from four to three simulation seconds. Regenerate, check mill production and compare the daily goods report. Revisit balance expectations in tests when intentionally changing the economy. Check menu fit in portrait and landscape after copy edits.

The generator checks product and ingredient relationships against the current planner and delivery rules. New industries or changed supply chains also require simulation, art and control work. Fields, felling, fishing, construction labor, alternate biscuit selection, study bonuses and gifts keep their own rules. A stack is a backpack or chest limit, independent of village storage. The bread report counts loaves consumed for biscuits.
