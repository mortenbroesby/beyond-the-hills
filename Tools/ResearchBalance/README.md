# Two research choices for owner review

Run `dotnet run --project Tools/ResearchBalance -c Release` from the repository root with .NET 8. This developer experiment compiles the simulation separately. The player retains ten studies.

Each candidate uses a fresh town. A scholar completes the live prerequisites, then a separate counter tests 800 staffed ticks (48 seconds at 1×). Missing prerequisites, an absent scholar and a suspended school block progress. The two trials compare identical batches or building jobs before and after the reward.

| Candidate | Total staffed time from scratch | Observed effect |
| --- | ---: | --- |
| Batch baking after Milling | 120 s | One flour yields three loaves instead of two. Bakery stock, daily output and ready goods agree. |
| Timber framing after Joinery | 168 s | A longhouse still costs three planks and one stone. One untrained builder takes 864 ticks instead of 1,081 by hand, or 288 instead of 360 with a borrowed hammer. |

**Batch baking needs a storage decision.** A 50% yield increase adds one loaf to every collection cycle. The current [bread route validator](../../Assets/Simulation/BreadRoutes.cs) rejects three uncollected loaves. Before adoption, check learned capacity, display, hauling and checkpoint recovery with a full rack. Compare actual supper and biscuit production before treating higher output as better food security.

**Timber framing benefits manual work most.** The trial reduces labour by 20%, rounding duration up. Progress accumulation takes one extra tick on the 1,080-tick control. Four hand-built longhouses or twelve with a borrowed hammer save at least 800 builder ticks, equal in count to the new scholar work alone. These are isolated job measurements. Walking, deliveries, multiple builders, village bonuses, training and competing jobs can change the value in play.
