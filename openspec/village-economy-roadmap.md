# A village worth expanding

A player should be able to say “We can feed eight tonight. To welcome two more before winter, I need a mill across the river and someone to bring the flour home.” Then they should be able to try that plan, watch the deliveries and see whether it worked.

**Progress · 7 of 7 stages have playable trials. 0 of 7 have owner acceptance.** [The Great Stave Hall shipped in v200](https://github.com/mortenbroesby/beyond-the-hills/pull/175). The [delivery log](#how-to-track-delivery) links each increment to its tests and public build. Checked tasks represent verified work within a stage. Keep the stage open until its pass condition is demonstrated in play.

**Current focus** is owner playtesting. [Try the first crossing](https://beyond-the-hills.vercel.app/?playtest=crossing) and compare the two recorded shifts. Is the choice worth the journey and scholar time? Compare with [opening the hall](https://beyond-the-hills.vercel.app/?playtest=hall), [winter](https://beyond-the-hills.vercel.app/?playtest=winter) and [family growth](https://beyond-the-hills.vercel.app/?playtest=family). Next, check whether players can identify a failing bread supply early in the [ordinary route](#owner-playtest-route). Keep defaults and the hall exterior open for owner review.

| Order | Question the player can answer | Depends on | Status |
| --- | --- | --- | --- |
| 1 · P0 | [Can we afford to grow?](#1-read-the-village) | Existing supper and inventory rules | In progress |
| 2 · P0 | [What is holding us back?](#2-find-and-fix-the-delay) | 1 | In progress |
| 3 · P0 | [Who will join us?](#3-grow-a-household) | 1–2 | In progress |
| 4 · P1 | [Are we ready for winter?](#4-prepare-for-winter) | 1–3 | In progress |
| 5 · P1 | [Why would people stay?](#5-make-life-better) | 3–4 | In progress |
| 6 · P1 | [Where should we settle next?](#6-choose-land-for-a-reason) | 2, 4–5 | In progress |
| 7 · P2 | [What can we build together?](#7-build-something-that-lasts) | 1–6 | In progress |

This is the delivery order for the owner-approved expansion work. The [existing economy proposal](changes/develop-village-economy/proposal.md), [living village tasks](changes/grow-living-village/tasks.md) and [engineering checks](engineering.md) retain their requirements and evidence. Their numbers are local to those documents. Start or extend OpenSpec for each increment before coding. Reuse existing mechanics and reconcile any changed design decisions in the [manual](../game-design.md). Keep roads decorative, the Nordic art direction and the distinction between planning as Village and acting as Runa.

## Owner playtest route

Start a fresh [Village game](https://beyond-the-hills.vercel.app/) with hints off. Try the first two checks on phone and desktop. Record the build, map, difficulty and day along with the first thing that was hard to understand. Check the detailed evidence below after making a prediction.

| Stage | What to try | What would change the design |
| --- | --- | --- |
| 1 | Before adding a cottage, predict who will eat tonight and how many planks will remain. Compare Overview, Trends and Projects with the next dawn. | A packed meal looks like recurring supply, or a load already on its way gets counted twice. |
| 2 | When an oven stops, time how long it takes to identify the cause. Change one thing and compare the next completed shift and diners fed. Repeat with a different cause. | The same intervention looks right for a missing delivery and a missing worker. |
| 3 | At the hall, use Meals and homes → Families to start the trial. Compare an eligible household with a waiting adult at the square. Predict beds, mouths and hands after dawn. | A child or visitor surprises you, or you cannot tell when help will arrive. |
| 4 | Choose the short first year in setup for a separate run. Enable Winter fires at the completed hall. Compare Readiness before and after protecting logs. | The forecast comes too late to respond, or standard seasons leave nothing to do. |
| 5 | Compare two fed neighbours in Suppers → Comfort. Change a meal or furnish a home and watch the next job. | The improvement is invisible or losing it makes basic production impossible. |
| 6 | Rotate a farm or mill and compare its door and output. Compare a distant seam with a close quarry before ordering a crossing. | The overlay promises faster deliveries when only the cutting step improves. |
| 7 | Bring far-bank notes to the school. Choose a craft, try a regional pickup and budget for the hall in Overview → Projects. Visit as Runa after opening. | A season passes with no useful preparation, or the reward fails to justify the effort. |

## What we measured

On [7af99fe](https://github.com/mortenbroesby/beyond-the-hills/commit/7af99fe), run [Village Lab](../Tools/VillageLab/README.md) with a copy of [opening.json](../Tools/VillageLab/opening.json) using difficulties Easy, Normal and Hard. Four maps × seeds 7 and 17 × three difficulties gave 24 five-day villages with the mayor enabled and no player input.

| Observation | Result | Design consequence |
| --- | --- | --- |
| Dawn after day one | All 24 had zero full suppers stored | Separate food on hand from future output |
| Day one | All 64 missed individual meals were on Hard | Explain the first supper before the deadline |
| Days two through five | No missed meals or departures | Test growth and new demands before raising difficulty |
| After days four and five | Every village had 8 neighbours, 8 beds, 5 full suppers and 40–41 planks | Give players a reason to invest the surplus |

This sample covers automated openings only. Repeat it with manual play, growth and a [full year](../Tools/VillageLab/winter.json) before deciding balance. The 32-resident stress scenario is separate from ordinary growth.

## 1. Read the village

- [x] **1a · Next supper.** One tap from Village shows how many diners can eat, what is missing, full suppers stored and a route to the food chain. Distinguish packed food, food en route and public stores. After 20:00 show the actual meal and the next one separately.
  - [x] **1a.i · Food options.** At a [short supper](../captures/Economy/RescueShort.png), [inspect the next bread step or guide Runa](../captures/Economy/RescueChoices.png). Seed 7 Hard fed 7 of 8 on Crown and all 8 elsewhere with repeated immediate casts. Check whether a player can find the action and understand the delivery deadline without instructions.
- [x] **1b · Daily flows.** Show seven completed days of production, consumption and net change for food and materials. Keep partial days and missing history explicit. Separate trade, gifts and losses. Reconcile transfers and odd portions against the real ledger.
- [x] **1c · Construction.** Compare free planks and stone with unfinished demand. Show what is delivered, in transit and still needed before confirming another order. Link shortages to the affected projects.
  - [x] **1c.i · [Cottage capacity](changes/preview-cottage-capacity/tasks.md).** Compare [four loaves short](../captures/Economy/HousingSite.png) with [covered](../captures/Economy/HousingReady.png). A confirmed order counts once until completion. Next, ask a player which household they would prepare for and what they would produce first.

**Pass** when a player with hints off can explain tonight’s shortfall, the recent trend and the cost of the next cottage from a phone or desktop. Include an example where a stocked village is running down and an empty store is recovering.

## 2. Find and fix the delay

- [x] **2a** Trace grain → flour → bread → supper. Distinguish worker time spent producing, waiting for inputs, waiting for labour, delivering and blocked by full storage. Separate intentional pauses and stock targets.
- [x] **2b** Select the actual worker, load or workplace. Let the player change priority or staffing explicitly and compare the next day. Extend the same explanation to timber, stone and fuel.

- [x] **2b.iii** [Follow the delay](changes/act-on-bread-delays/tasks.md). In two controlled trials, resuming the mill or prioritising the selected bakery fed [four diners](../captures/Economy/DelayFed.png) against zero when left alone. Check player identification time separately.
- [x] **2b.iv** [Follow one workplace](changes/identify-village-sites/tasks.md). After cancelling #2 and restoring, follow Bakery #4 from the chain to Orders and back through Buildings. Next, check whether a player can pick the right oven unaided.

**Pass** when two identical empty bakeries with different causes lead to different successful actions. Reproduce the [late delivery](../captures/SupperLate.png) and [on-time delivery](../captures/SupperRouted.png) with equal inputs. Measure diners fed, delays and time to identify the cause.

The closed-day comparison and supply routes are live. Winter firewood belongs to stage 4. Measure identification time with a player before accepting this stage.

## 3. Grow a household

- [x] **3a** Preview a guest’s effect on beds, meals, reserve and available labour before Welcome. Keep the square and personal invitation. A queued bed opens on delivery.
- [ ] **3b** Test household formation and children alongside newcomers. Give children a bed, food and time to grow before they provide labour. Review the arrival rules and pace with the owner before making them standard.
- [x] **3b.i** [Forecast household growth](changes/forecast-household-dawn/tasks.md). Compare [four loaves short](../captures/Economy/FamilyShortfall.png) with [one more diner](../captures/Economy/FamilyDawn.png). Next, check whether a player can predict when a child becomes a worker and distinguish a reserved invitation from an arrival.
- [x] **3b.ii** [Households from ordinary starts](changes/compare-family-growth/tasks.md). Compare four adult invitations with one child and three guests. The [named forecast](../captures/Economy/NextWorker.png) separates a new worker from a new diner. Check the pace with the owner before changing defaults.
- [x] **3b.iii** [Try a household](changes/try-household-growth/tasks.md). Compare an automatic birth with stopping growth in the [same prepared valley](../README.md#family-growth-trial). Regular game progress stays separate.
- [x] **3c** Grow an ordinary valley from 8 to 12, 16, 24 and 32. Each milestone offers a new opportunity tied to skills and supplies. Check roster, jobs, routes, save size, frame times and crowding against the [stress test](changes/profile-crowded-simulation/tasks.md).

- [x] **3c.i** [Bed goals and ordinary growth](changes/grow-square-households/tasks.md#village-economy-roadmap--3ci). Seed 7 reached 32 on day 26 manually with a second oven and day 29 with the mayor. Both recovered from a bakery stoppage. [Goal](../captures/Economy/BedGoal.png) · [Final eight](../captures/Economy/FullVillage.png)
- [x] **3c.ii** [Food before an invitation](changes/grow-square-households/tasks.md#3cii--food-before-an-invitation). Diagnose a [stalled welcome](../captures/Economy/StalledWelcome.png), open the bread chain and return. Compare rendered morning movement with the stress save. Normal reached 32 on day 26 manually and day 33 with Liv.
- [x] **3c.iii** [Arrivals at the hall](changes/steady-villager-motion/tasks.md#room-outside-the-hall--3ciii). Both Mac views counted 68 close pair observations over 120 frames, down from 653 in the same [morning scene](../captures/Economy/HallMorning.png). The group still gathers outside.
- [x] **3c.iv** [Compare study choices](changes/grow-square-households/tasks.md#four-choices-from-ordinary-starts). River Meadow Easy and Pine Steps Normal both grew to 32. The 18 branches included controls, default post and Hall first. The comparison covers seed 7. Further seeds and Hard growth remain balance work.

**Pass** when both manual and mayor-led villages can grow to 32 without a fixture, recover from a food shortage and survive a reload. Prove a full house prevents overbooking. Keep 48 and 64 as later scale trials.

## 4. Prepare for winter

- [x] **4a** [Opt-in heating trial](changes/heat-village-homes/tasks.md). In limited timber, three logs became six planks or three logs reserved for heat. Four furnished cottages halved demand. Normal mayor settlements on two maps supplied every fire. Keep default adoption open for pacing review.
- [x] **4b** [Readiness through spring](changes/forecast-winter-stores/tasks.md). Compare stored meals, winter fuel and shelter against remaining days. Future farm grain is an estimate. Village can investigate or plan construction. Runa can give bread or timber one at a time.
- [x] **4c.i** [Compare first years](changes/compare-first-year-pacing/tasks.md). Two maps × three difficulties × two schedules reached spring. Hard missed eight portions in week one under either schedule. All winters were fully supplied for these eight-person settlements.
- [x] **4c.iii** [Restore winter deliveries](changes/restore-winter-deliveries/tasks.md). From a shared autumn save with 16 villagers, restoring one hauler prevented seven or fourteen cold nights with no missed meals. Compare [near-term needs](../captures/Economy/AutumnMeals.png) with the full winter before [changing the crew](../captures/Economy/WinterCrew.png).
- [x] **4c.iv** [Warn before winter](changes/warn-before-winter/tasks.md). Compare the [four-log shortage](../captures/Economy/WinterWarning.png) with the [first two fires](../captures/Economy/FirstFires.png). One hauler prevented the first cold night while both villages fed eight.
- [ ] **4c.ii** Owner reviews pacing and severity. Keep 14 days per season as the default. Try a seven-day first year in setup, then check the next three suppers and the longer forecast under Readiness.

**Pass** when identical autumn saves yield measurably different winters after a clear intervention, including a recovery path and a gentle Easy experience.

## 5. Make life better

- [x] **5a** [Compare two suppers by diner and home](changes/reward-varied-suppers/tasks.md). In the matched sawmill test a first plank arrived in 159 ticks on bread, 155 with variety and 151 with variety plus smoked fish. Repeated bread restores the ordinary 15% benefit. [Player view](../captures/Economy/SupperTable.png).
- [x] **5b** [Hearth festival](changes/celebrate-hearth-festival/tasks.md) in the existing tavern. Comfort shows work savings from a furnished home and a shared loaf. [Runa can toast two guests](../captures/Economy/HearthFestival.png). In a controlled shortage eight stayed at dawn with a toast and seven without. Help cannot repeat until recovery. Owner assessment of clarity and timing remains open.

**Pass** when two equally fed villages can feel and perform differently, players can explain the difference and losing a luxury leaves a viable recovery path.

## 6. Choose land for a reason

- [x] **6a** During placement show relevant fertility, reachable trees, water power, deposits or shelter and distance to suppliers. Use the same calculations for previews and simulation. Preserve rotation and bridge clearance.
  - [x] **6a.i** [Compare timber plots](changes/compare-timber-plots/tasks.md). With equal trips a waterwheel delivered on tick 193 and a treadle on 213. A closer treadle delivered on 135. [Turn the door](../captures/Economy/ShortHaul.png) to compare supply distance. Tree advice uses mature targets and river access. Distances are grid estimates.
  - [x] **6a.ii** [Compare food plots](changes/compare-food-plots/tasks.md). Door rotation changed the same farm from zero to two fertile beds. Wheat reached care at 96 instead of 119 ticks, yet first delivery took 565 instead of 500 with the longer walk. Farm, windmill and bakery show nearby open links. [River preview](../captures/Economy/RiverBeds.png).
  - [x] **6a.iii** [Stone and shelter](changes/reward-stone-and-shelter/tasks.md). Highland and far bank seams each grant eight bonus stones across all quarries. Four sheltered homes needed one log per winter supper versus two for exposed homes. [Placement](../captures/Economy/HallShelter.png).
- [ ] **6b** Compare a nearby modest site with a productive distant one. Test inland, river, coast and high ground on the four maps. Make crossing the river unlock a worthwhile opportunity.
  - [x] **6b.i** [Protect doors](changes/keep-crown-openings-responsive/tasks.md). Two Normal seeds per map reached eight beds and fed everyone for 56 days. Both Hard seeds per map missed the opening supper. [Rotate to keep access](../captures/Economy/OpenPassage.png).
  - [x] **6b.ii** [Matched crews](changes/compare-quarry-deliveries/tasks.md) across four maps. The Pine ridge beat inland rock early. Each fresh crossing delivered twice the spent seam on that route. [Preview](../captures/Economy/QuarryWalk.png).
  - [x] **6b.iii.a** [Bridge forecasts](changes/preview-bridge-savings/tasks.md). In Meadow the [second crossing](../captures/Economy/BridgeSaving.png) shortened a 37.3s walk to 16.3s at 1×. The same worker delivered six stones instead of two over 72s.
  - [x] **6b.iii.c** [Plan an expedition](changes/plan-first-river-trip/tasks.md). Compare the first bridge for a chosen lead. Eight prepared hall trips across four maps matched the forecast. On Meadow, 22.1s versus 43.4s at 1× for the same find.
  - [x] **6b.iii.d** [Follow the river reward](changes/guide-river-ambition/tasks.md). Compare staying home with both crafts. After paying for footings, Stonecutters restored 16 stone 29–35 seconds earlier and Millwrights restored six planks 1–3 seconds earlier. The [hall](../captures/Economy/RiverGoal.png) and Offers lead to discovery, remaining study and a choice.
  - [x] **6b.iii.e** [Crossing to study](changes/connect-crossing-to-study/tasks.md). Follow a [selected destination](../captures/Economy/AtlasBuilding.png) from a bridge order to [returned notes](../captures/Economy/AtlasNotes.png) and compare [two working sites](../captures/Economy/CrossingShifts.png) before choosing.
  - [ ] **6b.iii.b** Test the first crossing with the owner. A discovery now opens a village-wide craft after study. None of the distant quarries beat nearby rock on throughput alone. A distinctive material and larger carts remain alternatives.

**Pass** when a player can predict and verify a trade-off in delivered output with equal staffing, and every map has a viable start.

## 7. Build something that lasts

- [ ] **7a** Use the staffed House of Learning and discoveries to unlock a choice between regional specialisations. Show costs, alternatives and actual effects before committing.
  - [x] **7a.i** [River crafts](changes/study-river-crafts/tasks.md) reached a [choice](../captures/Economy/RiverChoice.png) on day six on four Normal maps. A selected workshop delivered on tick 77 versus 117 in the matched trial.
  - [x] **7a.iii** [Compare workshop time](changes/compare-river-craft-shifts/tasks.md). In matched minutes the chosen craft increased stone delivered from 10 to 16 or planks from 16 to 24. Without logs both mills delivered zero. Check the [shortage](../captures/Economy/CraftWait.png) before choosing.
  - [ ] **7a.ii** Owner tries the two branches. Check whether a shorter production step is worth the journey, the scholar and the wait until dawn to switch.
- [ ] **7b** Turn surplus into regional trade with finite offers, protected household reserves and explicit commitments. Verify cancellations, shortages and interrupted deliveries.
  - [x] **7b.i** [Regional offers](changes/trade-regional-surplus/tasks.md) reached a first exchange on day six in four Normal openings. Check the [spare stock](../captures/Economy/RegionalOffers.png), [delay](../captures/Economy/RegionalWait.png) and [receipt](../captures/Economy/RegionalReceipt.png).
  - [x] **7b.iii** [Compare offers against a hall stage](changes/connect-trade-to-hall/tasks.md). In matched villages, only the one that collected the last stone could pay for footings. The player chose when to spend.
  - [ ] **7b.ii** Check in owner play whether one exchange a day at two for one makes a second industry worth pursuing.
- [ ] **7c** Build one major civic project in visible stages. Start with a Great Stave Hall or Valley Harbour for owner review. Require multiple industries and seasons, a useful lasting benefit and an event Runa can experience. Keep playing after completion.
  - [x] **7c.i** [Great Stave Hall trial](changes/raise-stave-hall/tasks.md). Seed 7 on four Normal maps completed footings, frame and opening across three seasons, baked the biscuits and continued through day 31. See the [plan](../captures/Economy/StavePlan.png) and [opening bell](../captures/Economy/StaveBell.png).
  - [x] **7c.iii** [Diagnose low targets](changes/diagnose-hall-targets/tasks.md). Compare four maps with two crafts and two policies each. When a [quarry stops at eight](../captures/Economy/HallLimit.png) the player can [inspect its orders](../captures/Economy/HallQuarry.png) and decide whether to restart it.
  - [x] **7c.iv** [Compare opening routes](changes/compare-hall-opening/tasks.md). Try [one missing stone](../captures/Economy/OpeningChoice.png) via quarry orders or a regional pickup. Both require separate payment. The local route keeps two more planks.
  - [ ] **7c.ii** Owner reviews the choice of hall or harbour, the wait between stages and the benefit. The trial shows progress on the board and in the inspector. Review exterior changes before modelling them.

**Pass** when a player can choose a regional ambition, build its supply network, finish it through ordinary play and explain what changed. Additional monuments and larger population caps follow evidence from the first project.

## How to track delivery

For each increment, link its OpenSpec tasks, merged PR, verified main commit, public version and player evidence below. Keep “merged”, “live” and “accepted” separate. Record a blocker and the next action if an outcome fails. Update the table and the count together when a stage passes.

| Increment | OpenSpec | Main | Live | Acceptance and next action |
| --- | --- | --- | --- | --- |
| 1a | [Next supper](changes/develop-village-economy/tasks.md#village-economy-roadmap--1a) | [#136](https://github.com/mortenbroesby/beyond-the-hills/pull/136) · 3c33f94 | v170 | Easy packed 8/8 on desktop, Hard covered 0/8 on phone. Both reached Bread report and Goods. |
| 1a.i | [Food options](changes/guide-first-supper/tasks.md) | [#177](https://github.com/mortenbroesby/beyond-the-hills/pull/177) · ac7004f | [v202](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50957651522) | Public desktop and simulated phone through one catch, home and 1 of 8 covered. |
| 1b | [Daily flows](changes/develop-village-economy/tasks.md#village-economy-roadmap--1b) | [#144](https://github.com/mortenbroesby/beyond-the-hills/pull/144) · 180738f | [v170](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50844501168) | Live Chrome at 1280×720 and 390×844 simulated touch reached Trends, planks and back. [Four suppers left](../captures/Economy/WeekEntry.png) despite [losing eight portions yesterday](../captures/Economy/FoodWeek.png) in the Mac scenario. |
| 1c | [Construction](changes/develop-village-economy/tasks.md#village-economy-roadmap--1c) | [#146](https://github.com/mortenbroesby/beyond-the-hills/pull/146) · 6f314eb | v179 | [Cottage plan](../captures/Economy/CottagePlan.png) accounts for timber and mill deliveries. [Empty stores recovering](../captures/Economy/FirstProduction.png) reached 24 portions before supper. Chrome passed both layouts on the v171 artifact. Live woodcutter preview counted one plank and returned to the unconfirmed plan.
| 1c.i | [Cottage budget](changes/preview-cottage-capacity/tasks.md) | [#181](https://github.com/mortenbroesby/beyond-the-hills/pull/181) · 834c072 | [v206](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50973670042) | Public desktop and simulated phone confirmed the first cottage left six beds and eight loaves short before and after viewing Projects. |
| 2a | [Bread chain](changes/develop-village-economy/tasks.md#village-economy-roadmap--2a) | [#152](https://github.com/mortenbroesby/beyond-the-hills/pull/152) · caf0aff | v179 | Compare [no flour](../captures/Economy/FlourWait.png), [no worker](../captures/Economy/LabourWait.png) and [incoming flour](../captures/Economy/IncomingFlour.png). Live Farm → Compare → Details → Bread report passed. |
| 2b.i | [Closed days](changes/develop-village-economy/tasks.md#village-economy-roadmap--2bi) | [#154](https://github.com/mortenbroesby/beyond-the-hills/pull/154) · 9b87306 | [v179](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50863766879) | [Second oven](../captures/Economy/SecondOvenDays.png) and [mill](../captures/Economy/MillDays.png). Matched priority test shifted two loaves between bakeries without increasing total output. |
| 2b.ii | [Construction and fuel](changes/develop-village-economy/tasks.md#village-economy-roadmap--2bii) | [#155](https://github.com/mortenbroesby/beyond-the-hills/pull/155) · 2b91b2b | [v180](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50870152601) | [One rack log and no crew](../captures/Economy/MillWithoutLog.png) produced no planks in 40 seconds. One hauler produced two from the same start. Both live layouts returned to the unconfirmed plan. |
| 2b.iii | [Follow the delay](changes/act-on-bread-delays/tasks.md) | [#178](https://github.com/mortenbroesby/beyond-the-hills/pull/178) · 5f3c19f | [v203](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50961536872) | Public desktop and simulated phone paused Liv’s bakery, reviewed and resumed it. Mac oven staffing and supply cases both fed four. |
| 2b.iv | [Follow one workplace](changes/identify-village-sites/tasks.md) | [#179](https://github.com/mortenbroesby/beyond-the-hills/pull/179) · de34841 | [v204](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50965657535) | Public desktop and simulated phone followed Bakery #7 through a pause, review, restart and Orders. |
| 3a | [Welcome forecast](changes/welcome-at-square/tasks.md#village-economy-roadmap--3a) | [#156](https://github.com/mortenbroesby/beyond-the-hills/pull/156) · 7e3b333 | [v181](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50872351238) | [Four loaves](../captures/Economy/ShortWelcome.png) left one short. [Five](../captures/Economy/GuestPreview.png) fed nine on restore. Live desktop and simulated phone opened the forecast from the hall, saw packed supper and returned. |
| 3b | [Family trial](changes/welcome-at-square/tasks.md#village-economy-roadmap--3b) | [#157](https://github.com/mortenbroesby/beyond-the-hills/pull/157) · 872cf20 | [v182](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50874884500) | Owner chose automatic growth with secure food and beds. [Tor at home](../captures/Economy/FamilyCottage.png) became [a worker](../captures/Economy/NewAdult.png) after four fed nights. Review the two-dawn threshold and pace before enabling by default. |
| 3b.i | [Family forecast](changes/forecast-household-dawn/tasks.md) | [#180](https://github.com/mortenbroesby/beyond-the-hills/pull/180) · e0b89a8 | [v205](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50970229238) | Public desktop and simulated phone enabled and stopped the trial. Prepared tests followed arrivals and maturity. |
| 3b.ii | [Household comparison](changes/compare-family-growth/tasks.md) | [#185](https://github.com/mortenbroesby/beyond-the-hills/pull/185) · 8541a4f | [v210](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50988209142) | Public desktop and simulated phone enabled and stopped the trial. Mac player verified Tor grew up as forecast. |
| 3b.iii | [Household playtest](changes/try-household-growth/tasks.md) | [#189](https://github.com/mortenbroesby/beyond-the-hills/pull/189) · 072570b | [v214](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/51003167246) | Public desktop and simulated phone saw Erik join at dawn. Gunnar waited and the adult count stayed at eight. |
| 3c.i | [Bed goals](changes/grow-square-households/tasks.md#ordinary-square-comparison) | [#158](https://github.com/mortenbroesby/beyond-the-hills/pull/158) · f2e545e | [First export failed](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50880141773/attempts/1) | Both ordinary routes reached 32 and recovered a missed supper. Included in v184. |
| 3c.ii | [Food gaps](changes/grow-square-households/tasks.md#3cii--food-before-an-invitation) | [#159](https://github.com/mortenbroesby/beyond-the-hills/pull/159) · 60262a9 | [v184](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50882873189) | Desktop mouse and simulated phone touch reached the bread chain, returned to the same 32 goal and cleared it. |
| 3c.iii | [Room at the hall](changes/steady-villager-motion/tasks.md#room-outside-the-hall--3ciii) | [#160](https://github.com/mortenbroesby/beyond-the-hills/pull/160) · 4d5ba75 | [v185](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50887207925) | Verified both browser layouts. Day 29 crowding checked in the Mac player. |
| 3c.iv | [School choices](changes/grow-square-households/tasks.md#four-choices-from-ordinary-starts) | [#161](https://github.com/mortenbroesby/beyond-the-hills/pull/161) · 0de6c62 | v187 | Initial export failed. All four goals checked in the following release. |
| 4a | [Household heat](changes/heat-village-homes/tasks.md) | [#162](https://github.com/mortenbroesby/beyond-the-hills/pull/162) · fa2ff32 | [v187](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50894597863) | Browser toggles passed on desktop and on a simulated phone repeat. Mac winter recovery checked. |
| 4b | [Readiness](changes/forecast-winter-stores/tasks.md) | [#163](https://github.com/mortenbroesby/beyond-the-hills/pull/163) · ece5742 | [v188](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50899065969) | Both roles in both browser layouts. Last-night donation and restore checked in Mac player. |
| 4c.i | [First year](changes/compare-first-year-pacing/tasks.md) | [#164](https://github.com/mortenbroesby/beyond-the-hills/pull/164) · eba3d73 | [v189](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50903810517) | Desktop and simulated phone covered both schedules and the three-meal forecast. |
| 4c.iii | [Winter deliveries](changes/restore-winter-deliveries/tasks.md) | [#186](https://github.com/mortenbroesby/beyond-the-hills/pull/186) · 1fe8e70 | [v211](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50991340938) | Public desktop and simulated phone compared both opening calendars. Mac player restored deliveries and filled the reserve. |
| 4c.iv | [Winter shortage](changes/warn-before-winter/tasks.md) | [#190](https://github.com/mortenbroesby/beyond-the-hills/pull/190) · 2ce96b4 | [v215](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/51006919818) | Public desktop and simulated phone saw a four-log gap clear after delivery. Both fed eight. |
| 5a | [Two suppers](changes/reward-varied-suppers/tasks.md) | [#165](https://github.com/mortenbroesby/beyond-the-hills/pull/165) · 094a58d | [v190](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50908552554) | Live clock before and after packed supper in both roles. Local Mac verified mixed meals. |
| 5b | [Hearth festival](changes/celebrate-hearth-festival/tasks.md) | [#166](https://github.com/mortenbroesby/beyond-the-hills/pull/166) · 72fcad9 | [v191](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50913729562) | Both live layouts and roles opened Comfort. Attendance and toast verified in Mac. |
| 6a.i | [Timber plots](changes/compare-timber-plots/tasks.md) | [#167](https://github.com/mortenbroesby/beyond-the-hills/pull/167) · 76045b1 | [First export failed](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50918362908/attempts/1) | Verified with v193 on desktop and simulated phone including power, no logs and bridge clearance. |
| 6a.ii | [Food plots](changes/compare-food-plots/tasks.md) | [#168](https://github.com/mortenbroesby/beyond-the-hills/pull/168) · 24aa9ed | [v193](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50921087550) | Both live layouts showed all three fertility counts on rotation, cancellation and Runa handoff. |
| 6a.iii | [Stone and shelter](changes/reward-stone-and-shelter/tasks.md) | [#169](https://github.com/mortenbroesby/beyond-the-hills/pull/169) · 30bede3 | [First export failed](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50925369693/attempts/1) | Both previews verified on v195. |
| 6b.i | [Door access](changes/keep-crown-openings-responsive/tasks.md) | [#170](https://github.com/mortenbroesby/beyond-the-hills/pull/170) · 1516729 | [v195](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50931655245) | Occupied homes and rotation on both Mac layouts. Public build and role smoke checks on both web layouts. |
| 6b.ii | [Quarry walks](changes/compare-quarry-deliveries/tasks.md) | [#171](https://github.com/mortenbroesby/beyond-the-hills/pull/171) · 31e9308 | [v196](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50936096538) | Rotation changed the same Crown trip from 7 to 9.7 seconds on desktop and simulated phone. |
| 6b.iii.a | [Bridge previews](changes/preview-bridge-savings/tasks.md) | [#172](https://github.com/mortenbroesby/beyond-the-hills/pull/172) · 22f129d | [v197](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50940169286) | No saving, cancellation and Runa on both public layouts. Shortcut and recovery in Mac player. |
| 6b.iii.c | [First expedition](changes/plan-first-river-trip/tasks.md) | [#182](https://github.com/mortenbroesby/beyond-the-hills/pull/182) · 748c81a | [v207](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50977272015) | Public desktop and simulated phone compared a 23.3s walk while saving for a plank, then returned to Singing trees. |
| 6b.iii.d | [River ambition](changes/guide-river-ambition/tasks.md) | [#187](https://github.com/mortenbroesby/beyond-the-hills/pull/187) · 6d2e7f4 | [v212](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50995401262) | Public desktop and simulated phone found the far bank lead from the hall. Mac player completed all three studies and selected a craft. |
| 7a.i | [River crafts](changes/study-river-crafts/tasks.md) | [#173](https://github.com/mortenbroesby/beyond-the-hills/pull/173) · 2ae801f | [v198](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50944507633) | Public desktop and simulated phone through Trades to the map. Mac choice, study, restore and role change. |
| 7a.iii | [Craft comparison](changes/compare-river-craft-shifts/tasks.md) | [#183](https://github.com/mortenbroesby/beyond-the-hills/pull/183) · 56f1690 | [v208](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50980874976) | Public desktop and simulated phone compared Liv’s workshops today and yesterday and inspected Millwrights without adopting it. |
| 7b.i | [Regional offers](changes/trade-regional-surplus/tasks.md) | [#174](https://github.com/mortenbroesby/beyond-the-hills/pull/174) · fd1ac4d | [v199](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50948233962) | Public Offers on desktop and simulated phone. Mac shortages, withdrawal, restore and delivery. |
| 7b.iii | [Hall offers](changes/connect-trade-to-hall/tasks.md) | [#184](https://github.com/mortenbroesby/beyond-the-hills/pull/184) · 99b5507 | [v209](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50984658876) | Public desktop and simulated phone opened locked offers and returned. Mac player collected the last stone and paid separately. |
| 7c.i | [Great Stave Hall](changes/raise-stave-hall/tasks.md) | [#175](https://github.com/mortenbroesby/beyond-the-hills/pull/175) · d8df02a | [v200](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50951835571) | Public desktop and simulated phone through Projects to the locked plan. Mac stages, restore and bell. Four Normal simulations continued to day 31. |
| 7c.iii | [Hall orders](changes/diagnose-hall-targets/tasks.md) | [#188](https://github.com/mortenbroesby/beyond-the-hills/pull/188) · 06d4022 | [v213](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50999411886) | Public desktop and simulated phone checked hall navigation. Mac player restored a saved quarry order and paid separately. |
| 7c.iv | [Hall opening choices](changes/compare-hall-opening/tasks.md) | [#191](https://github.com/mortenbroesby/beyond-the-hills/pull/191) · 4fc8c08 | [v216](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/51010712409) | Public desktop and simulated phone traded and paid separately. Mac also resumed quarry orders and rang the bell. |

Use strict OpenSpec and cumulative coverage checks, deterministic simulation, same-build restore and different-build rejection. For player changes compare mouse and phone portrait, both roles and hints off. Record physical-device gaps. For balance changes run matched seeds, keep a control, check missed meals and departures separately and record effects on later seasons. Ask for owner judgement on substantial visual changes and pivotal tuning after showing a playable example.
