## Approach

Use Village Lab before-supper counts and trace oven and handoff times in affected villages. Test preferring short bakery trips among legal automatic yards and compare with giving a short-supper bakery earlier access to spare hands. Preserve manual siting, production costs, hauling appointments and actual route traversal. Avoid per-tick route searches. Prefer the smaller intervention with fewer missed portions across matched maps, including fresh seeds.

## Checks

Match Hard village seeds 1–18 across four maps and compare first beds, day two meals, five-day references and Normal winter. Verify deterministic scheduling, custody and replay. Record any counterexamples.

## Results

On 0f210b4 four of the original seven shortfalls had fewer than four baked loaves. The other three had baked enough but only three were home. Moving routine timber dispatch behind the oven still fed 550/576. Breaking bakery placement ties by Manhattan distance to the hall also fed 550. Both experiments were discarded.

On 67b8a74 leaving one cell for both workshops fed 566/576 on the first sample, but four later layouts lost meals, one lost beds and the garden test caught a touching windmill. Two cells for both fed only 550/576 on the first sample. Prefer two cells for mills and one for bakeries. Weight loss of that final bakery gap at four rings so a touching yard three rings nearer cannot win a tie. Manual placement, legal footprints, seeded tie breaking, dispatch, walking and recipes remain unchanged.

On Meadow 18 the estimated bakery walk fell from 5.5 to 2.2 simulation seconds. The fourth loaf reached the hall at 158.9 before supper at 170. Pine 13 went from 4.65 to 2.2 seconds. Crown 3 still opened at 150.85 with a 5.75-second walk.

| Hard Village starts, four maps | Day two portions before → after | Fully fed villages before → after |
| --- | --- | --- |
| Seeds 1–18 | 550 → 560 of 576 | 65 → 68 of 72 |
| Seeds 19–36 | 520 → 552 of 576 | 59 → 67 of 72 |

No paired second supper or dawn bed count declined. The second sample informed the final choice. Remaining shortfalls were Meadow and Inlet 15, Pine 21 and 36, and Crown 1, 3, 27, 28 and 35. Check late construction on hilly terrain before changing hauling capacity. Hard still needs first-meal help.

Reproduce with `python3 -B Tools/VillageLab/lab.py run SCENARIO -o REPORT` on both revisions. Copy Tools/VillageLab/opening.json with days set to 2 and seeds set to the integer ranges above. Match by map and seed, comparing day two fed and both dawn bed counts. Also run unchanged opening.json and winter.json and use the same script's compare command.
