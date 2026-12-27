# Research through the first winter

Run from the repository root with .NET 8. Both commands compile the game's simulation directly.

```sh
dotnet run --project Tools/ResearchBalance -c Release
dotnet run --project Tools/ResearchBalance -c Release -- --stock-up
```

## Matched village trials

Start a founded Normal River Meadow village with the mayor appointed. Keep default workers and supplies, let Runa help when idle, enable winter heating and use four seven-day seasons. The short calendar advances the seasons twice as fast while retaining ordinary work, meal and visitor schedules. Each run stops at spring thaw on day 29.

The mayor builds the school and orders Workshop practice. Every ten simulation seconds, if no scholar is assigned, request the next missing study toward Milling and then Joinery. Follow with the selected optional lessons, baking first when both are selected. All groups pay the actual prerequisite costs. Batch baking adds 800 staffed ticks (48 seconds at 1×), Timber framing 400 (24 seconds). Walking and worker availability also affect completion.

A zero in a study column means the lesson was never selected. Other values give the day of the first observation of completion. The comparison rejects automatic orders for either optional study, unfinished selections and invalid dawn settlements. The food figures sum completed daily ledgers. A diner counts once per supper and finished buildings include the hall.

| Seed | Optional studies | Completion day | People at thaw | Finished | Meals served | Winter meals |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| 9 | Neither, baking, framing, both | 10 for each selected lesson | 27 | 16 | 381/381 | 168/168 |
| 17 | Neither, baking, framing, both | 9 for each selected lesson | 27 | 16 | 381/381 | 168/168 |

All eight runs had zero cold nights. Each baked 18 loaves, earned zero bonus loaves and finished with 20 in public storage including the two starting loaves. The automatic bakery order stops at 20. An already stocked village gets little benefit from another baking lesson. Faster individual assignments did not change the final building count here.

## Autumn stock-up

The second command compares seed 9 with and without Batch baking. On the first day of autumn, increase the bakery's target once from Auto (20) to 32. Neither run selects Timber framing. The bonus column subtracts the normal yield for the flour consumed from all bread baked.

| Study | Flour used | Loaves baked | Bonus included | Stored at thaw |
| --- | ---: | ---: | ---: | ---: |
| No optional study | 16 | 32 | 0 | 34 |
| Batch baking on day 10 | 15 | 33 | 3 | 35 |

The target controls when to start work. Goods already in production or being carried can put final stock above it. The learned bakery earned three bonus loaves, ran one fewer batch and finished one loaf ahead. Both villages again served 381 of 381 meals, including all 168 winter meals, and ended with 27 residents and 16 buildings.

**Limits.** These seeds showed no hunger or heating shortage under the chosen conditions. They establish that the bakery bonus can conserve flour and that neither reward prevented growth here. They cannot establish survival in a shortage, the effect of a longer year or the value of a different scholar assignment order. Dawn checks use the settlement validator in memory. Player saves and packaged controls need separate checks.

The [earlier experimental results](https://github.com/mortenbroesby/beyond-the-hills/blob/64f187641d2bc08c23f0d8574c93f5c9cc38599b/Tools/ResearchBalance/README.md#matched-village-trials) used substituted code and the old biscuit economy. Keep those numbers separate from this comparison.
