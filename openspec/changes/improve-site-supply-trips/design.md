## Approach

Trace order, pickup, delivery and opening times. Test assigning available carriers to unfinished stone projects before routine work, and compare reducing estimated gate travel at automatic placement. Retain player priorities, named roles, access checks, garden preferences, deterministic replay and physical stock custody. Avoid per-tick path searches.

## Acceptance

Compare the same four maps on Hard seeds 1–36 against 94c567b. Require more second-supper portions without individual losses of portions or dawn beds on this sample. Check additional seeds, reference openings and winter. Retain measurements alone if the trade-off is poor.

## Results against 94c567b

Trace the day-two plank, both stone trips and opening at 20 Hz. In Crown 3 the first stone left at 129.6 simulation seconds after dawn, 6.2 seconds after the plank arrived. The second departed at 138.65. With earlier dispatch the first left at 124.7, the second followed the first delivery immediately and the bakery opened at 142.65 instead of 150.85. Pine 36 still ordered the bakery at 151.65 and staged its final stone at 168.4, too late to build before supper at 170.

Breaking bakery yard ties by current gate travel time fed 1114/1152 on seeds 1–36 but reduced three meals. Advancing bakery work alone reduced Crown 17. Prioritizing all projects fed 1132/1152. Advancing only stone trips matched that figure. Use the existing shortage test after operating ovens, player orders and crew dispatch. Consider only the first unfinished site, after the plank arrives and until stone is staged. Reuse normal assignment, including stock checks, suspension and the one-carrier limit.

Use Tools/VillageLab/lab.py run on both revisions with opening.json copied to two days and seeds 1–36 and 37–60 inclusive. Pair by map and seed. Baseline reports for seeds 1–36 and the standard suites came from the identical tree merged as 94c567b.

| Hard Village | Portions on day two | Full second suppers |
| --- | --- | --- |
| 144 starts, seeds 1–36 | 1112 → 1132 | 135 → 139 |
| 96 starts, seeds 37–60 | 732 → 748 | 88 → 90 |

No matched second meal or dawn bed count declined. Eleven starts still missed portions. Pine 21 and 36 and Crown 1, 3 and 35 remained short in the first sample. Meadow and Inlet 38 and 41 and Pine 50 and 54 fell short in the second. Pine 36 opened the quarry at 95.35. Only one of two required stones was available at review 117.3, then five at 151.65. Test quarry ordering separately. No promise for every seed, custom orders or larger villages.
