## Context

[Design decisions](../../../../game-design.md) 08, 12, 16, 18–20, 27 and 28 govern skill, work, ownership, meals, assignment, production, player control and time. Preserve [navigation and dispatch](../../separate-navigation-dispatch/specs/settlement-scheduling/spec.md), [household forecasts](../../forecast-household-dawn/specs/village-economy/spec.md) and [the second supper](../../improve-mayor-supper/specs/living-village/spec.md). Keep [River Meadow M6](../2026-12-31-grow-river-meadow-life/tasks.md#m6--a-winter-worth-planning-for-1620-2224) focused on player choices. Share the underlying calculations.

### Why timing matters

At a60bd00c a temporary Release probe compared FoodDelivery.Reserved at step entry with the live value at the reservation check in BreadRoutes.Customer. The Building Rush day had 61 such queries. On day 1 at DayTick 2508, site 6 (Windmill) changed from reserved to free before that check. Using the entry value would wrongly exclude it. This observation does not establish that the mill would win. Across 4,800 steps the end-of-dispatch mill or bakery reservation differed from step entry on 53 steps and from immediately before ScheduleWork on 47. The probe returned the original live answer. Opening, crowded and rush state digests and outcomes matched the uninstrumented build. Reproduce in M1 before extracting anything.

At 9b0ecf4d two sets of 24 busy five-day starts with zero initial bread differed only in bread recipe duration (80 or 40 ticks). Faster baking produced 468 loaves against 456. All 120 dawn population counts matched. On Easy seed 1 the seventh resident arrived before the first finished bakery. Both historical 56-day winter pairs served 896 portions per variant with no misses. These are controls. Measure the first blocked step and the time when changing it could matter.

## Decisions

### One authoritative clock, several kinds of work

| When | Read and calculate | Who may change the world |
| --- | --- | --- |
| Each 20 Hz step | Existing movement, production, guard checks and deliveries | Existing worker and site transitions in their current order |
| On a dispatch decision | Eligible receivers, available stock and time to usable output | Existing assignment methods after live revalidation |
| At a delegated daylight review | Food, housing and renewable timber risks over days | Existing mayor path within player permissions |
| At dawn, supper or a seasonal boundary | Actual consumption, admission, departures and reserves | Existing calendar rules |
| Offline in VillageLab | Compare the recommendation to the choice and outcome | No writes back to the running game |

ValleyStep.StepValley runs DailyLife before worker deliveries, PlanConstruction before StepWorkers and ScheduleWork after workers advance. A batched Tick can contain many such steps. Preserve those boundaries and the existing ordering inside each pass. The camera, elapsed CPU time and frame rate cannot change the result.

### Ownership and flow

1. **Ask a narrow question.** A query reads the current Town by reference. Return small values with units, evaluation day, tick and phase. A recorded observation is historical. Within a pass, re-read mutable facts after each commitment. Do not copy the whole settlement per step.
2. **Reuse the current owners.** FoodDelivery and worker tasks own receiver claims. DeliveryRoom handles incoming Hall loads. WorkerScheduler owns eligibility. Existing stock, household reserve and construction budget rules decide availability. Distinguish stored, committed, carried and pending goods. A promise and its physical unit must never both count as supply.
3. **Estimate without spending.** For each candidate return earliest usable tick, supported units by the deadline, limiting step and assumptions. Distinguish impossible, possible under stated assumptions and unknown. An optimistic bound can rule a route out. It cannot guarantee delivery. A missing input or path is never a zero-duration leg.
4. **Commit once.** Existing assignment or placement code rechecks eligibility, route, stock, priority, room and authority at commitment. If another worker wins, discard the stale option. Preserve current fallback and release behaviour. Forecasts never own reservations, consume randomness, alter review counters or mutate route scratch used by active workers.
5. **Observe outcomes.** A bounded, optional trace records the decision phase, available alternatives, exclusions, chosen action, first failed assumption and actual handoff. Keep diagnostic data outside saves. No per-worker string formatting in the normal loop.

### Worked deadline and capacity example

Suppose the first input is ready at tick 3250. Moving it takes 45 ticks. The oven is busy until 3300, baking takes 80 ticks and the final handoff takes 20. Earliest usable time is max(3250 + 45, 3300) + 80 + 20 = 3400. Supper runs first at 3400. That food is late. A second oven ready at 3295 could finish at 3395 if a baker, carrier and storage slot are free. Speeding the first trip alone cannot release the occupied oven. These are illustrative durations, not balance changes.

Build a small schedule for the required units. Start each operation at the latest of input arrival, workstation release and eligible worker availability. Include pickup, travel, output collection, return when required and receiver capacity. Independent lines may overlap. Two lines sharing one worker or the last plank cannot book it twice. Count only complete batches with usable output before the deadline. Use actual recipe yields, speed modifiers, path costs and existing timing precision. Compare to observed completion in controlled fixtures. Reuse this calculation for a log reaching a sawmill and a plank reaching a building site before considering a generic chain graph.

### Scaling and recovery

Start with direct reads. Profile repeated work before adding indexes. Route facts can depend on map revision, endpoints and movement conditions. Stock, work, crew, priority, learning and power can change without a map edit. Keep those live unless every invalidation is enumerated and tested. If reuse earns its cost, coalesce affected queries in stable order at their next legal decision point. Bound pending work by live sites and goods. A dirty or missing entry falls back to the direct query. Discard derived state at replacement, restart and restore. Test more than 64 sites and reused indices. No background simulation based on camera distance.

### Alternatives from production games

| Reference | Technique worth testing here | Boundary |
| --- | --- | --- |
| [Factorio belt optimization](https://factorio.com/blog/post/fff-176) | Group shared work and update just the values that change. First measure repeated route and queue queries. | Retain individual carriers, cargo and ownership. |
| [Cities: Skylines II traffic AI](https://www.paradoxinteractive.com/games/cities-skylines-ii/features/traffic-ai) | Compare time and costs across routes. Extend the comparison through the last handoff. | Existing reachability and explicit priorities still apply. |
| [Shadows of Doubt citizens](https://colepowered.com/shadows-of-doubt-devblog-15-moving-in-the-citizens/) | Give goals and low-level actions distinct update schedules. | Keep economic decisions independent of visibility. |
| [Decima HTN planning](https://www.guerrilla-games.com/read/htn-planning-in-decima) | Trace failed preconditions and compare authored decompositions for repeated recovery sequences. | Only add a hierarchy if the existing project search fails a named case. |

Keep immediate actions guarded. Compare a deterministic urgency ranking with existing mayor choices. Use the seven-project ProjectSearch for prerequisites. Trial goal-oriented action planning (GOAP) offline only if a concrete sequence defeats that search. Time, resource consumption and queues can make two paths to the same set of buildings inequivalent. A planner must distinguish those states before comparing costs. Avoid a new planner per resident or a full engine rewrite.

## Rollout and risks

Extract one query at a time with the original as a comparison. Remove duplicate paths after parity. Make forecasting observational first. If the estimate is unknown, the work budget is exceeded or a guard changes, the current rule decides. Evaluate delivery and mayor policy separately. Revert a failed policy independently of the read-only work. No new persisted intention until save, interruption and recovery semantics have their own accepted examples.

## M1 implementation boundary

Instrument the existing food receiver loop in its natural order. Compile partial observation calls only in the headless test assembly. Keep per-town buffers outside serialization. Capture entry, the moment before dispatch and live receiver checks, including reservation, disqualification, gate and path failures, priority and the winner. Do not query extra routes. Keep cheap counters after the record buffer fills and count dropped records. Test with observation absent, bounded and saturated. Include exact step batching, zero time and bread delivered at the Hall across supper. Only existing worker methods can claim a site. Removing the observer and its partial calls leaves the original policy intact.

## M2 implementation boundary

Keep worker tasks as the only delivery claims. A read-only view over the live worker list answers whether a receiver is busy, how many units are bound for Hall storage, which logs are promised at a rack and which building materials are on the way. It cannot change a task or withdraw stock. Share the idle porter scan in roster order while retaining the food-only exclusion of appointed hut workers. Continue using the same gate revision and route checks. Keep FoodDelivery.Accepts, current stock targets, heat priority and scheduler slot ownership authoritative.

For a pickup check, ignore that worker's uncollected promise only. Count loaded returns at their actual quantity. The existing firewood cart rules still decide how many logs can be collected. The building budget and dispatch must deduct the same outbound construction loads, with the original clamping and suspension rules of each caller. Neither incoming food nor forecast output can be served early.

Before replacing callers, compare each new query with the original answer in a temporary instrumented Release run. Compare identities, slots, quantities and booleans. Discard the duplicated calculations after parity. Roll back the narrow caller if the selected work, ownership or replay changes.

### M3 · One supplied batch

Evaluate alternatives at dispatch, in day ticks. A fixed crew specifies a pickup worker, operator, optional second collector and (for construction) builder. Assume immediate dispatch on release, unchanged walking routes, work benefits and drive, and no competing orders. Model the producer taking the first unit home, a separate collection trip for spare bread, and a Hall transfer before construction. Bound the calculation to one batch and one requested site plank. Compare alternatives separately. Reject concurrent use of the same workers, source, receiver or building. Recompute after changes. Do not retain predictions across steps or replace assignment checks.

Unknown staffing, occupied lines without a release time and variable power cannot promise units. A closed gate, suspended operation or unavailable material blocks the current offer. Record the tick at each handoff to separate a late start from a slow return. The forecast has no automatic caller until the observation experiment. Removing it and its checks rolls back the experiment.

### M4 · Cost per dispatch decision

Measure live claims independently, then price the same work with two bakery and two construction alternatives. Separate whole-day step measurements from the controlled decision cost. Use restored fixtures at 8 and 32 adults and a 750-site capacity fixture. Count calls and scans in the headless assembly. Use elapsed time only for reporting. No extra decisions in normal play.

Provisionally allow at most four complete alternatives per comparison. If a fifth is needed discard the whole comparison, preserving the existing choice. Measure repeated reads first. Trial reuse only for common inputs within one synchronous query over a fixed source, product, crew and deadline. Never hold a booking or a path between calls. This permits live direct reads after any mutation without site masks, revision guesses or save changes. Keep direct calls as the oracle and rollback path.

### M5 · Observe the choice before commitment

In the test assembly only, observe the existing flour candidate loop and winner before a claim. Compare at most four live options for one idle carrier and an eligible baker. Keep the current decision on explicit orders, named assignments, uncertain staffing, ties, overflow and impossible deadlines. Record arrival and receipt, then compare with observed service. No new clock, dispatch, order or UI. Remove the partial hooks and test observers to roll back.

At each delegated daylight review capture the actual visitor check, then the actual construction choice before placement. Distinguish the review number from the placement round. Compare unmet food, shelter and renewable timber needs. Keep unfinished or paused sites, player decisions and resource protection authoritative. Use one additional ProjectSearch for the selected goal, at most 128 distinct opening combinations. Compare an affordable prerequisite with the existing proposal without placing it or advancing the round. Follow the actual admission and yard in the control. Use a separate player order as a feasibility control before proposing a mayor change.

Predeclare two shortages. In LateFlour, improve portions served at tick 3400 without changing priority or inventory. In a delegated village with stored flour, staffed timber supply, missing oven and a competing school, improve sustained food coverage over several days without losing residents, breaching reserves or abandoning renewal. Compare each against equal starts with only the first order changed. Keep rejected cases and protect the 24 public openings, hard starts and historical winter controls.

### M6.1 · Change one flour claim

Only when an idle automatic carrier is actually collecting flour for a short supper, reuse the existing eligible receiver scan. If the nearest oven would deliver no loaves before service and another would deliver at least one, pick the earliest first receipt, retaining site order on ties. The pickup worker may return for spare loaves. The normal scheduler alone assigns workers. Require a separate eligible Hall baker, stable inputs, no competing priority, named job, custom target or hauling post and at most four candidates. Otherwise keep the normal receiver. Never change a booked trip, serving order or mayor policy.

Check the original late route under explicit player priority, the automatic choice and a priority for the faster route. Suspend before and after pickup, restore the active trip and inspect Hall receipts and dawn balance. Keep the existing packaged proof's late control explicit. Revert the delivery change independently if any control loses a meal, resident or player decision. Final packaged acceptance belongs to 6.3.

### M6.2 · Rescue a supper before forestry study

Compare against the accepted delivery baseline. At the existing delegated school proposal only, consider the first missing bakery when the Hall cannot serve everyone and has flour. Respect the timber and milling prerequisites, housing, study settings, appointments, player work and haul priorities, outstanding orders, site cooldowns, crew availability, heat and public reserves. Require enough materials for the bakery, school and forester. Use the ordinary seeded yard and facing search. Price the material trips, tool pickup, labour and first usable receipt against supper and the cost of waiting for a later review. The calculation is conditional on stable staffing and routes. Keep the school if no eligible yard, insufficient time or no urgency. The ordinary placement path alone advances the round. There is no stored plan.

Test the five M5 review times before accepting a rule. Compare cumulative service, population and forestry through day five at 2201. Exercise blocked, paused, dismissed and resumed reviews, player control and same-build recovery while a material is moving. Compare the full M5 matrix against the accepted 6.1 simulation. Roll back this rule separately on failure. The later packaged trial must test the actual decisions.

### M6.3 · Compare the same decisions in real players

Keep acceptance fixtures in headless and VALLEY_PROFILE builds only. Reuse the late flour and founded shortage cases. Compare eight and 32 resident delivery runs and mayor decisions with available staffing and beds, keeping the six-person M5 calibration. Price the first Hall receipt against service. Show the real yard, loaded trip, shortage and immediate player authority in rendered play. Use ordinary commands, placement, work, supper and checkpoints. Never patch a result or give the game a second clock.

Run each path twice, continuously and across same-build recovery. Compare the chosen receiver or yard, day and tick, loaded goods, served and missed portions, population and remaining stock to headless. Check paused and dismissed delegation and Runa. Profile players use an isolated checkpoint prefix. Abort on mismatched outcomes or foreign saves. Keep the tests out of regular players. Revert only the harness on a harness fault and keep any unverified rule open.
