## Decision

Trace completed sites against the supper deadline. Compare a food-first priority with shorter opening review intervals on identical starts. Prefer the smallest effective change that keeps the first cottage and renewable timber goals. Reject a trade of beds for food. Keep one order per review, seed variation, blocked reviews, pause, night and restore semantics. Derive any new interval only from state stable throughout the wait.

## Validation

Compare paired Village Lab runs on the current base and candidate, including held-out layouts and a Normal winter. Record failures as well as improvements. These samples are evidence for tuning, never a promise for arbitrary manual construction or interruptions.

## Results against b251ac6

On Meadow Hard seed 7 the eighth review commissioned the bakery 150.25 simulation seconds into day two. It opened at 175.65, after supper at 170. In the eight Hard reference openings, ordering food before the first cottage fed 38/64 on day two. Keeping priorities and reducing six waits by 7, 11 and 17 seconds fed 12, 50 and 64 respectively.

Keep the initial two and all later waits at 33–37 seconds. Reviews three through eight wait 16–20 daylight seconds each, using the existing seed variation. Count blocked attempts so a stalled or paused yard cannot create a permanent speed increase. This applies to every difficulty and tracks reviews since appointment began, even if the player takes over temporarily. On 32 additional Hard openings (seeds 10–16 and 18), reducing the waits by 19 seconds missed 26 portions on day two versus 14 with 17 seconds. Shorter waits can encounter unfinished work.

Reproduce with `python3 -B Tools/VillageLab/lab.py run Tools/VillageLab/opening.json -o REPORT` on each revision, then `compare BEFORE AFTER` and `replay AFTER` using the same script. Repeat with winter.json. For the larger sample copy opening.json and set days to 2 and seeds to every integer from 1 through 18.

| Appointed mayor in Village | Before | After |
| --- | ---: | ---: |
| Hard second supper portions across 72 starts | 16/576 | 550/576 |
| Hard villages with everyone fed on day two | 1/72 | 65/72 |
| Hard first dawn beds across 72 starts | 0 | 132 |
| Hard missed portions across eight five-day reference runs | 128 | 64 |
| Normal missed portions across four 56-day runs | 32 | 0 |

No paired dawn lost beds. The founding eight stayed throughout. Seven Hard layouts still missed portions on day two (Meadow and Inlet 15 and 18, Pine 13, Crown 1 and 3). Investigate delivery and production timing there before further tuning. The first Hard supper still needs player help. Winter covers Meadow and Pine seeds 7 and 17 only. These simulations exclude new arrivals, manual orders and packaged player performance.
