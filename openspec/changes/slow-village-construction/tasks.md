## 1. Construction pace trial
- [x] 1.1 Test cottage labour, other sites, crew speed, cost and recovery.
- [x] 1.2 Implement shared trial durations and update player guidance.
- [x] 1.3 Run simulation and matched River Meadow mayor checks and record outcomes.
- [x] 1.4 Verify planner crews, first dawn housing and second supper on automatic valley starts.

## Trial evidence

- `dotnet run --project Tests -c Release -- --site-work` caught the old 120-tick cottage and the one-tick rounding overrun on a hand-built loft house. The fixed cottage takes 480 ticks with one borrowed hammer or 240 with two. Including travel and delivery, seed 7 took 565, 367 and 338 ticks with one, two and three workers. All paid one plank and the third worker built by hand.
- `dotnet run --project Tests -c Release` exercises the first cottage by dawn, second supper, four Hard fishing starts, first workshop staffing, training and recovery. The slower build changes when Runa fishes, berries reach supper and logs become free. Check each task when available. The mining trip still takes three unreserved logs and tests handing the forged hammer to a neighbour.
- `python3 -B Tools/VillageLab/lab.py run Tools/VillageLab/opening.json` before and after the change, Easy and Normal seeds 1–12. Across 24 villages, finished buildings fell from 192 to 178 on day one and 334 to 327 on day five. Every trial village grew from six to eight or nine people and had 14 beds after five days. No missed portions in either group.
- Headless evidence only. Does one builder feel worth the wait at 1× when the second worker could be gathering food?
