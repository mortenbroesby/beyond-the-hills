# Two research choices for owner review

Run `dotnet run --project Tools/ResearchBalance -c Release` from the repository root with .NET 8. This developer experiment compiles the simulation separately. The player retains ten studies.

Each candidate uses a fresh town. A scholar completes the live prerequisites, then a separate counter tests 800 staffed ticks (48 seconds at 1×). Missing prerequisites, an absent scholar and a suspended school block progress. The two trials compare identical batches or building jobs before and after the reward.

| Candidate | Total staffed time from scratch | Observed effect |
| --- | ---: | --- |
| Batch baking after Milling | 120 s | One flour yields three loaves instead of two. Bakery stock, daily output and ready goods agree. |
| Timber framing after Joinery | 168 s | A longhouse still costs three planks and one stone. One untrained builder takes 864 ticks instead of 1,081 by hand, or 288 instead of 360 with a borrowed hammer. |

**Batch baking needs a storage decision.** A 50% yield increase adds one loaf to every collection cycle. The current [bread route validator](../../Assets/Simulation/BreadRoutes.cs) rejects three uncollected loaves. Before adoption, check learned capacity, display, hauling and checkpoint recovery with a full rack. Compare actual supper and biscuit production before treating higher output as better food security.

**Timber framing benefits manual work most.** The trial reduces labour by 20%, rounding duration up. Progress accumulation takes one extra tick on the 1,080-tick control. Four hand-built longhouses or twelve with a borrowed hammer save at least 800 builder ticks, equal in count to the new scholar work alone. These are isolated job measurements. Walking, deliveries, multiple builders, village bonuses, training and competing jobs can change the value in play.

## Matched village trials

Run `python3 Tools/ResearchBalance/growth.py` from the repository root with .NET 8 on PATH. The tool copies the simulation to a temporary directory, inserts three experiment calls and compiles that copy. It stops if the expected source locations change. These comparisons assume the candidate has already been learned to isolate the reward. They exclude the 800 ticks of scholar work, prerequisites and opportunity cost.

### Bakery and carrier recovery

Normal Meadow seed 9 starts with a hall, a supplied building budget and four flour. Clear trees, pause the mayor and build a hauling post before timing bakery construction, four batches and final delivery. Hold biscuit production off. Count loaves in the hall, on the rack and in carriers' hands every tick.

| Extra loaf | Delivered | Elapsed ticks | Peak rack after dispatch | Recoveries during hauling |
| --- | ---: | ---: | ---: | ---: |
| None | 8 | 1,035 | 2 | 5 |
| Every second batch | 10 | 1,170 | 2 | 6 |
| Every batch | 12 | 1,350 | 3 | 8 |

Each interrupted run also reloads after each batch, checks the per-bakery cadence and rejects a rack with one loaf too many. Settlement fields round-trip through .NET JSON and the experimental settlement validator. Completion times and totals match uninterrupted runs. This does not exercise Unity save slots. A partial rack can occur immediately when the baker carries the first loaf.

The alternating bonus raised delivered loaves per elapsed tick by 10.6% and the full bonus by 15% for this short run. More trips diluted both gains. The full bonus had the largest output and used the third rack slot. Both designs require capacity handling before adoption. The alternating rule also needs persistent state for each bakery. Check more routes and supper demand before assuming these gains persist.

### Growing settlements

Let the mayor run a fresh Normal village for eight days on each seed. Set the same cap on village builders and each new construction site. The experiment applies 80% of the normal duration after existing worker and village adjustments, rounded up. Workers still pick up and carry real planks and stone. Every completed project must match its original material cost.

Each pair reads from control to framing. Times are simulation ticks. The first project excludes the starting hall. Finished counts include it. Peak is the observed number of workers building at once across the village.

| Seed | Cap | Peak | First project | First longhouse | Finished | Beds |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 9 | 1 | 1 | 897 → 873 | 28,766 → 38,319 | 13 → 14 | 12 → 14 |
| 9 | 3 | 3 | 884 → 872 | 38,336 → 38,324 | 14 → 14 | 14 → 14 |
| 17 | 1 | 1 | 872 → 848 | 29,363 → 29,175 | 13 → 13 | 12 → 12 |
| 17 | 3 | 2 | 853 → 841 | 11,688 → 11,597 | 12 → 12 | 8 → 8 |

| Seed | Cap | Builder work ticks | Site ticks awaiting materials | Worker ticks carrying supplies |
| --- | ---: | ---: | ---: | ---: |
| 9 | 1 | 1,768 → 1,519 | 3,084 → 3,272 | 2,048 → 2,178 |
| 9 | 3 | 1,916 → 1,529 | 3,298 → 3,182 | 2,246 → 2,089 |
| 17 | 1 | 1,788 → 1,390 | 3,268 → 3,174 | 2,215 → 2,215 |
| 17 | 3 | 1,552 → 1,245 | 3,222 → 3,012 | 2,209 → 2,243 |

Counts sample end-of-tick states. Material waits and carrying overlap. Do not add them to estimate elapsed time. The mayor can order different projects as the village changes. Seed 9 with one builder completed an extra project but its first longhouse came later. All eight villages grew from two residents to eight. The observed reduction in builder work ranged from 249 to 398 ticks. That is less than the 800 scholar ticks alone, and different roles need not have equal value.

### Recommendation

Keep both rewards experimental. For food, the alternating cadence trades most of the full bonus’s measured throughput gain for a smaller increase in food per flour. Consider it first if food scarcity is the design constraint. Check actual winter meals and biscuits before deciding. For framing, keep the 20% effect for a longer late-game test before committing to an 800-tick cost. These villages had the benefit from the outset. Real research would delay it.
