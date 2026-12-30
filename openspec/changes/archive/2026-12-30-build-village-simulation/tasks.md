# Smarter villages

[Open epic #550](https://github.com/mortenbroesby/beyond-the-hills/issues/550) · [Architecture and evidence](design.md) · [Observable requirements](specs/village-simulation/spec.md) · [VillageLab](../../../../Tools/VillageLab/README.md)

Planning only. Implement each numbered story as a small verified change. Commit its scope and scenarios before code. Record revision, baseline, fixture, replay command, result and remaining risk here before checking it off. Update the issue when a milestone passes on remote main. Keep the epic open until the final player trial.

## M1 · Observe a decision

- [x] 1.1 Characterize the clock in ValleyStep and DailyLife. Compare one batched advance with equal individual steps and pause. Prove a delivery at SupperTick arrives after service. Record worker order and in-pass claim changes.
- [x] 1.2 In the headless harness observe FoodDelivery.Reserved at step entry, before ScheduleWork and at each actual receiver query. Reproduce the [windmill example](design.md#why-timing-matters) on the pinned version and add a small competing-workers fixture for future revisions. Return the live answer. Explain any fixture drift.
- [x] 1.3 Add opt-in, bounded decision records with a stable candidate order and explicit exclusion reasons. Run with records on and off. Require identical day hashes, claims, sampled states and random progression. The disabled path must allocate no trace objects.

**Gate** — Reproduce a specific wrong answer from stale data without changing a single assignment. M2 depends on this comparison.

## M2 · Share facts safely

- [x] 2.1 Extract current receiver eligibility and incoming quantities from BreadRoutes, FoodDelivery and WorkerScheduler. Test two carriers, the last slot, a cancelled job and a worker already carrying cargo. Compare the old and new answer at every decision before replacing a caller.
- [x] 2.2 Reconcile physical stock, commitments and reserves against existing Hall, supper and ConstructionBudget calculations. Follow one unit from source to carrier to destination through diversion and restore. Never debit a projected delivery.
- [x] 2.3 Introduce the second caller for log, sawmill and plank delivery. Preserve construction priorities and fuel protection. Test two projects competing for the last plank. Only generalize the facts that food and timber share.

**Gate** — Food and timber use shared queries while each retains its own rules. Replay output remains identical. No parallel stock ledger.

## M3 · Forecast what can finish

- [x] 3.1 After M2, compose travel, pickup, queue, recipe and final handoff times in simulation ticks. Test 3399, 3400 and 3401 against actual supper service. Check a bridge detour, disconnected gate and route changed after selection.
- [x] 3.2 Measure complete units deliverable before a deadline. Test shared carriers, absent baker, power loss, full output, suspended receiver, skill and batch yield. With fixed inputs compare predicted and observed completion ticks. With uncertain inputs report the assumption or unknown.
- [x] 3.3 Use the same calculations for a plank reaching a site. Change only a cart, crew, route or machine in each comparison. Distinguish a faster operation from an earlier usable unit. Check for double booking across parallel chains.

**Gate** — Explain why a nearer receiver loses and why a faster machine can leave output unchanged. Verify with actual deliveries. Forecasting is still read-only.

## M4 · Bound the cost

- [x] 4.1 After M2, profile direct reads at 8 and 32 residents, with 750 sites as a capacity test. Count scans, route calls, managed bytes, p99 tick time and memory after restore. Run independently of M3, then repeat with both M3 callers.
- [x] 4.2 Only where measured, compare direct reads with reuse by affected site, good and route. Force invalidation on bridge changes, suspension, crew swaps, delivery, demolition and restore. Test more than 64 sites and reuse of a removed site's index. Compare every result to a direct read.
- [x] 4.3 Bound work by candidate counts and use a deterministic fallback. Run five alternating Release pairs on a quiet machine. Reject reuse that fails to reduce its target work, leaks across towns, adds steady allocations or repeatedly raises p99 by more than 5%. Report noise and repeat inconclusive pairs.

**Gate** — Keep direct reads when cheaper. M5 needs both forecasts and a measured budget. No wall-clock cutoff or camera-dependent economy.

## M5 · Compare choices without issuing orders

- [x] 5.1 At existing dispatch points compare the current receiver with the earliest feasible complete chain. Log why a closer route loses. Respect HaulPriority, named jobs, reserves, manual orders and live eligibility. Replay with observation disabled and enabled.
- [x] 5.2 At existing delegated reviews compare at most three goals, food, shelter and renewable timber. Trace both GrowCommunity and NextOrder. Preserve PlanningReview versus PlanningRound and the chosen yard on blocked attempts. Use one bounded prerequisite search of at most 128 combinations. Ties keep the current feasible choice.
- [x] 5.3 Run the [comparison matrix](#comparison-matrix). Identify a case where current choices cause measurable harm and an alternative could have acted in time. Record the outcome to improve and protected outcomes before trialling a policy. If no such case exists, keep current choices.

**Gate** — Observation changes no state. Explain one failed option and prove the proposed action has time and authority to help.

## M6 · Prove a better village

- [x] 6.1 Trial one delivery rule in a controlled branch. Require fewer missed portions or fewer late usable deliveries in the declared shortage, no increase in missed meals or departures on any control seed and zero lost goods, duplicate claims or player overrides. Revert if it fails.
- [x] 6.2 Evaluate a mayor rule and its preview across changing review intervals separately against the winning delivery baseline. Require the declared long-term improvement without consuming protected stock. Pause, dismiss the mayor, take control of Runa and restore mid-trip. No automatic order may survive lost authority as a new decision.
- [x] 6.3 Replay the accepted rules twice, including after restore. Compare headless results with packaged Mac and Web at both scales. Demonstrate the limiting step, changed outcome and immediate player intervention in play. Link evidence to River Meadow without closing its independent presentation checks.

**Done** — Both callers are in use, the selected intervention improves its declared outcome, protected controls pass, CI and review pass and the integrated work is verified on main. Leave unsuccessful policy experiments documented and the affected story open.

## Comparison matrix

- Run `dotnet run --project Tests -c Release` and compare `--settlement-trace` and `--crowd-profile` on matched revisions. Keep the same SDK, inputs and tiering. Compare all three digests in parity stages. For changed policies require deterministic replay within each variant and report all outcome differences.
- Use VillageLab run, replay and compare with opening.json and busy.json, 24 starts each. Pair busy with zero and four initial loaves. On Easy seed 1 inspect the actual admission check before treating a spare bed as capacity to grow. Keep Easy seed 2 as a contrast.
- Repeat zero bread with only Bread ticks changed from 80 to 40. Run winter.json unchanged and the recipe variant separately on Normal seeds 7 and 17 for 56 days. Never pool historical fixture results with live village openings.
- Author deterministic fixtures for one missing worker, a bridge detour, a full Hall, cancelled delivery, last plank, protected fuel, a player blueprint and mayor dismissal. Include one true shortage and one situation where no action can improve tonight. Preserve deliberately difficult starts.

### M1 verification scope

Use the Release Tests harness for 1.1–1.3. Add a focused decision command alongside the default suite. Compare opening, crowded and Building Rush days, a small two-source contest and one-step Hall handoffs. Retain the existing settlement and crowd commands as independent controls.

### M1 evidence

On 8e368837 against 199754b5 run `dotnet run -c Release --project Tests -- --decisions`. A loaf delivered at 3399 was available for supper. Deliveries at 3400 and 3401 were late. Two farms competed for one mill. The second saw the claim, then saw its release and explicit priority. A hundred warmed receiver checks with observation disabled allocated zero bytes.

Across 4,800 steps per scenario, compared public state every 200 steps between control, observed and batched runs with zero-time pauses. The observer checked worker order and counted only live reservation queries. Opening, crowded and rush retained 14, 0 and 12,720 candidate and result records. Two-record buffers preserved the same prefix and counters. Building Rush reproduced the day 1 tick 2508 release at mill 6. Reservation state changed on 53 steps from entry and on 47 during dispatch. One of 61 live receiver queries differed from the sampled entry state. No decision used that sample.

The full Release suite, 680 SimulationProperties cases and six VillageLab tests passed. Compared `--settlement-trace` byte for byte (36 records) and `--crowd-profile` state and outcome fields (three days) with clean main. The harness lives in Tests. Other builds omit the partial calls. No scheduling policy changed.

### M2 verification scope

Compare live queries at existing decision points before cutover. Exercise delivery room, worker and slot identity, food and timber reservations, shared rack logs, construction bills, winter fuel, supper and restored cargo. Replay all M1 fixtures and compare with unmodified main.

### M2 evidence

Before switching callers, compared each decision in a temporary instrumented Release suite based on 2a9f0e3e. Evaluate the original expression and the new query immediately beside it, with no intervening assignments. Assert the same quantities, carrier reference and roster slot or busy result. All 2,882,833 comparisons matched. Counts were 255,991 food receiver checks, 943,752 Hall room checks, 109 food porter selections, 187,645 rack counts, 802,030 timber stop checks, 403,090 timber porter selections, 101,875 inbound log counts and 188,341 construction bills. Removed the comparison code. No new reservation state or route search.

Run `dotnet run -c Release --project Tests -- --claims`. The last slot excludes the owner's uncollected promise but still counts its loaded return. A diverted sack restored as a single Hall load, an arriving loaf missed that tick's supper, and firewood, fuel, two-log carts and competing sawmill orders retained their protections. The existing ConstructionBudgetChecks also verify an in-flight plank and a suspended order.

At 1113699b against 4189e58b the full Release suite, 680 property cases, six VillageLab checks, all 36 settlement records and all three day digests and outcome counters passed. The M1 windmill release remained at day 1 tick 2508. Timings under concurrent Unity activity were unsuitable for performance claims.

### M3 verification scope

3.1 Compare the two real late flour routes and the three service boundary ticks. Requery a moved and missing bridge. 3.2 Compare fixed crew handoffs, one spare collector versus serial trips, bonus yield, skill and unstable power. 3.3 Follow shed to saw to Hall to site. Hold builder release fixed while varying machine speed. Check competing crew and material claims. All trials are observational with unchanged replay as the control.

### M3 evidence

Run `dotnet run -c Release --project Tests -- --forecast`. In the two live priority controls the near oven received flour at 3126 and finished at 3321. Its loaves arrived at 3436 and 3551, feeding 4 of 8 with existing stock. The other oven received flour at 3196 but needed only 27 ticks each way from the Hall. It finished at 3303 and delivered at 3330 and 3357, feeding all eight. Shifting that dispatch to land at 3399, 3400 and 3401 served 6, 4 and 4 respectively. No change to receiver choice.

For timber, fix assignments and drive in the test while executing the worker step, stock transfers, processing and construction handoff. The hand saw finished at 271, the motor at 231. Both delivered at 684 with the builder released at 600. An available builder brought the powered receipt forward to 386. A two-log cart changed the load but left the first receipt at 684. Uncertain power produces no estimate. The tests also cover crew contention, blocked routes, bonuses, queueing and full storage.

These are one-batch estimates for specified workers and stable conditions. Recheck live eligibility before use. They do not predict future dispatch, automatic feeders, power allocation, shifts, or competing stock changes. M4 measures cost before any policy experiment.

3.3 review follow-up — The original direct assignment missed the nine ticks to borrow a hammer. Reproduced 675 predicted versus 684 observed. Through Assign, the equipped builder delivered at 675 and the borrower at 684. Only the equipped builder beat 680. Forecast and dispatch now share the loan check.

The full Release suite, 680 properties and six VillageLab checks passed before the loan correction, including byte-identical settlement traces (36 records) and three matching crowd digests and day outcomes against d92c5d49. Repeated the focused tests after the correction.

### M4 verification scope

4.1 Profile live claims alone and with fixed-crew bread and plank comparisons. Count worker visits, route searches, managed allocations and p99 separately from restore size. 4.2 Compare every option against a fresh query across mutations, restore and index reuse. 4.3 Exercise overflow and five alternating pairs with timing isolated from gameplay. Keep ordinary single queries unchanged and document rejected optimizations.

### M4 evidence

Run `dotnet run -c Release --project Tests -- --forecast-budget` for direct equality after changes, index 749 replacement, save restoration and the four-option cutoff. Run `DOTNET_TieredCompilation=0 dotnet run -c Release --project Tests -- --forecast-profile` for costs. Based on b61610b5. Mode 0 reads five M2 claims, mode 1 adds two oven and two project queries directly and mode 2 compares those alternatives in two calls. Keep the fixture stable and time the cost alone, then alongside an independently advancing opening or crowded simulation each tick. The capacity test pads both to 750 with suspended sites. This measures continuous load, not a predicted player frame rate.

Counted visits in a temporary instrumented build at each DeliveryClaims worker iteration and Town.Route entry. Per fixed sample, claims alone visited 45 or 165 workers and needed no paths. The combined direct reading visited 153 or 561 workers and ran 18 searches. Sharing the Hall room and common trip within each call visited 135 or 495 and ran 13 searches, reducing footprint checks from 13,500 to 9,750 at capacity. No stored index. Keep direct claims for individual reads.

Quiet Release trial, 2,000 samples per run, five alternating pairs. Times in microseconds are medians of run percentiles. The retained estimate averages four additional restored decision fixtures after collection. Warmed isolated queries used zero managed bytes in all modes. Entire advancing towns still allocated 13–39 KB over 2,000 steps.

| Adults / decision sites | Claims only p99 | Tick + claims p99 | Tick + direct p50 / p99 | Tick + shared p50 / p99 | Restored bytes |
| --- | ---: | ---: | ---: | ---: | ---: |
| 8 / 8 | 0.13 | 43.77 | 178.52 / 241.31 | 140.12 / 217.52 | 540156 |
| 32 / 8 | 0.31 | 161.84 | 198.11 / 312.29 | 159.19 / 241.80 | 570170 |
| 32 / 750 | 0.29 | 339.38 | 1066.25 / 1559.88 | 822.47 / 1254.47 | 3376052 |

Discarded an initial overlapping Unity build. Sampled background CPU every three seconds. One quiet 8-adult pair rose 12.5% at p99. Repeating that scale alone during another quiet window reduced p99 in all five pairs (median 242.99 to 198.20). Including six less isolated runs with background bursts, the seven full trials had 1, 2 and 2 increases above 5% in 35 pairs per scale. Median paired changes were -12.5%, -17.3% and -23.0%. The repeated quiet checks support call-local reuse. No cross-tick cache or scheduler change. In M5 only compare at the existing decision, decline over four options and keep the original action on uncertainty.

### M5 verification scope

5.1 Observe the short flour route, explicit priority, named jobs, live exclusions and an unrecoverable deadline. 5.2 Compare the mayor review with a three-goal ranking and existing seven-project search. Test a blocked review, player blueprint, dismissal, actual seventh admission and competing first orders. 5.3 Run the matrix above, compare same-build traces with observation enabled and disabled, then record proposed interventions and protected outcomes before any gameplay trial.

### M5 evidence and M6 trial criteria

Run `dotnet run -c Release --project Tests -- --planning-trace`. Only the test assembly supplies the partial observers. It compares serialized state with observation off at the claim, supper and daily boundaries. A blocked review advances PlanningReview alone. Restoring stock yields the original yard. A player blueprint, pause or dismissal yields no competing proposal. Price the highest of at most three needs with at most one extra ProjectSearch (seven bits, 128 combinations). Keep ties. No offline GOAP extension was needed to identify the missing oven.

**Delivery trial** — In the late flour fixture the actual claim stayed at oven 2, serving four of eight. Predicted first receipt was 3436 versus 3330 at oven 3. M3 verified both paths in the headless simulation with explicit priority controls. At 80 ticks remaining neither can help. Keep existing decisions on uncertainty, unavailable crew, names, suspension and priority. For 6.1 require all eight served in the recoverable case and unchanged ownership and balances, including cancellation and mid-trip restore.

**Mayor trial** — In a constructed Easy 1 River Meadow checkpoint, six adults have eight flour, no stored bread, no garden or packed meal, complete timber and milling workshops and a busy Runa. The first automatic project was a school. A separate player bakery order before the first step tests feasibility, not the final automatic policy. At reviews 1201 and 1801 both fed six. At 2201 the school served two and the bakery six. At 2601 the result was zero versus six. At 3001 both missed all six. This rejects an unconditional bakery recommendation. At 2201 the player control fed everyone over five days, both reached nine adults on the fifth day and the forester opened on day two instead of day one.

For 6.2 keep the accepted delivery baseline and require fewer cumulative unserved diners over five days at 2201, no decrease in adults or increase in departures, and a working forester by the end of day two. Respect planned yards, study control, staffing, rebuilding delays and protected planks and stone. Reject a policy that costs a meal or departure on any control seed. Never assume that the player placement proves automatic success.

**VillageLab controls** — At 5e5ecb59 run and replay opening, busy, busy with zero or four loaves, zero with only Bread ticks set to 40, winter and winter with that recipe change. Compare busy with opening, zero and four, zero with the faster recipe, and the two winter reports. Each public set covered 24 starts × five days. All were fed and none departed. Zero bread changed dawn population on 36 days across 12 starts versus busy. Four loaves matched all 120 busy dawn counts. Faster baking raised output from 456 to 468 loaves without changing a single zero-bread dawn population. Separately each 56-day historical winter pair (Normal 7 and 17) fed all 896 diners with no departures, 484 loaves baked and identical dawn populations.

The dawn-three square check on busy Easy 1 had eight beds but lacked one loaf with a zero start. The seventh resident joined on day four tick 452 versus day three tick 42 with default stock. Easy 2 admitted at day three tick 614 in both runs. The first bakery was complete on day five in all four cases. Changing that bakery cannot repair this admission delay.

For the enabled comparison, copy Tests/PlanningTrace.cs and Tests/DecisionTrace.cs into the simulation directory in a disposable VillageLab checkout and set `t.Shadow=new PlanningTrace();` just after opening selection in its runner. Repeat the seven runs. All 824 daily records including state digests matched the baseline. The Release suite, all 680 property cases, six VillageLab checks, 36 settlement records and three crowd digests and day outcomes passed against 5e5ecb59. Observation leaves all gameplay decisions unchanged.

### M6.1 verification scope

Use the M5 controls for the automatic delivery trial alone. Compare all seven VillageLab scenarios against 1b1a9158. Exercise both explicit routes, priority, naming, protected targets, candidate overflow, sufficient food, timely nearest receipt, late tie, interrupted pickup and same-build recovery. Preserve the existing headless and player proof control for the slower journey by giving it explicit priority.

### M6.1 evidence

Run `dotnet run -c Release --project Tests -- --supper` and `--planning-trace`. Before the rule the automatic claim chose oven 2, serving four of eight. With the rule the idle carrier chose oven 3, delivering both loaves before service and feeding all eight, including after restore. An explicit order for 2 still served four and stored both late loaves by dawn. An explicit order for 3 served eight with or without a paused mayor. A helper at the mill kept the timely nearer trip. The original rule still decides with named work, priority, a target, a missing baker, sufficient stock, a suspended receiver, five ovens or two late routes.

Suspending before pickup released the claim and left the sack on the rack. Suspending after pickup sent one sack to the Hall. Close the other oven too when observing Hall stock because it can withdraw the return in that step. Both restored trips passed checkpoint validation. No extra production or loss. The packaged late control now explicitly requests oven 2. Mac and Web acceptance remains in 6.3.

Compared all 824 daily records, including digests, with 1b1a9158 using the seven M5 scenarios. Every record matched and all seven trials replayed. The full Release suite, 680 properties, six lab checks, 36 settlement records and all three crowd digests and day outcomes passed against a9b1b4da. Keep the delivery rule as the baseline for 6.2.

### M6.2 verification scope

Use the M5 shortage and timing sweep with the 6.1 baseline (994ae407). Keep independent explicit order controls. Verify the actual review and selected yard, the deadline, resource and authority guards, recovery and timber renewal before accepting the mayor change.

The five-time `--mayor-recovery` trial passed against 994ae407. Automatic orders at 2201 and 2601 fed six. Over five days at 2201, 36 of 36 ate compared with 32 on the baseline, the forester had a grove on day two and nine adults remained at the fifth dawn with no departure. Explicit priority, material guards, paused delivery, dismissal and restored Runa control passed. Check the changing review interval and full controls before accepting.

### M6.2 evidence

The old preview could disagree with the actual order at a change of review cadence. The timing sweep exposed a mismatch at 2200. Price the interval after the present decision for both callers. Do not advance to the next review before evaluating the yard. A blocked review still preserves the yard when its need remains urgent. The sweep, guard cases and authority tests now pass.

Run `dotnet run -c Release --project Tests -- --mayor-recovery` and `--planning-trace`. In the timing sweep reviews 1201 and 1801 kept the school and served six. Reviews 2201 and 2601 chose the bakery at (3, −3) and served six instead of two and zero respectively. Review 3001 kept the school and both missed six. Over five days at 2201 the mayor fed 36/36 compared with 32/36 on 994ae407. Nine adults remained, nobody departed and the forester with a grove opened a day later, on day two. The explicit player bakery control also served 36. Pausing mid-plank, taking Runa, restoring and dismissing the mayor yielded one arrival and no later order.

All seven VillageLab scenarios replayed and all 824 daily records including state digests matched between b8f11b2f and a4f68dce. The original delivery baseline also matched all 824 records before the separate berry gathering changes. The Release suite, 680 properties, six lab checks, 36 settlement records and three crowd outcomes matched the earlier control. Rechecked the automatic orders and preview on bb8cab26 after the berry layout changed. On Easy 1 with no starting bread the day-three admission gap is now two loaves and the seventh resident still arrives before the first bakery.

Review added a two-hand counterexample to `--mayor-recovery`. With four residents returning home the idle pair used to qualify, even though prior shops bid first. The fixed-crew estimate now budgets one worker per active earlier workshop, including a farm with field work. It conservatively keeps the school when a shop might be blocked. The new guard failed on the previous head, then passed along with both successful review times and the five-day control.

### M6.3 verification scope

- [x] Compare repeated headless, ProfileMac and ProfileWeb traces at eight and 32 residents with real save round trips, meal deadlines, actual building work and player overrides. Verify normal builds omit the fixtures. Record visible evidence and link to #528 without accepting the separate interface story.

### M6.3 headless evidence

Compared the exact merged 6.2 code at c852b8f6 against bb8cab26 after the berry layout update. All 824 daily records matched across seven VillageLab cases including normal, zero and four bread openings, fast recipes and winter. Replayed all seven from their reports. No seed increased missed portions or departures. At the 6.3 harness base, 36 settlement records and all three day digests matched, the Release suite passed, 680 properties passed and six lab tests passed.

Run `dotnet run -c Release --project Tests -- --village-replay`. At ada08d25 plus the profile harness, each of six cases matched two restored replays. Both populations received automatic bread at tick 3330 before service at 3400. Explicit oven 2 returned at 3436, leaving four diners hungry and two late loaves available at dawn. The paused mayor's order delivered one plank before dismissal at 2301. First bread arrived at 2727 and 2682 respectively. Recheck these markers in ProfileMac and ProfileWeb before acceptance.

- [x] Investigate intermittent disabled receiver allocation failures seen on #592 and #580. Keep the 100-query zero-byte assertion strict, identify the allocation source if reproducible, compare repeated checks and confirm a deliberate per-query allocation fails.

The allocation check failed intermittently in CI on #592 and #580 and passed on unchanged reruns. Locally the original warmup did not reproduce a nonzero sample in 8 processes × 256 batches × 100 queries each with default tiering or the same workload with tiering off. The cause remains unconfirmed. Warm the identical 100-query loop including both counter calls, measure the next 100 once, verify the selected mill each time and report exact bytes. Three fresh Release `--decisions` runs passed. In a disposable copy adding `GC.KeepAlive(new byte[8])` on every query failed with 3,200 bytes. No retries, allocation allowance or runtime changes.

On the first Mac replay the test's final fractional advance from 3436 ended one tick early in the explicit route. Advancing the remaining whole 20 Hz steps fixed the harness without changing the clock. Two ProfileMac launches at 1280 × 720 then matched all 20 lines exactly and wrote 20 captures each. The 32-resident bread reports showed 28 served versus 32, and the mayor panel showed paused delegation. Inspection also caught the test opening Chain without choosing an oven. Use the existing OpenBreadChain helper with the loaded carrier's site for the replay. The combined headless replay still matches after #580. The same Unity compiler response files with current simulation sources and Mac or Web symbols omitted the four fixture symbols (VillageRun, MayorTrial, FlourTrial and BuildingRush) in both normal compilations and retained them in both profiling controls.

ProfileWeb with the ff0b098b harness passed two separate Chrome 159 sessions at 1280 × 720 using `node Tools/profile-web.cjs --villages` against loopback port 8800. Both 20-line extracts matched the headless trace byte for byte. The full Release suite after #580 includes the same replay and passed along with the matched settlement trace, day digests, 680 properties and six lab tests.

### M6.3 player acceptance

Built with Unity 6000.3.31f1, the Mac Performance and Web Performance build profiles and ValleyBuild.ProfileMac and ValleyBuild.ProfileWeb. The corrected ff0b098b harness passed two launches per platform. Compare the 20 lines starting with `PROFILE village` from each launch to `--village-replay` using cmp. All four extracts were byte-identical. Each profile run compares a continuous control to the real ValleySave write, load and scene restore. No production save slot was used. The packaged trials used the simulation at a808d1b5. Headless results were repeated on aae2c53f after the independent red-door changes.

The [assigned delivery](../../../../captures/VillageDecisions/Delivery.jpg) targets the second bakery. Both routes bake two loaves and the limiting step is getting them back before tick 3400. Compare [automatic delivery](../../../../captures/VillageDecisions/Automatic.jpg) with the [explicit oven order](../../../../captures/VillageDecisions/Ordered.jpg). The player can [pause the mayor](../../../../captures/VillageDecisions/Pause.jpg) during delivery and [keep control of Runa](../../../../captures/VillageDecisions/Control.jpg) after dismissal. These are scripted desktop captures. The independent River Meadow presentation and physical device checks remain with [#528](https://github.com/mortenbroesby/beyond-the-hills/issues/528).

[Evidence shared with River Meadow](https://github.com/mortenbroesby/beyond-the-hills/issues/528#issuecomment-8229840175). The original player stories remain open.
