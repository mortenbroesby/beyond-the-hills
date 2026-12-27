## 0. Proposal

- [x] 0.1 Trace existing controls, simulation and decisions. Separate proposed capabilities from current play and link the [design](design.md) and [seven milestones](proposal.md).
- [ ] 0.2 Review the first bread experiment with the owner. Confirm the scope of the initial interface before major visual changes.

## 1. Understand the village

- [ ] 1.1 Start with deterministic bakery fixtures for late flour, absent labour and insufficient grain. Verify the current bottleneck in each before adding reports.
- [ ] 1.2 Count stock flows and reasons for lost work. Reconcile consumption, transfers, holds, full stores, personal gifts and same-build recovery across dawn.
- [ ] 1.3 Connect resource totals to daily history, workshop detail, Show and Follow. Add market directions, map entry and explicit Visit from both modes. Check that inspection never orders a trade or walk.
- [ ] 1.4 Run the paired interventions in [the worked example](design.md#a-first-playable-experiment). Record time to identify the cause, deliveries and meals over matched periods. Test discovery on a phone and with a mouse, hints off.

## 2. Make knowledge useful

- [ ] 2.1 Preserve all three studies and current unlocks. Preview the effects of milling versus sawing from the shortage report. Check interrupted study, staff release and the four-loaf goal.
- [ ] 2.2 Add branch navigation, queue, pause and optional steward selection. Reject cycles and impossible prerequisites. Compare a day spent fishing with a day spent managing.
- [ ] 2.3 Prototype smoking with both an inland study and a coastal discovery. Verify access, attribution, duplicate handling and the first preserved catch. Review the first release before expanding to the twelve candidates in the design.

## 3. Move and transform goods

- [ ] 3.1 Trace one plank to a consumer and another to a physical depot. Test filters, capacity, reserves, cancellation, unreachable destinations and rerouting during restore.
- [ ] 3.2 Trial porter jobs, cart workshop, handcarts and later wagons. Compare equal loads on foot and road and detect congestion and starvation.
- [ ] 3.3 Add managed forestry, fuel, charcoal, furniture and food variety in playable increments. Show competing inputs, stock targets and effects on households. Test basic food and timber without advanced recipes.

## 4. Guide a specialist village

- [ ] 4.1 Try balanced and specialist ambitions with a public decision history. Verify explicit holds, staff shortages and resident freedom over a week.
- [ ] 4.2 Introduce merchant visits, local prices and standing orders. Test quote expiry, protected inputs, finite supply, concurrent reservations, budget exhaustion and no access to private property.

## 5. Settle different landscapes

- [ ] 5.1 Compare fertility, replenishment, travel and site overlays in all existing valleys. Validate mixed terrain and a viable inland start.
- [ ] 5.2 Compare inland and river mills under equal demand. Measure labour, construction and delivered planks. Review the wheel and optional mechanical connections before further industry.

## 6. Live through winter

- [ ] 6.1 Confirm mode mapping, forecasts, food preservation and heating consequences. Test every season, route closure and thaw with and without delegation.
- [ ] 6.2 Follow a household through a shortage and recovery. Record advance warning, available remedies, missed meals and departures by difficulty.

## 7. Reach neighbouring settlements

- [ ] 7.1 Pilot one caravan, then a harbour with a return shipment. Test disruption, capacity, recovery and settlement exactly once while away.
- [ ] 7.2 Trace an imported technique and an invited household through apprenticeship, local production and visible credit. Verify a peaceful alternative without migration.

## Evidence for each implementation milestone

- [ ] 8.1 For each slice update its scenarios before coding, then record revision, commands and results alongside completed tasks. Follow [Build and check](../../../README.md#build-and-check), including deterministic simulation, same-build restore, foreign-build rejection and relevant packaged proofs.
- [ ] 8.2 Compare portrait and landscape controls, pause and speed, long-running performance and existing opening trials against the prior build. Record gaps and update player documentation only for delivered behaviour. Archive after all applicable acceptance checks and owner review.

Planning evidence on ce6a861 is linked in [Starting point](design.md#starting-point). This initial planning evidence predates the gameplay trials below. The first open question is whether players can identify the correct remedy using the existing three studies and a daily report.

Planning checks passed on the staged proposal with `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --cached --check`. All 23 relative links in the proposal directory resolved, including section anchors.

## First playable slice within 1 and 2

- [x] A. Check bakery shortages and distinguish delivery, output, processing, full stores, suspension and staffing in the simulation. Record daily net goods and a bread breakdown across save and dawn.
- [x] B. Use existing Goods and school controls for a bread report, workplace navigation, market access, two study previews and one explicit follow-up study. Keep Liv's research discretion, new recipes and the wider navigation redesign open.
- [x] C. Verify in simulation and both packaged orientations. Record captures, commands and remaining acceptance.

### Bread report evidence · 20 December 2026

- `dotnet run --project Tests -c Release` passed 50 groups, including missing flour, staffing, a load on the road, full stores, suspension, biscuit use, pack transfers, dawn, restoration and interrupted study.
- Unity 6000.3.31f1 `ValleyBuild.Mac` and packaged `-valleyProof` passed at 1280×720 and 390×844. The fixture baked four loaves and recorded 32 seconds without flour. Inspected [Goods](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/DailyGoods.png), [bread](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BreadReport.png), [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BreadPhone.png) and [queued study](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QueuedStudy.png). The guide text was updated after the build.
- The report totals time across bakeries and links to a workplace of each kind. It does not attribute waits to an individual trip. Physical phone, WebGL and the paired intervention trial remain open. Next, check whether a player can distinguish a slow route from an understaffed kitchen without hints.
- After #64 moved assignment into WorkerScheduler, the integrated .NET suite passed all 50 groups and strict validation passed 64 items. The captures above predate that scheduling refactor.
- Review regression reproduced an apparent loss of planks and stone before completion. Held counts now include staged construction materials. The .NET suite passed cancellation across dawn and actual completion after the fix. Both integrated Mac orientations passed before this final accounting adjustment.

## Practical studies within 2.3 and 3.2–3.3

- [x] D. Test prerequisites, one queued follow-up, malformed checkpoints, shared cooking inputs, supper, forester limits, competing pickups and interrupted cart loads.
- [x] E. Expose all three techniques, their costs, workplace effects and a visible two-log cart. Update controls and player documentation.
- [x] F. Run simulation and packaged portrait and landscape proofs. Check the second chapter, cooking and cargo, then record evidence and remaining scope.
- [x] G. Keep the day report free of cooking controls. Verify the separate recipe, both access paths and untouched supplies before confirmation.

### Practical studies evidence · 20 December 2026

- `dotnet run --project Tests -c Release` passed 52 groups including prerequisite validation, follow-up after interruption, unavailable cooking inputs, packed supper, stored portions, planting limits, two mills competing for the last two logs and interrupted cart loads. The merged production catalog passed `python3 Tools/production.py --check` and all four `python3 -B Tools/test_production.py` tests.
- Packaged Unity 6000.3.31f1 Mac `-valleyProof` at 1280×720 and 390×844 exercised school, recipe, save and cart delivery scenes. See [skills](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PracticalStudies.png), [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PracticalPhone.png), [day report after research](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MealsAfterStudy.png), [recipe](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SmokeFish.png) and [loaded cart](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Handcart.png).
- The current routes use the same paths for small carts and porters. The nursery and smoking techniques use existing workplaces. The full buildings, coastal discovery, wheel-specific terrain restrictions and autonomous research remain open. No WebGL or physical phone test here. Next, compare player choices between the three branches without hints.

## Five workplaces · milestone three

- [x] H. Record all five choices, dependencies and the fuel comparison in [the plan](design.md#five-workplaces).
- [x] I. Test and deliver the paired unlock, catalog entries, staffed batches, conservation, interruptions, restore and hall parity.
- [x] J. Build distinct staged kiln and smithy models, locked cards, study and contextual controls. Verify in portrait and landscape and update the guide.

### Paired workshop evidence · 21 December 2026

- Decisions 11–12, 15–20, 24 and 27–29. All 53 groups in `dotnet run --project Tests -c Release` passed, including queued research, building both sites, competing for the last log, worker takeover, cancellation, demolition, delivery restoration and comparison with the hall. Generated production data matched and all four catalog tests passed.
- Unity 6000.3.31f1 packaged Mac `-valleyProof` passed at 1280×720 and 390×844, including rejection of a foreign checkpoint, a reload mid-smelt and delivery of the second iron. Reviewed [phone studies](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MetalPhone.png), [Build](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MetalBuild.png), [kiln](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CharcoalKiln.png), [smithy](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Blacksmith.png) and [phone order](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/IronOrder.png). WebGL and a physical phone remain untested.

## Four village trades
- [x] K. Test and implement Joinery, targeted furnishing and interruption recovery.
- [x] L. Test and implement staffed post priority, rack claims and hall delivery.
- [x] M. Test and implement furnished tavern visits with a supper reserve.
- [x] N. Test and implement designated woodland, birch, harvesting and regrowth.
- [x] O. Integrate research, catalog, staged models, controls and saved state. Check both player layouts, first harvest, guides and evidence.

### Four trades evidence · 21 December 2026

- Planning a515f81 preceded implementation fb5cbca. Integrated main f5bed86, keeping its turning and checkpoint changes. Decisions 11–12, 15–20, 22, 24 and 27. The earlier nursery concept is parked.
- All 55 groups in `dotnet run --project Tests -c Release` passed. TradeChecks covers interruption, target selection, protected planks, supper at arrival and three haulers competing for one storage slot. ForestChecks covers overlapping groves, recovery, both growth rates, timber and replanting. The catalog check and all four generator tests passed.
- Unity 6000.3.31f1 `ValleyBuild.Mac` and packaged `-valleyProof` passed at 1280×720 and 390×844, including harvest at four bearings, foreign checkpoint rejection, delivery restore, a shared meal and restored birch. Reviewed [research](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTrades.png), [Build](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TradeBuild.png), [carpenter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Carpenter.png), [post](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HaulingPost.png), [guests](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TavernGuests.png), [lodge](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Forester.png) and [planting](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GrovePlan.png).
- Chrome loader template checked with a local version placeholder at 390×844 and 844×390. Physical phone, manual mouse play, new WebGL export and long-run balance remain open. Next question is whether players prefer frequent birch harvests over the extra collection trip for fir. Broader logistics tasks remain active.

## Village economy roadmap · 1a

- [x] 1a.1 Share the next supper calculation with service. Check packed and mixed meals, carried bread, odd diners, shortfall and restore.
- [x] 1a.2 Open the overview from Village and link to Goods and the bread chain without disturbing personal controls.
- [x] 1a.3 Check both screen shapes, the clock boundary, simulation, strict validation and cumulative coverage. Record evidence and update the roadmap.

- `dotnet run --project Tests -c Release` passed (79 result lines). SeasonChecks verifies mixed stores, carried bread, packed service, next supper, a ninth diner and read-only restore.
- Unity 6000.3.31f1 Mac player passed `-valleyScenario supper` at 390×844 and 1280×720. The first run exposed a missing toolbar binding. Matched the UXML name and reran both. Compare [packed](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/PackedOverview.png), [two short](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ShortOverview.png) and [covered after restore](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ReadyOverview.png). The scenario invokes the map command directly. Physical touch and live browser play remain unverified.
- `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict` passed. Next measure real production and consumption for 1b. Inspection still assumes today’s diner count and excludes future harvests.

## Village economy roadmap · 1b

- [x] 1b.1 Retain and validate seven completed ledgers and a partial day. Test missing history, dawn, rollover and same-build recovery.
- [x] 1b.2 Record material and meal flows at source and use. Reconcile production, trade, gifts, deliveries, cancellation and other gains or losses.
- [x] 1b.3 Add the Trends report with daily selection, totals and return navigation. Check a surplus, deficit and incomplete day on desktop and phone layouts.
- [x] 1b.4 Run simulation, replay, player and strict coverage checks. Record evidence, release state and next milestone.

- On deae4c0 plus 1b, the full Release simulation passed. The added `--supper` reconciliation then passed for a week of automatic production. `--flows` checks two loaves crossing dawn, three diners consuming four portions, bounded history, restore, read-only inspection and damaged ledgers. Existing trading, private pack and bunk checks now assert movement categories.
- Unity Mac `-valleyScenario flows` passed at 390×844 and 1280×720. The first test incorrectly expected a midnight start. The actual opening is 09:00. After nine days the restored clock is still 09:00. With ovens suspended on day nine the village holds 36 portions despite losing eight that day. The first run preceded the new mining recipes.
- Integrated 43470a7. Refined zinc and gold now count as used after trade. The full Release suite passed again (83 output lines). Both `flows` and `supper` passed again on both layouts. Compare [phone](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FoodWeek.png) and [desktop](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/PlankWeek.png). The Unity scenario submits bound buttons. Physical touch and public Trends remain open.
- Village Lab `run`, `compare` and `replay` on opening.json with all three difficulties, seeds 7 and 17 and all four maps. Before the gold-tool correction, all 120 days matched 43470a7 except the expected save fingerprint (`dawn.state`). Replay matched all 24 cases including fingerprints. Merged 3045793 and repeated both layouts including `work-menu` for Runa.
- Review on [#144](https://github.com/mortenbroesby/beyond-the-hills/pull/144) found an extra quarry stone awarded after batch accounting. Include the gold pickaxe bonus in the same calculation as milling and sawing. Check both stones at completion and after pickup. See PR checks for the final head. Strict validation and cumulative coverage passed. Public verification remains pending. Next compare pending project demand with free stock before ordering a cottage (1c).

## Village economy roadmap · 1c

- [x] 1c.1 Derive site and village commitments with protected timber, dispatch, delivery, pause, recovery, cancellation and completion tests.
- [x] 1c.2 Show supply consequences before confirmation and open the project browser from Overview and preview. Preserve the plan on return and link to unfinished sites.
- [x] 1c.3 Verify the simulated outcomes, save and replay, both player layouts, strict validation and roadmap evidence. Keep public and owner acceptance separate.

- Full `dotnet run --project Tests -c Release` passed (84 result lines). The focused `--projects` checks follow an actual windmill delivery, a restored carrier, pause, cancellation and recovery. The camp only counts after founding. Multiple supplier orders share one safeguard per supplier type.
- Village Lab `run`, `compare` and `replay` on opening.json against the v170 simulation. All 40 days matched across four maps and two seeds on Hard, including dawn state fingerprints.
- Mac Unity 6000.3.31f1 `projects`, `flows` and `supper` passed at 390×844 and 1280×720. The earlier preview pass also checked `orientation`. With lessons off, the [rotated windmill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/MillCost.png) remains placeable during a shortfall. After save and restore, [one plank travels to the mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CottagePlan.png) and the [paused cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/PausedProject.png) stops competing. The scenario submits the bound controls, returns to the same plan and opens the mill. First production raised [empty stores](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FirstProduction.png) to 24 portions on day two.
- Strict OpenSpec validation (116/116), cumulative coverage and diff checks passed. The full phone proof rejected a foreign build checkpoint and restored the current one. See the PR for full-player results. Physical touch, public navigation and owner judgement remain separate. Next trace bread-chain delays in 2a.

## Village economy roadmap · 2a

- [x] 2a.1 Instrument the actual food dispatch paths once per workplace tick. Retain the current and previous days and validate same-build recovery.
- [x] 2a.2 Test distinct causes, named and automatic assignment, competing bakeries, output collection, dawn rollover, missing history and deterministic replay.
- [x] 2a.3 Reach the chain from Bread report. Inspect all three stages, navigate to the right workplace and return without changing priorities. Check both player layouts.
- [x] 2a.4 Compare Village Lab, check strict scope and simulation, record acceptance evidence and update the roadmap.

- Release simulation (`dotnet run --project Tests -c Release`) passed including `--shifts`, invalid history, appointment and automatic dispatch, competing ovens and save continuation. Village Lab replayed eight Hard openings (four maps, two seeds, five days). Against 1c, daily fields matched excluding state digests and revised oven categories. Baking time and all comparison metrics were unchanged. All five lab unit tests passed.
- Packaged Mac scenarios `chain`, `mayor` and `bread-route` passed at 390×844 and 1280×720. The same empty oven waited four seconds for flour then two for labour. A booked load only appeared at its destination. View site selected the second bakery without changing priority or delivery. After three dawns the [mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/YesterdayMill.png) spent 88 seconds short of grain and 42 milling. Haul first still fed eight versus four.
- Check the public WebGL route after publication. Physical touch and owner judgement remain open. Next connect the report to staffing or priority changes and compare the following day in 2b.

## Village economy roadmap · 2b.i

- [x] 2b.i.1 Keep two closed shifts with primary output. Test rollover, missing and partial records, invalid saves and replay.
- [x] 2b.i.2 Compare the same workplace across closed days in Village. Exercise a deliberate order and read-only navigation with mouse and phone layouts.
- [x] 2b.i.3 Check Village Lab outcomes, OpenSpec and simulation. Record captures, limitations and the remaining chains.

- Release simulation passed. Two copies of the same state had one free worker, one flour and two ovens. At 16 seconds the first oven had made two loaves by default. Work first on the second moved both loaves to that oven. No additional loaves appeared. Two closed shifts also retained partial coverage and zero output after restore.
- Mac scenarios `chain` and `orders` passed at 390×844 and 1280×720. [Bakery 2](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SecondOvenDays.png) made zero then two with 8/8 fed both days. That UI fixture also replenished flour and labour. Only the matched simulation isolates priority. After save and restore the [mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/MillDays.png) showed eight then ten flour across 251 and 288 observed seconds.
- Village Lab compared eight Hard five-day runs against 2a. All daily fields including oven ticks matched excluding state digests. Replay verified all eight cases and five lab unit tests passed. Public WebGL, physical touch, time to diagnose and owner playtest remain open. Next trace timber and stone, with fuel to follow.

## Village economy roadmap · 2b.ii

- [x] 2b.ii.1 Share workplace observation and history for timber, stone and fuel. Test deliveries, shortage, occupancy, limits, orders, output, restore and matched intervention.
- [x] 2b.ii.2 Link Projects to Supplies on desktop and phone, retain preview and exact workplace navigation. Recheck bread.
- [x] 2b.ii.3 Run replay and Village Lab comparisons, record captures and update guidance, roadmap and evidence.

- Release simulation passed including `--shifts`. With one rack log, no trees and 40 seconds, zero haulers gave zero planks and one gave two. Verified target, rack limit, pause, closed shifts, furnace order contention and interrupted batches. Charcoal production was recorded before it was available at the hall.
- Village Lab compared eight five-day Hard openings against 2b.i. All daily fields including oven ticks matched excluding state digests. Replay verified all eight cases. Five lab unit tests passed.
- Packaged Mac `supplies`, `projects` and `chain` passed at 390×844 and 1280×720. [Mill without logs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/MillWithoutLog.png) → Logs → View site → Crew + led to a [booked delivery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/MillHaul.png) and two planks. [Compare](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SawDays.png) showed two then zero after exhausting the rack. Preview rotation, destination and project page survived navigation.
- Verify public navigation after publication. Physical touch and time to diagnose with a human remain open. Next test welcome forecasts with the existing visitor and bed rules.
