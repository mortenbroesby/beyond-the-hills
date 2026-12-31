# A day in River Meadow

**Accepted 31 December 2026.** [Epic #528](https://github.com/mortenbroesby/beyond-the-hills/issues/528) gives eight people a day worth watching and a future the player can influence from both roles. See the [17 stories](#story-evidence) and [final player checks](#integrated-replay). [Design authority](../../../../game-design.md) · [Earlier valley work](../../../../valley-epic.md) · [Visual gates](../../../../art-direction.md)

Work top to bottom. Parallel work may reuse an earlier delivery after replaying its checks on main. Each story needs a committed OpenSpec design and observable scenarios before implementation. Record the PR, replay steps, evidence and limitations under the story. Check a milestone only after all its stories pass on remote main. A test fixture alone cannot close a player story.

**Reading the replay times.** The recordings from #622 through #684 used a 5/6 clock. For a new run, convert calendar ticks to 1× seconds with the [player build’s clock](../../../../Assets/Simulation/SimulationClock.cs) using `ticks / (20 × ClockRate)`. Use `NormalSeconds` for rounded countdowns. The [opening routes](../../../../captures/FirstHalfHour/README.md#timing-and-limits) separate automated elapsed time from calendar time. Measure ordinary play at 1× separately.

## M1 · A builder remembers a teacher (08, 12, 19)

- [x] 1.1 As a planner I can pair a beginner with a skilled worker to train faster.
  - [x] 1.1.1 Compare solo, shared, interrupted, travelling and unrelated workers. Check both crew orders, capped learning and no cascading lessons.
  - [x] 1.1.2 Award practice on completion and verify the trained worker's next job is faster without changing the present bill.
- [x] 1.2 As Runa I can recognise that relationship after the work ends.
  - [x] 1.2.1 Preserve the first teacher through another job and restore. Reject impossible memories.
  - [x] 1.2.2 Hear the teacher named and see the pair choose a walk. Confirm stronger friendships still win.
  - [x] 1.2.3 Replay Builders → Details → greeting → walk in the player. Compare a solo control.

## M2 · Eight lives from dawn to night (08, 13, 18, 28, 30)

- [x] 2.1 As a neighbour I recognise different personalities.
  - [x] 2.1.1 Give eight residents distinct preferences and achievable ambitions tied to real work, hobbies and households.
  - [x] 2.1.2 Fulfil and interrupt one ambition. Recall the actual event after a change of job and a reload.
- [x] 2.2 As an observer I can follow a household through a whole day.
  - [x] 2.2.1 Trace waking, work, breaks, children playing, supper, an inn visit with friends and returning home.
  - [x] 2.2.2 Compare a busy shift, rain and an idle day. Preserve essential deliveries and leave time for leisure.
- [x] 2.3 As a planner I can watch a family settle.
  - [x] 2.3.1 Complete a cottage, observe move-in and personal touches, then verify private possessions and relationships after restore.

## M3 · Work I can read from the world (02, 12, 17, 20, 24, 27)

- [x] 3.1 As a spectator I can follow dinner without opening a panel.
  - [x] 3.1.1 Show binding wheat, loading a cart, unloading, grinding, kneading, baking, displaying loaves and collecting supper with matching motion and sound.
  - [x] 3.1.2 Pause before each handoff. Reconcile every physical load with storage, in-transit goods and actual diners.
  - [x] 3.1.3 Audit every other workplace for distinguishable waiting, active, finished and blocked states. Close gaps with tools, cargo and sound.
- [x] 3.2 As a player I can solve a stalled delivery from the map.
  - [x] 3.2.1 Select a worker, cargo, idle bakery and unfinished site to trace cause, source, destination and missing quantities. Preserve Back and delegation.
  - [x] 3.2.2 Preview a shortcut against the actual trip, confirm it and measure the next comparable delivery. Cancel without spending.
  - [x] 3.2.3 Replay both roles with hints off on phone and desktop. Apply game-ui-review and verify safe movement.

## M4 · A recognisable Nordic valley (11, 21, 22, 26, 28)

- [x] 4.1 As an explorer I recognise distinct places in every season.
  - [x] 4.1.1 Capture current meadow, forest, crossing and street at close and village scales. Present matched trials and obtain owner direction before substantial rendering changes.
  - [x] 4.1.2 Integrate approved ground transitions, worn trails, varied woodland, clearings, shallows, rocks, foam and currents. Replay the existing crossing.
- [x] 4.2 As a resident I recognise my street after dark.
  - [x] 4.2.1 Vary yards, fences, laundry, firewood and active workshop clutter around real entrances without obstructing paths.
  - [x] 4.2.2 Compare dawn mist, rain, evening windows, shutters, lanterns and seasonal vegetation across four bearings and intermediate rotation. Check motion settings and frame cost.

## M5 · Runa changes the village and the village helps Runa (03, 05, 14–17, 25)

- [x] 5.1 As Runa I can establish lasting routes by helping people.
  - [x] 5.1.1 Extend the repaired mill agreement to voluntary recurring grain and flour trips. Test shortages, cancellation and ownership in both directions.
  - [x] 5.1.2 Befriend a smith, teach a local apprentice, introduce a discovered crop and welcome a family helped on the trail. Verify lasting changes after handoff.
  - [x] 5.1.3 Restore a harbour and open a pass. Demonstrate fishing and trade traffic. Return with village-made equipment, lodging, transport and a companion.
- [x] 5.2 As an explorer I can leave a discovery alone or change its future.
  - [x] 5.2.1 Author monastery, fishing community, ruined bridge, medicinal woodland, winter village and seasonal stone circle with clues and distinct rewards.
  - [x] 5.2.2 Support inspection and at least two meaningful outcomes per place. Revisit after a season and prevent duplicate rewards.

## M6 · A winter worth planning for (16–20, 22–24)

- [x] 6.1 As mayor I can compare competing uses of timber.
  - [x] 6.1.1 Offer homes, sawmill expansion, bridge, winter fuel and a merchant bid against one finite stock. Forecast effects before confirmation.
  - [x] 6.1.2 Play two different winters from identical stock. Check seasonal demand, missed meals, heating, prices and recovery without double spending.
- [x] 6.2 As a planner I can resolve a bottleneck several ways.
  - [x] 6.2.1 Compare carts, congestion, skilled labour and road investment on matched routes.
  - [x] 6.2.2 Power a sawmill, follow released labour to another job and interrupt the grid. Check stock conservation and safe manual recovery.

## M7 · A civilisation with a history (07–09, 13, 15, 25)

- [x] 7.1 As a founder I can recognise five different futures for one seed.
  - [x] 7.1.1 Grow fishing, farming, forestry, trading and industrial districts through real choices. Verify distinct exports, architecture and public gatherings.
  - [x] 7.1.2 Trace an imported building tradition from newcomer through apprentice to a later workshop.
- [x] 7.2 As a neighbour I can follow generations.
  - [x] 7.2.1 Show ageing, children entering trades, retirement and succession. Preserve memories, beds, ownership and food counts through each transition.
  - [x] 7.2.2 Visit a neighbouring settlement, negotiate a peaceful exchange and observe migration and regional specialisation while away. Return to reconciled stocks.

## M8 · One unscripted day and a lasting world (01, 27–30)

- [x] 8.1 As a newcomer I can discover the connections myself.
  - [x] 8.1.1 From both ordinary starts reach a lasting production change within a timed half-hour trial with optional guidance. Also ignore the story and continue peacefully.
  - [x] 8.1.2 Follow eight residents from morning harvest through a repair, merchant visit, road improvement, move-in, shared evening and quiet night. Repeat without intervening and explain the differences.
- [x] 8.2 As a returning player I can trust the whole settlement.
  - [x] 8.2.1 Replay a week, winter and a succession. Check same-build resume and foreign-build rejection, eight and 32 residents, desktop and phone portrait and landscape, Mac and web.
  - [x] 8.2.2 Review player evidence, open limitations, required owner decisions, CI and remote main for every story. Sync accepted specs and roadmap.

## Definition of done

- [x] M1 accepted
- [x] M2 accepted
- [x] M3 accepted
- [x] M4 accepted
- [x] M5 accepted
- [x] M6 accepted
- [x] M7 accepted
- [x] M8 accepted
- [x] Entire epic implemented, integrated, verified and accepted. No deferred story counts as complete.

## M1 verification log

The original code failed the new two-point assertion in SettlementPolicyChecks. On .NET 8, BuilderChecks completed the same cottage with one and two appointed builders and recovered 1/3 and 2/3 respectively. SettlementPolicyChecks checked the first teacher, capped 90/100 work time, ordering, travelling carriers and unrelated crews. CheckpointChecks and NeighbourWalkChecks exercised recovery, invalid memory, conversation and the companion tie. Replay with `dotnet run --project Tests -c Release`. [Player steps](../../../../README.md#crews-and-storage).

### Player replay for 1.2.3

Unity 6000.3.31f1, ValleyBuild.ProofMac, on the gameplay from #527. Append `-valleyScenario teacher -screen-width 390 -screen-height 844 -screen-fullscreen 0` to the [Mac proof command](../../../../README.md#build-and-check). Repeat at 844×390 and 1280×720. All three printed `VALLEY SCENARIO PASS teacher`.

Seed 9 on Easy starts with Erik trained, the yard cleared, hauling off and extra food and planks so supper and the timber reserve do not block the comparison. The script places a cottage, selects the site and uses Builders to assign Marta. Compare [alone at 1/3](../../../../captures/Teacher/Alone.png) with [2/3 beside Erik](../../../../captures/Teacher/Taught.png) in Details. After clearing both appointments, switching to Runa and restoring a checkpoint, the script opens Marta's book and submits Say hello on three days. [Marta names Erik](../../../../captures/Teacher/Lesson.png). Suggest a walk [sends them to their cottage](../../../../captures/Teacher/TeacherWalk.png).

These are player controls exercised by script, with direct selection of the site, worker and book. The two founders are each other's only available companion. NeighbourWalkChecks separately exercises competing choices. Discoverability by a newcomer and physical devices remain M8 checks. Next, which personal ambitions can a neighbour pursue during ordinary work and breaks?

### Verification order for 2.1

1. Compare eight distinct wishes and the seeded roster. Exercise real matching and unrelated completions, interrupted and repeated visits, household priority and preserved first memories.
2. Reject invalid memories and recover valid ones across a change of profession.
3. Inspect the book before and after the experience in the packaged player. Check dock, joystick, portrait, short landscape, desktop and Back.

**2.1 evidence.** The new woodland regression initially failed after the walk and reload. The focused .NET 8 NeighbourWalkChecks now exercises eight wishes, all roster prompts, interruption before the meeting threshold, changing jobs, repeat visits, wrong products, active construction and malformed memories. These are simulation fixtures. They put the relevant people directly on the job to test completion.

Use [ProofMac](../../../../README.md#build-and-check) with `-valleyScenario wish` on Unity 6000.3.31f1. The script starts two founders on seed 9 with the yard cleared and supplies in stock, places a woodcutter, switches to Runa, opens the book directly, tries Back, greets Marta and suggests the walk. It appoints her as a builder, saves, restores and advances between greetings. Compare [the wish](../../../../captures/Wishes/Wish.png), [day one marked complete](../../../../captures/Wishes/Fulfilled.png) and [the third greeting](../../../../captures/Wishes/Recalled.png). The later hall conversation changes the latest meeting without losing the woodland memory.

The wish and dock scenarios passed at 390×844, 844×390 and 1280×720. The centred book contains the wish, proximity hint and actions. Back exits without speaking. Dock starts on the trail and repeats after founding. SoloRest, SoloDrag, SoloRelease and their Founded counterparts show the base fixed beside the bottom controls on phone layouts as the thumb moves and returns. Desktop uses the action bar without the mobile stick. Teacher passed again at 390×844. These are scripted Mac windows. Physical touch, newcomer discovery and web acceptance remain in M8.

Next question for 2.2 — how does the same household spend a busy or rainy day, and can the player follow everyone home?

### Verification order for 2.2

1. Replay a clear and rainy afternoon, an unavailable friend, equal ties, closed windows and a mid-trip restore. Preserve existing free-time and guest-seat checks.
2. Follow one household in the packaged Mac player. Check day progression, supplies, membership, physical positions and the night shift.
3. Compare busy and idle controls, record limitations, run the full simulation and verify the current PR head on main.

4. Verify the public companion line in transit and after arrival, including sites without a workplace index. Check phone portrait, landscape, desktop and movement controls. Check the home label and framing at night.

Run `dotnet run --project Tests -c Release`. The suite passed. In VillageScenarioChecks, the long rainy break reached the inn and the half-hour break stayed at the bonfire. With Viggo carrying a plank, Olav and Hedda went out and the plank reached stock exactly once. With one free neighbour, a late friend joined on the same deadline. Equal ties retained the rotation. The restored outing registered one new meeting and ended at 18:00.

Run ProofMac on Unity 6000.3.31f1 with `-valleyScenario household-day`. The seed 9 setup finishes a cottage, moves two adults to free beds, enables family growth, stocks bread, clears fish and berries and allows two social hours. Starting before dawn on day four, the clock drives Hedda’s departure, Olav’s [catch](../../../../captures/HouseholdDay/Catch.png) and delivery and the [break with Birk](../../../../captures/HouseholdDay/Doorstep.png). The proof saves on the walk and follows Olav and Viggo [outside the Lantern](../../../../captures/HouseholdDay/Lantern.png) after reload. The [book](../../../../captures/HouseholdDay/Company.png) records their fourth day together. All seven ate, including [the three in cottage 3](../../../../captures/HouseholdDay/HouseholdSupper.png). Olav [walked home](../../../../captures/HouseholdDay/WalkingHome.png) and both adults slept there.

The household-day and dock scenarios passed at 390×844, 844×390 and 1280×720. The selected resident stays above or beside the card. The book and supper list contain their actions. The phone thumb moves and returns within the fixed base before and after founding. Desktop shows the action bar without the stick. These are scripted Mac windows. Physical touch, web and unaided discovery remain in M8.

Next question for 2.3 — can the player see who moved in, recognise their windows and recover the same possessions and friendships?

### Verification order for 2.3

1. Check the offered home against the completed cottage. Withdraw beds or food and retry. Compare planner and personal acceptance.
2. Follow the actual walk to the doorstep, close the card and inspect the new household. Compare empty and occupied windows.
3. Save and recover identities, private goods, public totals and meetings. Replay the player and dock at phone and desktop sizes and check the full suite.
4. Reproduce the seed 3 approach and check visible foot positions, wall clearance and stride limits across seeds at the meeting and after restore.
5. Compare the waiting and walking origins and use the standard arrival displacement bound after collision correction.
6. Check the first meeting label for housemates and unrelated neighbours, including the illustrated neighbour book after restore.

Use Unity 6000.3.31f1 ProofMac with `-valleyScenario travelling-family`. Play → River Meadow → Normal → Start with a village. The replay starts with the 40% frame. At the second morning compare the [empty cottage](../../../../captures/SettleTogether/EmptyCottage.png) and the [numbered offer](../../../../captures/SettleTogether/FamilyOffer.png). Shelter the visitors, restore and offer a permanent home. Watch [the walk](../../../../captures/SettleTogether/NewNeighbours.png), close the card and compare the [doorstep](../../../../captures/SettleTogether/Settled.png) with [the same home on reload](../../../../captures/SettleTogether/SettledAgain.png). The shutters and flowers remain. The [illustrated book](../../../../captures/SettleTogether/Cousins.png) shows Tor and Lykke’s household and first recorded meeting. The public start shuffles names.

Run `dotnet run --project Tests -c Release`. The suite passed. VillageScenarioChecks covers an unavailable bed, insufficient food, actual arrival and one meeting. A separate two-stone and one-plank test load stays in the corresponding personal packs after restore without changing public counts. These are sample inputs added by the tests. The game grants no welcome goods.

The original seed 3 walk placed the carpenter’s feet near the hall at z 0.71 while the logical meeting took place at z −5. Both feet now arrive. ReachFrontDoor checks the first ten seconds from admission at 20 Hz on Normal Meadow seeds 0–5, including stride and wall checks. A local comparison of seeds 0–63 with highlands enabled also found both arrivals within one tile per axis, no wall hits and no tick over 0.28 tiles. No route deadlines or travel costs changed.

The travelling-family, personal-welcome and dock scenarios passed at 390×844, 844×390 and 1280×720. The square and book contain their actions. The personal route walks to the square, verifies that the offer is pending and confirms that Runa remains under player control after admission. The thumb moves and returns inside the fixed dock before and after founding on both phone layouts. Desktop uses the action bar. The 390×844 recovery replay rejected a foreign build and recovered the current checkpoint. Wish and household-day also passed with the illustrated book. These were scripted Mac windows. Physical touch, web and unaided play remain in M8.

Next question for 3.1 — can a spectator trace the contents of a cart from the field to a real supper without opening a panel?

## M2 acceptance

Verified [wishes](https://github.com/mortenbroesby/beyond-the-hills/pull/531), [the household day](https://github.com/mortenbroesby/beyond-the-hills/pull/533) and [the cousins](https://github.com/mortenbroesby/beyond-the-hills/pull/535) together. The final player included the illustrated book from #534. All three CI checks and current-head review passed on #535. Its reviewed tree exactly matched remote main at 08298ff6. Epic #528 records the same milestone.

### Verification order for 3.1

The [before captures and work sequence](design.md#current-player-and-visual-plan-for-review) establish the baseline. This is planning evidence only. Keep all three story tasks open until their player checks pass.

1. For 3.1.1 replay binding, cart loading, travel and unloading alongside a hand carry. Then check the mill, bakery, counter and supper. Compare normal, reduced, muted and paused play.
2. For 3.1.2 collect the before/after counts for every handoff, including a failed delivery, a reload and a short supper. Link the player frames and test cases.
3. For 3.1.3 record the catalogue audit, implement missing states and repeat at village scale. Check the motion and sound in play.

### Food cart checks within 3.1.1

- [x] Compare an appointed hauler before and after research, a producer, a cancelled pickup, a loaded return and a restored trip.
- [x] Follow the same unit through pickup and unloading in the player. Check rotation, grip, wheels, sound, pause, reduced motion and offscreen work.
- [x] Repeat the existing bread shift and timber cart checks. Leave 3.1.1 open through the remaining field, mill, bakery and supper work.

**Replay.** Build with `ValleyBuild.ProofMac` and run `-valleyScenario food-cart` with `-valleyProof` at 1280×720, 390×844 and 844×390. Follow worker 6 from [empty](../../../../captures/BreadJourney/CartEmpty.jpg) through [pickup](../../../../captures/BreadJourney/CartLoading.jpg) to [travel](../../../../captures/BreadJourney/CartTurn1.jpg). At the bakery, rotate along the [lane](../../../../captures/BreadJourney/CartShelf2.jpg) or look back at the [bench](../../../../captures/BreadJourney/CartShelf7.jpg). The hall and bakery roofs naturally obscure other angles. Compare the [hand carry](../../../../captures/BreadJourney/CartHandCarry.jpg) before research.

The mill starts with one sack. At pickup the shelf goes to zero, the porter holds one and the bakery has zero. After delivery the porter holds zero and the bakery has one. The replay checks the cart bed, palm targets, wheel movement, a paused lift, sound playback and mute, reduced motion, an offscreen approach and eight stationary views with no change in custody. The initial player showed the load too far from the hands. The final porter parks alongside the bench and the follow camera tracks the visible feet. These are packaged Mac windows and audio source checks. Physical touch, speaker balance and Web were not tested here.

Passed the full Release simulation suite (`dotnet run --project Tests -c Release --no-build` after building Tests), including `BreadRouteChecks.FoodCart`, and packaged `bread-shift` and `studies` at 1280×720. Next check the final sickle stroke and binding before a sheaf leaves the field.

**Diversion regression from #540.** Suspend the bakery while paused with at most four steps of the final approach remaining. The previous path still exists but no longer qualifies as a route to the hall. Compare [before closure](../../../../captures/BreadJourney/CartBeforeClosure.jpg) and [after closure](../../../../captures/BreadJourney/CartClosed.jpg). The load, wheel angle and transfer phase stay fixed. On resume the porter pulls back from the bench and returns one sack to the hall, with zero delivered to the bakery. Covered by the same simulation and player checks above.

### Grain binding checks within 3.1.1

- [x] Follow the last sickle stroke, gathering, tying, lifting and carrying on a real farm. Compare grain with a root crop.
- [x] Check the ripe bed, both hands, one unit at completion, cancellation, pause, restore, distance, mute and reduced motion.
- [x] Replay the harvest on desktop and at phone sizes and recheck the complete bread shift. Keep 3.1.1 open through the mill, bakery and supper work.

**Replay.** In the packaged Mac player run `-valleyScenario grain-bind` with `-valleyProof`. The [final row](../../../../captures/BreadJourney/GrainCut.jpg) gives way to [loose stalks](../../../../captures/BreadJourney/GrainGather.jpg). Save with seven work ticks left. Compare [before cancellation](../../../../captures/BreadJourney/GrainGathered.jpg), [the cancelled bed](../../../../captures/BreadJourney/GrainCancelled.jpg) and [the restored farmer](../../../../captures/BreadJourney/GrainRestored.jpg). The farmer keeps the same bearing after restore. Nearby workers can face differently. The farmer [ties](../../../../captures/BreadJourney/GrainKnot7.jpg) and [lifts](../../../../captures/BreadJourney/GrainLift.jpg) the grain. The production record stays at zero until the worker carries one unit with its seed. One sheaf reaches [the gate](../../../../captures/BreadJourney/GrainGate.jpg).

The player checked the palm centre and work direction, two contact events, silence on pause and restore, and eight views of the knot. In this close layout a neighbouring roof blocks some angles. Rotate to see along the rows. The [barley run](../../../../captures/BreadJourney/GrainReducedTie.jpg) used reduced motion, a distant cut and a muted knot. The carrot control kept its hoe and [basket](../../../../captures/BreadJourney/GrainBasket.jpg). These checks ran in Mac windows at 1280×720, 390×844 and 844×390. They check sound triggers. Speaker balance remains untested. Physical touch and Web were not exercised.

The same ProofMac build passed `bread-shift`, `fields`, `roots` and `food-cart` at 1280×720. The next check is the mill taking its first grain and putting flour out for collection.

### Mill and oven checks within 3.1.1

- [x] Follow the input, stone and sails to the flour output. Compare the room and the map.
- [x] Follow rolling and kneading through baking to counter or carrier. Verify the hands and actual bonus batch.
- [x] Check pause, reload, suspension, shortened work, distance, reduced motion and mute. Recheck rooms, deliveries and the full bread shift. Leave 3.1.1 open through supper.

**Replay.** Run the packaged Mac player with `-valleyScenario bread-work` and `-valleyProof`. Inspect the [turning stone and sails](../../../../captures/BreadJourney/BatchMill7.jpg), suspend the mill and restore the same job. Open [Inside](../../../../captures/BreadJourney/BatchStone.jpg). Milling yields [two sacks](../../../../captures/BreadJourney/BatchFlour.jpg) for one grain. Follow one sack to the [counter](../../../../captures/BreadJourney/BatchRoll7.jpg) and compare [the room](../../../../captures/BreadJourney/BatchRolling.jpg). Suspend and restore the baker. At [31 ticks left](../../../../captures/BreadJourney/BatchLastRoll.jpg) both palms still grip the pin. At [30](../../../../captures/BreadJourney/BatchIntoOven.jpg) the pin stops and the dough is [in the oven](../../../../captures/BreadJourney/BatchInsideOven.jpg). The production record still shows zero bread until [the three-loaf batch](../../../../captures/BreadJourney/BatchCounter.jpg) are ready. A [shortened shift](../../../../captures/BreadJourney/BatchShortShift.jpg) also retains its [oven phase](../../../../captures/BreadJourney/BatchShortBake.jpg).

Passed at 1280×720, 390×844 and 844×390 on a Mac. The replay compares eight angles per workshop, hand placement, shelf and carrier counts, pause, same-build restore, suspension, reduced motion, mute, distance and room sound triggers. The walls hide some work from the rear. The front and side views show the benches. Physical touch, speaker balance and Web were not tested.

The same Unity 6000.3.31f1 ProofMac build passed `interior-work`, `room-supplies`, `bread-shift`, `food-cart`, `rack-transfers`, `research-rewards` and `grain-bind` at 1280×720. The remaining 3.1.1 check is supper collection against the actual diners.

### Bridge clearance detour within M3

- [x] B1 Protect both banks in both orders, including rotated yards, camp upgrades, founding, automated plans and restored state.
- [x] B2 Test all building sizes and turns at the boundary, cancellation, removal and rejected orders without costs.
- [x] B3 Replay placement and crossing, inspect phone and desktop warnings and the nearest legal yard, and update the guide.
- [x] B4 Exercise both orders for engineering workshops and other two-by-two works.

**Simulation.** The Release run of `dotnet run --project Tests` passed. `OrientationChecks` compares the nearest edges on both axes for all 21 building kinds in four orientations. It exercises both orders, a cancelled build, demolition, a camp upgrade and every 2×2 engineering foundation. `dotnet run --project Tests -c Release -- --reach` also passed on both River Meadow difficulties with the wide span, including rejection of a conflicting restored cottage. The quarry shortcut delivers six stone in the same interval as two on the long route.

**Player.** The packaged Mac replay starts with Play → River Meadow → Start with a village → I’ll build. It supplies planks to isolate siting, checks the margin while a builder carries the order, then shows a [refused cottage](../../../../captures/BridgeMargin/TooClose1280.jpg), the [first legal yard](../../../../captures/BridgeMargin/ClearPlan1280.jpg) and [the finished bank](../../../../captures/BridgeMargin/Completed.jpg). The player kept the stock and site count through two rejected orders, completed the legal cottage, saved, resumed and [crossed on foot](../../../../captures/BridgeMargin/Walk1280.jpg). The Mac player passed at 390×844, 844×390 and 1280×720. The dock checks covered the joystick at rest, during a drag and after release on both sides of founding. Run `-valleyScenario bridge-margin` to repeat the wide crossing. At row 6 the centre is x=12 and the first ramp is x=8. The yard ending at x=6 is blocked. The yard ending at x=5 leaves x=6 and x=7 clear. Eight map angles were inspected. The short crossing also passed at all three window sizes before switching the replay to the public village start. These are scripted windows, without physical touchscreen or Web verification.

**Fixture changes.** The crowded village and workshop demonstrations use an already settled Normal valley with a crossing outside the eastern lane. Easy starts retain their original crossing. In seed 10 the changed autonomous layout gave 42 walking ticks on day five and 298 on day six. The replay now observes the same 90-second midday window on day six with the original threshold and save comparison.

### Supper collection checks within 3.1.1

- [x] S1 Sample the roll of diners and show the correct meal or empty gesture without changing work or stock.
- [x] S2 Check the doorstep, adult hands, loaded worker and sound through service, pause, recovery and dismissal.
- [x] S3 Replay mixed meals and shortage from phone and desktop windows. Inspect bearings, motion and existing bread and household journeys.

**Playback.** Run the packaged Mac player with `-valleyScenario supper-plates` and `-valleyProof`. Compare the [pinwheel before supper](../../../../captures/BreadJourney/SupperBefore.jpg) with the [child’s serving](../../../../captures/BreadJourney/SupperChild.jpg). The household runs to 19:59, then the fixture supplies one fish, one smoked portion, berries, roots and two loaves. All seven ate. [Restoring the same tick](../../../../captures/BreadJourney/SupperRestored.jpg) repeated neither the sound nor the meal. With [one fish left](../../../../captures/BreadJourney/SupperLastFish.jpg), the child ate and [six adults missed supper](../../../../captures/BreadJourney/SupperEmpty.jpg).

**Hands and loads.** In separate controlled scenes eight neighbours [lifted their bowls](../../../../captures/BreadJourney/SupperLift.jpg) from four loaves. Both palms followed the rim. [Packed portions](../../../../captures/BreadJourney/SupperPacked.jpg) left all four loaves in store. The [porter](../../../../captures/BreadJourney/SupperPorter.jpg) kept both hands on the handles and flour in the cart. The serving is a record of food already allocated. It cannot be moved into stock.

**Scope.** The player passed at 390×844, 844×390 and 1280×720. The [front of the hall](../../../../captures/BreadJourney/SupperTable8.jpg) shows the meal clearly. The roof hides diners from behind. Checked eight angles at the hall and cart, reduced motion, mute, pause, recovery and dismissal. Replayed bread-shift, grain-bind, bread-work, food-cart, household-day, childhood and meals on desktop. Audio checks cover local playback triggers. Speaker balance, physical touch and Web were not tested. See 3.1.2 for exact transfer counts.

### Checks within 3.1.2

- [x] A1 Compare each location, loaded resident and batch with public totals and daily movement on single ticks.
- [x] A2 Pause before and after each change of hands in the player. Verify interrupted delivery through recovery and compare a short supper with actual diners.
- [x] A3 Recheck the full shift and related journeys, record paired frames and counts, and link the checks.

**Replay.** In the packaged Mac player run `-valleyScenario bread-count` with `-valleyProof`. [The replay](../../../../Assets/Play/Proof/BreadCountProof.cs) runs a checkpoint one tick ahead to locate changes. The live village advances one tick at a time. At each change, pause for a quarter second on either side. [Check each display](../../../../Assets/World/BreadShelves.cs) against its location. Compare public chest slots and loose goods, each carrier, workshop stores and ready units with Goods and the production and consumption records. Face masks in the log identify the people carrying each good. The shift starts with no grain, flour or bread, ordinary recipes and a single farm, mill and bakery.

| First tick pair | What changes |
| --- | --- |
| 89 → 90 | [Bound wheat still in the field](../../../../captures/BreadJourney/CountHarvestBefore.jpg) becomes [one carried sheaf](../../../../captures/BreadJourney/CountHarvestAfter.jpg). |
| 102 → 103, 172 → 173 | One sheaf leaves the farmer for the landing. The porter takes it at 173. |
| 221 → 222, 287 → 288 | The mill receives one sheaf. Grinding moves it off display while it remains one held input. |
| 367 → 368 | The mill uses one grain and makes one sack. |
| 432 → 433, 535 → 536 | The porter takes that sack and delivers it to the bakery. |
| 575 → 576, 625 → 626 | Kneading starts, then the oven fills. The batch still counts as one flour. |
| 655 → 656 | [The oven](../../../../captures/BreadJourney/CountCounterBefore.jpg) uses one flour. [Two loaves](../../../../captures/BreadJourney/CountCounterAfter.jpg) reach the counter. |
| 694 → 695, 734 → 735 | One loaf leaves the counter. As it reaches the hall the second leaves the counter. The carrier changes from face 6 to face 4 while the number carried stays at one. |
| 3399 → 3400 | Eight bread meals cost four loaves. Public bread falls from 20 to 16. The hall displays at most four. One flour leaves storage on the same tick. |

The shift paused on both sides of 125 changes in 3,400 ticks. Twelve sheaves harvested less eleven milled left one held grain. Eleven flour made less ten baked left one carried sack. In a separate trip, [closing the bakery](../../../../captures/BreadJourney/CountClosed.jpg) and [restoring the checkpoint](../../../../captures/BreadJourney/CountRecovered.jpg) left the same porter with the sack. The cart faces home after recovery. The turn itself is not saved. [Before the return](../../../../captures/BreadJourney/CountReturnBefore.jpg) it was carried. [One tick later](../../../../captures/BreadJourney/CountReturnAfter.jpg) it was stored once and the bakery had none. With only two loaves, [four neighbours ate and four missed supper](../../../../captures/BreadJourney/CountShortDiners.jpg). The player checked each individual record and visible portion.

The scripted desktop replay used a 1280×720 window. Repeated bread-shift, food-cart, bread-work, grain-bind and supper-plates. No change to release gameplay. The separate workplace audit remains open.

### Checks within 3.1.3

- [x] W1 Compare all catalogue entries and services with the simulation and record the states to check in play.
- [x] W2 Add local axe, saw and quarry contacts. Check timing, silence, interruption, recovery and existing movement and cargo replays.
- [x] W3 Verify the remaining workshop, construction, service and storage states in play. Close gaps in tools, cargo, motion and sound.
- [x] W4 Compare waiting, active, finished and blocked cases across the catalogue, including busy village cost and simultaneous sounds. Link player evidence before closing 3.1.3.

**Initial audit.** [The catalogue](design.md#m313--what-the-village-currently-communicates) covers all 21 building types, construction and service work. It records gaps for player verification. In the first group the live jobs already move the tools and cargo. None of the three contacts had a sound.

**First contacts.** Run the packaged Mac player with `-valleyScenario trade-contacts` and `-valleyProof`. The [axe edge](../../../../captures/WorkShifts/Bite.jpg) reaches the tree on the final tick before felling. The replay verifies both palms and exactly one new blow at contact. The [saw](../../../../captures/WorkShifts/FirstCut.jpg) is silent with an empty deck. Save at the first rasp and restore. Two more passes finish the batch. [Suspend the mill](../../../../captures/WorkShifts/Stopped.jpg) instead and it makes no further cut or board. The automatic feeder uses the same three points in the log after approach. The [skip](../../../../captures/WorkShifts/LoadedSkip.jpg) sounds once as it takes its load, including the reduced-motion copper order. The [handoff to the carrier](../../../../captures/WorkShifts/Handoff.jpg) makes no second clatter. Muting or moving away during pickup suppresses it without a late sound on return.

**Limits.** The first captures left a suspended saw hard to distinguish from an idle one. See the [stand comparison](#workshop-stops-within-w3) below. The near-field sounds share at most one voice per tool type. W4 still needs the busy village comparison. The playback checks count calls at the source. Isolated effects were auditioned separately. No physical speaker mix, Web or touchscreen verification.

Passed trade-contacts at 1280×720, 390×844 and 844×390. Replayed utility-yards, trade-shift, saw-feed, village-copper, timber and bread-count on desktop. The final replay separates pickup from delivery by a rendered frame so the two images show different moments.

### Workshop stops within W3

- [x] R1 Use recorded work and suspension for the eight tracked workshops. Verify the cases without a shift, with missing goods and with normal waiting.
- [x] R2 Inspect the grounded stands, input and stock, the same workshop through pause, restore, resume, cutting and completion, plus removal.
- [x] R3 Check the River Meadow player at phone and desktop sizes and compare map angles, site placement, trade, food, automatic feed and control replays.

**What changed.** The player can see [missing logs](../../../../captures/WorkShifts/StandBlocked.jpg), [a suspension](../../../../captures/WorkShifts/StandStopped.jpg), [the same suspension after restore](../../../../captures/WorkShifts/StandRestored.jpg), [cutting](../../../../captures/WorkShifts/StandActive.jpg) and [finished boards](../../../../captures/WorkShifts/StandFinished.jpg). Compare [village scale](../../../../captures/WorkShifts/StandVillageStop.jpg). The first position hid the sawmill feet behind the action row on short screens. Moving the stand inward cleared that row and left the gate open. As with other yard props the building can obscure the rails from the rear.

**Replay.** Run ProofMac with `-valleyScenario workshop-stops` and `-valleyProof`. After the public River Meadow opening the replay uses a controlled empty mill, adds one log, uses Suspend and Resume, and checks the first cut and boards. It turns through eight bearings, replaces the mill with a quarry and checks each of the eight suspended workshops in isolation. Inspection covered 1280×720, 390×844 and 844×390 Mac windows. Physical touch and Web remain untested here.

**Simulation.** Ran `dotnet run --project Tests -c Release`, plus focused `--feeder` and `--decisions` runs. The feeder retains the sampled cause of a pause so resuming before the next dispatch does not invent an outage. One earlier full run failed the allocation assertion in ContestedMill. The focused run and full suite passed on base 5e5ecb59 with the assertion intact.

Passed workshop-stops and dock at all three sizes. Checked joystick rest, drag and release before and after founding. Replayed trade-contacts, trade-shift, bread-count, utility-yards, bridge-margin, orientation and saw-feed on desktop. W3 and W4 remain open.

### Furnace checks within W3

- [x] F1 Exercise the kiln from empty to ignition, suspension, recovery, charcoal delivery and quiet return.
- [x] F2 Match the four drives to hammer impacts. Check lift, sparks, repeated samples, mute, distance, reduced motion, interruption and completion.
- [x] F3 Inspect and audition the effects. Repeat packaged player checks at phone and desktop sizes and verify existing work and metal routes.

**Kiln.** In ProofMac, run `-valleyScenario furnace-contacts` with `-valleyProof`. The [log catches](../../../../captures/WorkShifts/Ignition.jpg) when the worker reaches the kiln. The replay saves during the burn, restores without replaying ignition, then [suspends work](../../../../captures/WorkShifts/Interrupted.jpg) and waits for the log to return. A new reduced-motion order gives one ignition and [two charcoal on the way home](../../../../captures/WorkShifts/Charcoal.jpg). Unmuting during another burn adds no catch-up sound.

**Forge.** The same replay checks hand, [water](../../../../captures/WorkShifts/Impact1.jpg), electric and steam drives. It compares each new burst of sparks with the number of impact sounds through at least two strikes per drive. It checks pause, mute, distance, reduced motion and a time jump, plus the [open chest](../../../../captures/WorkShifts/Output0.jpg), quiet collection and an interrupted charge returning to stock.

**Listening.** Auditioned the two original 22,050 Hz effects in isolation using the sample expressions from TradeSounds.cs. Changed the initial bell-like note to a sharper strike with a short, uneven ring. Peaks before the mixer were 0.46 for ignition and 0.72 for iron. Player assertions count AudioSource.Play calls. They do not measure speaker output or the combined busy village mix in W4.

Passed furnace-contacts at 1280×720, 390×844 and 844×390 in the packaged Mac player. Passed forge, smith-order, copper, village-copper, trade-contacts, workshop-stops and utility-yards on desktop. Web and physical phones were not tested. W3 and W4 remain open.

### Outdoor checks within W3

- [x] O1 Check the patch gesture, berry pickup, hut stock, return and restored basket without an inspection panel.
- [x] O2 Compare an empty order, missing seeds, planting and a mature grove harvest. Inspect the stance at working scale and in rotation.
- [x] O3 Match a staffed splash to the rod, trout and hall trip. Check interruption, quiet frames and existing personal fishing.
- [x] O4 Audition the three contacts and compare desktop and phone layouts with the existing assignment and service replays.

**Follow the workers.** Run ProofMac with `-valleyScenario outdoor-work` and `-valleyProof`. The replay uses staffed buildings and real orders with the inspection panels closed. It ripens one bush and advances one apple tree to its last growth tick. Existing grove and forager replays cover normal growth and assignment. Compare [berry picking](../../../../captures/WorkShifts/Picking.jpg), [the basket](../../../../captures/WorkShifts/Basket.jpg) and [the hut counter](../../../../captures/WorkShifts/Counter.jpg). A checkpoint taken with a full basket restores without a second sound. The replay waits for the fruit to reach the hall.

**Tree line.** The lodge waits without seeds. A single seed goes into the [planting spot](../../../../captures/WorkShifts/Planting.jpg) and leaves a [young tree](../../../../captures/WorkShifts/Sapling.jpg). After growth the forester [reaches into the crown](../../../../captures/WorkShifts/Orchard.jpg) and [takes the apples home](../../../../captures/WorkShifts/Apples.jpg). Checked the planted stance at eight bearings and the reduced-motion harvest with an open and obstructed edge. Neighboring trees and buildings can hide workers from some bearings. The berry view turns away from the hall roof.

**Bank.** A suspended [cast](../../../../captures/WorkShifts/Cast.jpg) produces no fish. The restored cast gives a single splash on changing the rod to a [trout](../../../../captures/WorkShifts/Trout.jpg). Delivery and unmuting after a muted catch are quiet. The replay checks the held meshes against the worker's cargo and the actual stock change.

**Audio.** Auditioned the three synthesized 22,050 Hz samples in isolation. Shortened the tonal part of the splash. Basket, soil and splash peaked at 0.37, 0.76 and 0.58 respectively before mixer gain. Packaged checks count calls to the local audio sources. Simultaneous village playback remains in W4.

Passed outdoor-work at 1280×720, 390×844 and 844×390 in the packaged Mac player. Passed forager, fisher, grove, haul-staff, joinery, fishing-hands, carry-fish, trade-contacts, furnace-contacts and bridge-margin on desktop. Web and physical devices were not tested. W3 and W4 remain open.

### Service checks within W3

- [x] S1 Follow one plank to the bench and one bundle to the tavern. Check refusal, hands, tool, stroke, interruption, restore and delivery.
- [x] S2 Verify actual school attendance and a meal from the street and room, including bread reserve and dismissal.
- [x] S3 Audition the three sounds, inspect matched angles and phone layouts, and repeat affected player replays.

**Service replay.** In a controlled River Meadow settlement, order a table and seats for the tavern. The [joiner](../../../../captures/WorkShifts/ServiceStroke.jpg) stood on the raised floor with both hands within 2 cm of the grips. The first trial caught the feet below the bench floor. Moving the bench back left space for the stance. Pause and rotate in eight 45° steps. [Suspend](../../../../captures/WorkShifts/ServiceClosed.jpg) to recover the plank. Restore mid-cut with reduced motion and turn it off again. The scrape stayed silent until a new stroke. Follow the [packed set](../../../../captures/WorkShifts/ServiceBundle.jpg) to delivery. Five public planks became four.

Compare [supper reserved](../../../../captures/WorkShifts/ServiceTables.jpg) with [one loaf to spare](../../../../captures/WorkShifts/ServiceGuests.jpg). Two guests [shared the loaf](../../../../captures/WorkShifts/ServiceMeal.jpg) with one table sound, leaving supper intact. The [tower](../../../../captures/WorkShifts/ServiceStudying.jpg) lit on arrival and went dark on dismissal. The [scholar](../../../../captures/WorkShifts/ServiceStudy.jpg) earned knowledge. Muting the next arrival suppressed the page turn. All three suspended sites showed crossed stands.

ProofMac passed service-work at 1280×720, 390×844 and 844×390. Desktop replays passed joinery, interior-work, after-work, village-rooms, workshop-stops, trade-contacts, outdoor-work, furnace-contacts, bridge-margin and berry-stall. Auditioned the plane, page and table effects separately. The player checks count source playback. Web, physical phones and the busy settlement mix remain untested. W3 and W4 remain open.

### Construction tools within W3

- [x] C1 Check blocked deliveries, staging, hammer, frame saw, fitting, interruption and completion against the working poses.
- [x] C2 Check planing without a loan and follow dismantling from the walk out to the clear yard.
- [x] C3 Audition the tools and replay recovery, sound controls, camera distance and normal work in the packaged player.

**Construction replay.** Before the change the trestle replay reached the foundation without a sound. In the packaged Mac player the first [hammer sound](../../../../captures/WorkShifts/BuildPeg.jpg) now coincides with the tool face reaching the peg. Test the hold, pause and [suspension](../../../../captures/WorkShifts/BuildStopped.jpg). Recover at the peg, mute, use reduced motion, move the camera away and advance 0.6 seconds in one step. No missed contacts played. Verify the [saw in the cut](../../../../captures/WorkShifts/BuildKerf.jpg), silence while [lifting the board](../../../../captures/WorkShifts/BuildFitting.jpg), the [finished home](../../../../captures/WorkShifts/BuildRoof.jpg), the [shell](../../../../captures/WorkShifts/BuildShell.jpg) and [salvage](../../../../captures/WorkShifts/BuildCleared.jpg). A separate [full roster](../../../../captures/WorkShifts/BuildHand.jpg) supplied three builders for two loan hammers. The third used a plane and both loans returned.

ProofMac passed trestle at 1280×720, 390×844 and 844×390. Desktop worker-motion, crew, teacher, service-work, trade-contacts, furnace-contacts, outdoor-work and bridge-margin passed. Auditioned the synthesized effects separately. Source playback checks do not measure the speaker mix. No Web or physical phone checks. A stopped foundation can still look like a pause between deliveries. Keep visible yard stops, repairs, power and busy village comparisons open under W3 and W4.

### Yard stops within W3

- [x] Y1 Compare missing and protected goods, a real dispatch, arrival, clearing, suspension and completion with the supply rules.
- [x] Y2 Fit the existing stands to each yard and check four facings, pause, recovery, cancellation and resumption.
- [x] Y3 Inspect the same site through eight camera angles and three window sizes, then repeat affected player and simulation checks.

**Yard replay.** The baseline test failed when no plank was available. SupplyShiftChecks now covers protected planks, an actual warehouse delivery, the next protected stone and the sawmill's right to use that stone. Compare [available stock](../../../../captures/WorkShifts/YardReady.jpg), [reserved stock](../../../../captures/WorkShifts/YardProtected.jpg) and [manual suspension](../../../../captures/WorkShifts/YardClosed.jpg). Save while paused, recover, turn through eight bearings including [a straight view](../../../../captures/WorkShifts/YardTurn7.jpg) and [an intermediate view](../../../../captures/WorkShifts/YardTurn10.jpg), then resume. The single rail returned until a plank left the hall. Compare the [stopped foundation](../../../../captures/WorkShifts/YardFooting.jpg) with the [same foundation after resuming](../../../../captures/WorkShifts/YardOpen.jpg).

ProofMac yard-stops passed at 1280×720, 390×844 and 844×390. Used a controlled plot to check both meshes, ground, gate clearance and footprint corners in all four facings of the 20 build menu types. The separate clearing and replacement checks cover reservation and cancellation. The opening hall is outside that sweep.

Passed dotnet run --project Tests -c Release and desktop trestle, bridge-margin, workshop-stops, service-work, orientation, crew and hillside. No Web or physical device checks. W3 and W4 remain open.

### Independent mill within W3

- [x] N1 Follow the letter and lost hub through both timber routes, inspect the repaired wheel and collect the first gift.
- [x] N2 Watch the paid order at the door, including motion, sound controls, checkpoint recovery, a full pack, pickup and delivery.
- [x] N3 Compare four bearings and intermediate angles at desktop and phone sizes. Replay affected work and the bridge margin.

The earlier player failed at the missing gift. In ProofMac, millstory and mill-yard passed at 1280×720, 390×844 and 844×390. Both routes use the journal to repair with one log. [Nils’s gift](../../../../captures/WorkShifts/MillerThanks.jpg) waits on the left. The [runner](../../../../captures/WorkShifts/MillerGrinding.jpg) turns during grinding. The [finished sack](../../../../captures/WorkShifts/MillerReady.jpg) stays on the right through recovery and a [full pack](../../../../captures/WorkShifts/MillerFull.jpg). [Collection](../../../../captures/WorkShifts/MillerTaken.jpg) clears it once. Two deliveries survive restore at the hall.

Compared eight views at each size. The [front](../../../../captures/WorkShifts/MillerTurn32.jpg) shows the whole bench. The cottage hides it at some rear angles, with a [partial view](../../../../captures/WorkShifts/MillerTurn28.jpg) through the camera cutaway. No floating marker. Checked nearby sound events, distance, mute, pause, recovery, large time steps and reduced motion. Sound balance still needs the busy village check.

Passed desktop bread-work, service-work, interior-work and bridge-margin. Scripted Mac windows only. No Web or physical phone checks. W3 and W4 remain open.

### Engineering orders within W3

- [x] E1 Compare idle, missing, cancelled, assigned and suspended orders at an installed workshop.
- [x] E2 Verify both recipes, hand and powered rates, local contacts, recovery and one payment.
- [x] E3 Compare four bearings and intermediate angles at desktop and phone sizes. Replay installation, recovery, power and bridge clearance.

ProofMac winding passed at 1280×720, 390×844 and 844×390. Used the utility-yards starting stock and placement controls. Compared [idle](../../../../captures/WorkShifts/EngineerIdle.jpg), [no ingot](../../../../captures/WorkShifts/EngineerMissing.jpg), cancellation and [waiting](../../../../captures/WorkShifts/EngineerWaiting.jpg). The selected spindle stays still during travel. [Winding](../../../../captures/WorkShifts/EngineerWinding.jpg) uses 20 powered ticks. [Suspension](../../../../captures/WorkShifts/EngineerClosed.jpg) and [restore](../../../../captures/WorkShifts/EngineerRestored.jpg) keep 30 work units after the first five ticks. One ingot buys four wire. After removing wind, [carving](../../../../captures/WorkShifts/EngineerCarving.jpg) consumes one plank and takes 40 ticks for one gear.

Checked eight views of the same hand order. The fir can hide the rail from the [diagonal](../../../../captures/WorkShifts/EngineerTurn14.jpg) and the engineer from the front. Verified contact counts on motion, completion, pause, recovery, mute, distance, reduced motion, a time jump and replacement. Passed dotnet run --project Tests -c Release. No Web, physical phone or final mix assessment. Fuel and busy village checks remain open.

Passed desktop utility-yards, wind-power, bridge-margin, workshop-stops, steam, trade-contacts and service-work.

### Ordered fuel within W3

- [x] L1 Check heating priority, missing crews, reservation, pickup, recall, suspension and same-build recovery.
- [x] L2 Inspect a generator, boiler and twin rack through delivery, stock and demand. Verify sound boundaries and actual energy.
- [x] L3 Turn the camera through eight views at desktop and phone sizes. Replay workshop, steam, power and bridge clearance.
- [x] L4 Verify the quiet journal and dock before and after founding, then inspect the fuel shortage and return route in each layout.

Release simulation tests passed for both heat reserves, including an outstanding second log when the last spare one is in transit. ProofMac fuel-rack and boiler-rack passed at 1280×720, 390×844 and 844×390. Used the utility-yards starting materials and Build → Power controls. Compared [missing crew](../../../../captures/WorkShifts/BoilerNoCrew390.jpg), reservation, [pickup](../../../../captures/WorkShifts/GeneratorCarry.jpg), recall, [two whole logs](../../../../captures/WorkShifts/GeneratorStocked.jpg), [boiler stock](../../../../captures/WorkShifts/BoilerStocked390.jpg) and suspension with a full [generator](../../../../captures/WorkShifts/GeneratorFullStop.jpg) and [twin](../../../../captures/WorkShifts/BoilerFullStop844.jpg). Both machines returned whole logs on recovery. Inspected eight angles per size. The boiler walls and nearby trees obscure the rack from some angles.

Held the last frame of travel until the first draw. Both the [generator](../../../../captures/WorkShifts/GeneratorBurning.jpg) and [boiler](../../../../captures/WorkShifts/BoilerBurning1280.jpg) had no whole log left, ten energy units spent and exactly one contact. Checked mute, distance, reduced motion, paused turns, a jump, replacement and recovery. No Web, hardware touch or busy mix check.

**Find the shortage.** “I want to know why the rack is empty before I send more logs.” Tap the machine to read the shortage and the outstanding quantity. Done returns to the map without spending timber. In Village view all actions stay in the bottom inspector, centred for the [portrait generator](../../../../captures/WorkShifts/GeneratorShortage.jpg) and lower left for the [landscape](../../../../captures/WorkShifts/BoilerShortage844.jpg) and [desktop boiler](../../../../captures/WorkShifts/BoilerShortage1280.jpg). No persistent control floated or covered the message.

**Return to Runa.** The previous dock replay expected a Later prompt removed by #585. Replayed Play → River Meadow → Start as Runa through founding and the role switch at all three sizes. Checked the journal stays quiet with two unread letters. The mobile base stays in the lower-left field kit in portrait ([rest](../../../../captures/WorkShifts/FuelDockSoloRest.jpg), [drag](../../../../captures/WorkShifts/FuelDockSoloDrag.jpg), [release](../../../../captures/WorkShifts/FuelDockSoloRelease.jpg)) and on the safe edge in landscape ([rest](../../../../captures/WorkShifts/FuelDockFoundedRest.jpg), [drag](../../../../captures/WorkShifts/FuelDockFoundedDrag.jpg), [release](../../../../captures/WorkShifts/FuelDockFoundedRelease.jpg)). Checked both phases at both sizes. Desktop uses the mouse layout.

Passed desktop bridge-margin, winding, utility-yards, wind-power, steam, workshop-stops and trade-contacts. W3 and W4 remain open.

### Root crops within W3

- [x] V1 Compare hoeing and the two-hand lift for carrots and potatoes, including interruption, restore and reduced motion.
- [x] V2 Follow both baskets to the gate, check seed, pantry, grain stock and local sound boundaries.
- [x] V3 Inspect eight bearings at desktop and phone sizes. Replay grain binding, field orders, supper and the bridge margin.

ProofMac passed `carrot-lift` and `potato-lift` at 1280×720, 390×844 and 844×390. Compare the [first lift](../../../../captures/WorkShifts/CarrotLow.jpg), [rising basket](../../../../captures/WorkShifts/CarrotRising.jpg) and [interruption](../../../../captures/WorkShifts/CarrotInterrupted.jpg) with the [potato basket](../../../../captures/WorkShifts/PotatoTurn13.jpg), [last lift](../../../../captures/WorkShifts/PotatoHigh.jpg) and [restored load](../../../../captures/WorkShifts/PotatoReturned.jpg). Inspected eight bearings per crop and size. At Turn15 a foreground roof partly obscures the lower body. Rotation reveals the full grip. Pause, reduced motion, mute, distance, time jumps and saves during lift, carry and after delivery passed. Sound checks count local contacts. Both crops credited one mixed seed and their respective two or four portions once with grain storage full.

`dotnet run --project Tests -c Release` and desktop `grain-bind`, `roots`, `fields`, `supper-plates`, `bridge-margin`, `outdoor-work` and `bread-work` passed. These were Mac windows. Web and device checks remain outside this run. Next compare public and warehouse supplies under W3.

### Public storage within W3

- [x] D1 Test empty, partial, private, missing and full local stores against the existing stop query and preserve item-specific dispatch.
- [x] D2 Follow bread from the bakery cart to the hall and into the last public space. Check local goods, trays, sound, restore and release.
- [x] D3 Inspect both doors through eight bearings at desktop and phone sizes. Replay existing cart, room, yard and bridge checks.

The Release suite first failed on “Last full stack at Hall” and passed with the local check. ProofMac `public-stores` passed at 1280×720, 390×844 and 844×390. Compare the same platforms with [one loaf of room](../../../../captures/WorkShifts/StoreOneLeft.jpg) and [the final loaf](../../../../captures/WorkShifts/StoreFull.jpg). The [cart unloads](../../../../captures/WorkShifts/StoreReceiving.jpg) once at the hall. Bread changes from nine to ten in the warehouse while the tray stays at four. After restore compare the [warehouse](../../../../captures/WorkShifts/StoreTurn16.jpg) and [hall](../../../../captures/WorkShifts/StoreTurn24.jpg). Taking seven loaves clears only the warehouse rail. Taking a stone clears the hall rail. Private storage and view changes remain silent. Inspected eight bearings per building and size. Rear views hide the door. Rotate to see the rail. These are Mac windows and the sound assertion counts mixer contacts.

The initial test yard at (5,4) violated the bridge margin and failed restore. The final replay uses normal placement at (−9,−2) with Sawing learned. Desktop `architecture`, `room-supplies`, `food-cart`, `yard-stops`, `bridge-margin`, `bread-count` and `supper-plates` passed. No Web or physical device run. Next check the hauling post when its porters are missing, busy or available.

### Hauling post within W3

- [x] P1 Compare automatic and named cover, rest, reassignment, a spare position, removal during a trip, return and suspension against dispatch.
- [x] P2 Follow one actual cart to delivery, including a replacement and recovery. Verify gate clearance, sound and the unresearched bay.
- [x] P3 Inspect the outdoor post at eight angles and three sizes. Replay crew changes, bread, public storage, yard and bridge checks.

Release simulation tests passed with automatic and named cover, rest, a second free position, withdrawal during a loaded return, suspension and reassignment. ProofMac `haul-bay` passed at 1280×720, 390×844 and 844×390. Compare [ready](../../../../captures/WorkShifts/HaulReady.jpg) and [away](../../../../captures/WorkShifts/HaulAway.jpg), [no porter](../../../../captures/WorkShifts/HaulUnstaffed.jpg) and [suspension](../../../../captures/WorkShifts/HaulSuspended.jpg). An appointed successor waits while the original driver takes [flour from the mill](../../../../captures/WorkShifts/HaulInTransit.jpg) to [the bakery](../../../../captures/WorkShifts/HaulUnloading.jpg). Restore keeps that claim. One unloading contact and one flour deposit release the position. No noise from changing the crew.

Checked the cart wheels, gate and apron bounds and inspected eight bearings per size. The roof and nearby firs hide the bay from some directions. Turn toward the entrance to see both rails and the spare wheel. Desktop `haul-staff`, `food-cart`, `public-stores`, `yard-stops` and `bridge-margin` passed after #606. The preceding player also passed `service-work` and the full `bread-shift`. Mac windows and mixer contact checks only. Next compare household work and occupancy under W3.

### Household fittings within W3

- [x] H1 Compare construction, vacancy, single and shared occupancy and furnishing at both six-bed homes. Preserve cottage details, entrances and stairs.
- [x] H2 Follow the carpenter to all four homes. Verify payment, loaded and delivered recovery, local contact, table support and unchanged beds.
- [x] H3 Check evening smoke, reduced motion and eight bearings at desktop and phone sizes. Replay existing home, service, arrival and bridge checks.
- [x] H4 Check the completed capacity status, household inspector and return to the map. Review the dock before and after founding.
- [x] H5 Compare the completed home controls across all four kinds. Order the set through the carpenter, open Meals and homes, return, reopen and cancel demolition without spending.

**Player evidence.** Compare the [vacant longhouse](../../../../captures/WorkShifts/LonghouseVacant.jpg), [shared windows](../../../../captures/WorkShifts/LonghouseShared.jpg), [delivery](../../../../captures/WorkShifts/LonghouseFitted.jpg) and [loft stair](../../../../captures/WorkShifts/LoftHouseFitted.jpg). Compare [the old trade controls](../../../../captures/WorkShifts/OldLonghouse.jpg) with the [household](../../../../captures/WorkShifts/LonghouseBeds.jpg), [full house](../../../../captures/WorkShifts/SixResidents.jpg) and [landscape loft](../../../../captures/WorkShifts/LoftHouseBeds.jpg).

The focused simulation test caught “Two beds” at a finished longhouse before the fix. The Release suite passed afterward. ProofMac `home-fittings` and `dock` passed at 1280×720, 390×844 and 844×390. Reviewed eight bearings per home and size, plus joystick rest, drag and release before and after founding. The home check isolates zero and one resident between ticks, then restores the actual pair for the one-plank order. Both loaded and furnished saves recovered. Only the handoff issued a table sound. Checked the household, Meals and homes, Back and cancelled demolition. Scripted Mac windows and mixer requests only. No Web, device or speaker test.

Desktop regressions passed for `homes`, `large-homes`, `home-life`, `joinery`, `service-work`, `travelling-family`, `bridge-margin` and `household-day`. W3 continues with the riverside sauna and power.

### Riverside sauna within W3

- [x] J1 Follow social time from the approach through seating and normal departure. Check one local contact on first occupancy.
- [x] J2 Restore a seated pair and close the sauna. Compare muted, distant, paused, skipped and reduced arrivals without delayed sound.
- [x] J3 Inspect the jetty at desktop and both phone sizes. Replay services and bridge clearance.

**Visit evidence.** ProofMac `barrel-sauna` first failed at two guests and zero sounds. With the vent contact it passed at 1280×720, 390×844 and 844×390. Compared eight bearings, [recovery on the jetty](../../../../captures/WorkShifts/SaunaRestored.jpg), [ordinary departure](../../../../captures/WorkShifts/SaunaDeparted.jpg) and [early closure](../../../../captures/WorkShifts/SaunaClosed.jpg). The barrel hides the seats from behind. The plume still reads over the roof unless motion is reduced.

Both visitors normally sit on the same tick. The second run adds one walking tick to one visitor, checks a single seat, then saves the pair. Both runs issued one mixer request. Restoring a seated pair, closing, leaving and returning from the five quiet arrival cases issued none. Desktop `service-work`, `trade-contacts` and `bridge-margin` passed. Checked the isolated 0.25 s sound and scripted Mac windows. Physical speakers, touch devices and Web remain untested. W3 continues with power.

### Power connections within W3

- [x] Q1 Compare supply, local suspension and recovery for an engine, a dynamo and a bank against the live allocation. Test fuel, pole range, district blackout and protected charge.
- [x] Q2 Distinguish the three states with fitted rails. Check flywheel motion, local start, quiet cases, gauges, reserve, restore and repeated reads.
- [x] Q3 Inspect eight bearings at desktop and both phone sizes. Replay the utility yard, steam, wind, automatic feed, trade contacts and bridge.

**Power replay.** The first ProofMac `power-signals` run failed when stopping the boiler left the engine unmarked. Compared a [working engine](../../../../captures/WorkShifts/EngineRunning.jpg), [no demand](../../../../captures/WorkShifts/EngineIdle.jpg), [lost supply](../../../../captures/WorkShifts/EngineSupply.jpg) and [local suspension](../../../../captures/WorkShifts/EngineTurn9.jpg). Turn toward the open front of the shed. The back wall hides the stand and the pole can obscure the [dynamo](../../../../captures/WorkShifts/DynamoTurn8.jpg). Compare [blackout](../../../../captures/WorkShifts/BatterySupply.jpg), [local suspension during blackout](../../../../captures/WorkShifts/BatteryClosed.jpg) and [the reserve gauges](../../../../captures/WorkShifts/BatteryTurn9.jpg). Wires cross the hatch at some bearings.

Passed at 1280×720, 390×844 and 844×390 with eight bearings per machine. Used the temporary Steam village and Electric city scenarios. Watched live allocation, suspended the supply and then the machine, resumed each and took a paid tick before saving. Repeated renders kept charge and fuel unchanged. The final comparisons isolate empty boiler, no demand and full or empty cells. Verified restoration, flywheel rotation, exhaust, cell levels and reserve. One contact per nearby restart, none on muted, distant, reduced, zero-time or skipped starts. Auditioned the isolated effect. No physical speaker, Web or touchscreen verification.

The focused EnergyChecks and full Release simulation passed. Desktop regressions passed for `utility-yards`, `steam`, `wind-power`, `saw-feed`, `electric-works`, `fuel-rack`, `boiler-rack`, `winding`, `trade-contacts` and `bridge-margin`. W3 covers the individual workplace checks above. W4 and 3.1.3 remain open for the catalogue comparison, simultaneous sounds and village cost.

### Development player startup within W4

- [x] R1 Reproduce the constructor failure and finish a 300-frame Building rush run in the packaged Mac performance player.
- [x] R2 Replay the hall and windmill threshold in the packaged proof player. Keep W4 open for simultaneous sounds and the full comparison.
- [x] R3 Build Mac Proof after Mac Performance and verify the proof-only sound counts without a serialized layout difference.

**Startup and return.** The 6fc90d4c tree threw CreateImpl in ValleyWorld construction before the first Building rush measurement. After moving the sill block to Init, ValleyBuild.ProfileMac completed `-refreshSample` at 1280×720 on Unity 6000.3.31f1, Intel Iris Plus Graphics 640. The first fixed window finished with 32 residents, 30 sites, 12 initial projects, 299 steps, two pickups and two claims. All 300 frame intervals exceeded 33 ms. Median frame, tick and world refresh were 133.074, 0.464 and 7.210 ms. The frame interval includes presentation and scheduling. This run establishes startup and a performance concern, not its cause.

Switching to ValleyBuild.ProofMac then failed because only the proof player serialized Voice.Played. Excluding that counter from serialization fixed the build. Replayed `chest-scale` and `rack-transfers` at 1280×720, 390×844 and 844×390. Inspected hall entry, reveal, exit and restoration, plus mill entry, rotation and the first departure frame. The hall also checks reversal and immediate reduced motion. The existing [threshold sequence](../../../../captures/WalkingHud/Threshold.gif) remains the reference. Desktop `trade-contacts`, `power-signals`, `barrel-sauna` and `bridge-margin` passed. Mac players only. W4 still needs the controlled comparison and simultaneous sounds.

### Busy village within W4

- [x] B1 Bound coincident tool contacts, including tails, and exercise nearest selection, sparse sound, pause and mute.
- [x] B2 Replay live construction at three window sizes, compare the catalogue and record paired frame cost and limitations.

**State comparison.** Read across each row. The links go to the corresponding close views and replay instructions above. [Workshop stands](#workshop-stops-within-w3) and [yard rails](#yard-stops-within-w3) distinguish a shortage from an explicit suspension. A visit ends when people leave, and a store accepts goods without a production cycle.

| Place | Waiting | In progress | Result | Block or interruption |
| --- | --- | --- | --- | --- |
| [Woodcutter, sawmill, quarry](#checks-within-313) | Quiet tool or empty skip | Axe, blade or winding line | Log, boards or loaded skip | Depletion, missing logs or full rack |
| [Farm](#root-crops-within-w3), [mill and bakery](#mill-and-oven-checks-within-311) | Growing crop or empty bench | Binding, basket lift, grinding or kneading | Sheaf, roots, flour or loaves | Missing seed, grain or flour |
| [Kiln and blacksmith](#furnace-checks-within-w3) | Cold hearth | Fire or hammer strikes | Charcoal or metal load | Missing charge or closed stand |
| [Forester, forager, fishery](#outdoor-checks-within-w3) | Empty hands or rod at rest | Plant, gather or cast | Sapling, berries or trout | No seed, depleted patch or lost assignment |
| [Carpenter, tavern, school](#service-checks-within-w3) | Free bench or seats | Planing, meal or lesson | Flat pack, diners leave or pupil dismissed | Missing order goods, protected bread or no scholar |
| [Hauling post](#hauling-post-within-w3) | Available porter | Loaded trip | Delivery and return | Withdrawn cover or suspension |
| [Hall and warehouse](#public-storage-within-w3) | Empty space | Unloading | Stock on trays | Full local store |
| [Cottage, family cottage, longhouse, loft house](#household-fittings-within-w3) | Vacancy | Arrival or furniture delivery | Occupied beds or fitted room | Capacity or unavailable furniture |
| [Sauna](#riverside-sauna-within-w3) | Empty deck | Seated visitors and vent | Visitors leave | Closed during visit |
| [Building and dismantling](#construction-tools-within-w3) | Staged goods | Hammer or frame saw | Finished building or cleared yard | Short delivery or suspended job |
| [Nils’s mill](#independent-mill-within-w3) | Quiet wheel or bench | Repair or paid order | Gift or pickup | Lost hub or full pack |
| [Engineering](#engineering-orders-within-w3), [fuel](#ordered-fuel-within-w3), [power](#power-connections-within-w3) | Idle bench or no demand | Gear, winding, log run or flywheel | Finished part, filled rack or charge | Missing ingot, fuel or connection |

**ProofMac.** Run `-valleyScenario busy-shift` with `-valleyProof`. The first step injects coincident contacts through the world mixer. Three axe requests produced one close strike at 0.39. With its tail, the saw, quarry and anvil shared 0.78 total. The saw measured 0.223 and the skip at half gain 0.111. Pause, mute and resume added no hits. The following 400 advances of 0.06 seconds produced 32 live tool hits at each size. These are source levels and requests, not measurements of speaker output. Cart, food and ambient channels are separate.

Compared eight bearings in [1280×720](../../../../captures/WorkShifts/Shift180.jpg), [390×844](../../../../captures/WorkShifts/Shift270.jpg) and [844×390](../../../../captures/WorkShifts/Shift90.jpg). Time advances between views. At village scale the frame, field and route are easier to distinguish than a hand tool. Rotate toward the door and move closer for a covered bench. No Web or physical phone checks in this pass.

**Frame cost.** [ProfileMac output](../../../../captures/WorkShifts/mac-work.txt) on the shared Intel Iris Plus 640 Mac before integrating the separate hall cutaway. Ran `-frameProfile` at 1280×720 with 32 residents, 30 sites and 12 projects. Both runs passed `frame_windows` in Tools/profile-report.py. Each window had 300 frames and 299 dispatches.

| Median ms | Normal | No camera MSAA | World hidden | Normal again |
| --- | ---: | ---: | ---: | ---: |
| Frame before | 132.957 | 132.966 | 131.937 | 132.864 |
| Frame with shared limit | 132.966 | 132.945 | 133.025 | 133.077 |
| Simulation tick with limit | 0.477 | 0.546 | 0.518 | 0.453 |
| World refresh with limit | 7.123 | 7.287 | 7.031 | 7.063 |

Every updated frame exceeded 33.3 ms. No paired tick plus refresh reached that threshold. Before the change the normal median tick and refresh took 0.483 and 7.107 ms. In a separate four-second macOS sample of the baseline decision profile, 349 of 492 main-thread samples were waiting in Metal's WaitForLastPresentationAndGetTimestamp. The empty view still ran slowly. This local run identifies a presentation wait, without isolating its underlying cause or establishing playable performance on other systems. Retain the detail and repeat performance checks for integrated acceptance.

Desktop regressions passed for `bridge-margin`, `trade-contacts`, `trestle`, `service-work`, `furnace-contacts`, `outdoor-work`, `power-signals`, `fuel-rack`, `winding`, `barrel-sauna`, `home-fittings` and `food-cart`.

After integrating #617, rebuilt ProofMac. Passed the same three busy-shift sizes and desktop bridge-margin and chest-scale.

### Delivery inspection within 3.2.1

- [x] T1 Select the worker and visible food cargo, read the current leg, quantity and both endpoints, and exercise Back, recovery, cancellation and handoff.
  - [x] T1a Keep the loaded source number through redirection and recovery. Clear it on both delivery paths and test a replacement at the pickup coordinates.
- [x] T2 Trace building loads and distinguish missing and incoming amounts on idle bakeries and unfinished sites.
- [x] T3 Check both roles, delegation and safe selection from a fresh start. Inspect the rendered cards and dock across three sizes with game-ui-review.

**Player goal.** I want to tap a sack or a plank, find the doors at either end and see what is still missing. A tap must leave the order and my role alone.

**Runa.** ProofMac `trace-supply` starts with hints off through Play → River Meadow → Start as Runa. It follows the existing opening through gathering, a camp, supper, founding and the first workshops. After that public route the replay suspends two shops, places a cottage and enables delegation during the delivery. The first run tried to select a reserved plank during hammer pickup. The proof now checks that invisible cargo has no hit target. One tap on the visible [plank](../../../../captures/BreadJourney/Plank.jpg) offers View. A second opens [Marta’s work](../../../../captures/BreadJourney/NeighbourTrip.jpg). Close returns to Runa with planning still delegated and no walking target. Selecting the cottage accounts for the last load. Back clears selection.

**Planner.** The replay then uses controlled orders. Compare [an unassigned sack](../../../../captures/BreadJourney/IdleOven.jpg) with [Oskar’s trip](../../../../captures/BreadJourney/IncomingFlour.jpg). A ready mill is a possible source until dispatch assigns a receiver. Compare the [timber reserve](../../../../captures/BreadJourney/ShortYard.jpg) with [one stone coming and one to send](../../../../captures/BreadJourney/StoneDue.jpg). [Suspension](../../../../captures/BreadJourney/StoppedYard.jpg) removes that claim. The first wording hid the difference between reserved and empty stores. Rechecked the reserve after correcting the label.

**Picking and recovery.** In `trace-load`, tap the [worker before collection](../../../../captures/BreadJourney/Trace2.jpg) or the [visible flour sack](../../../../captures/BreadJourney/Trace3.jpg) outside the old body radius. Both open the work card in one selection. Details → Back keeps the same person. Back again clears the card. Closing the bakery reroutes the sack. [Reloading](../../../../captures/BreadJourney/Trace5.jpg) retains its original windmill number and the new destination. Deposit clears the route. Repeated with a hand-carried sack. The simulation tests replace the original farm at the same coordinates during a return, check both deposit paths and distinguish free flour, claims and local ingredients.

**Screen review.** Inspected 1280×720, 390×844 and 844×390 scripted Mac windows. The worker panel stays at the lower left or centred above the portrait bottom edge. The site details share one bottom card and the neighbour view stays grouped. View and Cancel sit above the field kit, on the right in short landscape. The first phone replay omitted the proof joystick. Enabled it for `trace-supply` and repeated both sizes. In `dock`, checked Solo and Founded Rest, Drag and Release. The base stayed 70 logical units from the left and bottom with only the thumb moving. No physical touch, Web or independent comprehension test here.

**Checks.** Passed `dotnet run -c Release --project Tests`, focused `--claims`, and ProofMac `trace-load`, `trace-supply` and `dock` at each size. Desktop `recovery` rejected a foreign build and restored the current checkpoint. Also passed `bridge-margin`, `worker-card`, `friends`, `yard-stops`, `crew`, `food-cart`, `bread-route` and `bread-count`. The shortcut comparison and its two-role replay remain open.

### Shortcut comparison within 3.2.2–3

- [x] K1 Record loaded gate-to-gate times and test matching, quantity, invalidation, diversion, actual crossing and same-build recovery.
- [x] K2 Preview, move, cancel and confirm the span, then compare the next receipt and equal-window throughput. Preserve bridge margins and decorative roads.
- [x] K3 Replay Runa and Village with hints off at desktop and both phone sizes. Check safe movement, delegation, Back and dock anchors with game-ui-review.
- [x] K4 Match the preview outline to the chosen row, separate the previous result from the next price, and verify that cancelling as Runa restores her view and speed.
- [x] K5 Inspect both approaches above measured offers at all three window sizes.

**What changed.** Decisions 02, 11, 12, 17, 20, 24 and 27. The second span compares the last measured loaded leg with a route estimate. Eligible receipts include direct grain, flour and bread routes and returns from quarry or sawmill to hall. Unmeasured cargo keeps the ordinary guidance. The first comparable receipt records its own duration and traversal of the new deck. A change to the map can invalidate the comparison. Roads remain decorative.

**Replay.** In ProofMac `shortcut`, start River Meadow with hints off, found the village, inspect a builder’s plank while the mayor plans, return to [Runa after Cancel](../../../../captures/Economy/ShortcutStillRuna.jpg), switch to Village and leave with Back. Neither action orders work or walking. Then use a controlled two-bank quarry to compare [row 6](../../../../captures/Economy/ShortcutProposed.jpg) with row −12. Cancel preserves eight planks. Confirm leaves seven. Resume during construction, [wait for delivery](../../../../captures/Economy/ShortcutWaiting.jpg) and resume in transit. [Two stone reach the hall](../../../../captures/Economy/ShortcutMeasured.jpg) in 145 ticks versus 315 before, 8.7 versus 18.9 seconds at 1× in #622. The separate one-worker test delivers six stone versus two over the same 60 simulation seconds. No general production multiplier follows from that example.

**Screen review.** Inspected `shortcut` and `dock` at 1280×720, 390×844 and 844×390. Fixed a stale outline, a return view left over the river and a ramp hidden behind the comparison. Both approaches now fit above the bottom panel when selecting the timed span. The field kit and desktop tray remain at the bottom. The joystick base stays fixed across Solo and Founded Rest, Drag and Release in both phone layouts. Scripted Mac windows only. Physical touch, Web and independent comprehension remain untested here.

**Checks.** Passed Release Tests, focused `--bridge-walk` and desktop ProofMac `recovery` (foreign build rejected, current restored), `bridge-margin`, `bridgegain`, `firsttrip`, `space`, `crossing`, `river`, `builder-book`, `toolbar`, `trace-load`, `trace-supply`, `food-cart` and `bread-count`. Accepted on remote main in [#622](https://github.com/mortenbroesby/beyond-the-hills/pull/622) at 3743491b after a repeat of shortcut, clearance and recovery on the reviewed tree.

### Matched views within 4.1.1

- [x] V1 Capture four existing places at both scales, the four bearings and intermediate turns. Check the actual approaches, placed road and unchanged time.
- [x] V2 Present current views and a plan, then compare a proof-only trial at the same poses. Verify ordinary play stays separate.
- [x] V3 Record the owner's choice before integrating any substantial visual change.
- [x] V4 Verify the shared proof camera and both original landscape card sizes.

**Current player.** With main at 3743491b, ProofMac `places` built the row 6 crossing and a road to the turf cottage on the inhabited flat River Meadow, seed 9. The first run showed only the home firs and a card covering a landing. The revised player uses the far-bank mixed grove and the landscape camera. Reviewed [both scales](../../../../README.md#captures), all 64 images at 1280 × 720, with unchanged simulation day and tick. Both landings remain clear. Broad grey patches meet the grove, the current is bright across the pool and the road edge is regular. Compare these with the next trial. Replayed `river` and inspected both 768 × 384 `landscapes` cards. No ordinary player or simulation change. The comparison and owner selection followed this baseline.

### Ground and river trial within 4.1.1

- [x] B1 Build the alternative locally, replay the crossing and inspect matched views over the full rotation.
- [x] B2 Preserve the review patch outside Assets, restore the original shader and verify the ordinary tree is unchanged. Show the comparison for direction.

[Compare A and B](../../../../captures/MeadowPlaces/README.md). A is the reviewed tree in #623 at 6cac9e9d. The first treatment left most of the broad grey slope unchanged. The second keeps bare stone in patches. The bright flecks along the shallows are easier to see against a darker pool. Grass interrupts the verge while the road centre stays continuous. The clearing differs little. No change to tree distribution or walking. The owner later selected B. See the [combined views](../../../../captures/MeadowPlaces/Selected/README.md).

**Replay.** In an isolated checkout of 6cac9e9d, record ProofMac `places` for A. Apply [the trial](../../../../captures/MeadowPlaces/river-edge.patch) from the repository root with `git apply captures/MeadowPlaces/river-edge.patch` using the patch from this review. Rebuild ProofMac for B and use a separate output directory. Both local B builds passed `places`, `river` and `bridge-margin`. Inspected all eight bearings per place and scale for the final pair. Compared the reapplied shader byte for byte with the trial, restored the original and checked `git diff --exit-code origin/main -- Assets`. The patch lives outside Assets. No regular, Web, hardware phone, seasonal or performance acceptance in this trial.

### Repeated journeys within 5.1.1

- [x] Rounds 1 Verify opt-in, exchange, ledger, shortages, role changes, cancellation on either leg, pending work and recovery.
- [x] Rounds 2 Connect the mill card to the journal. Keep single transfers, the gift, the mill and urgent requests intact.
- [x] Rounds 3 Replay from Runa’s opening through two further paid deliveries, inspect desktop and both phone layouts, and verify recovery and the dock.
- [x] Rounds 4 Check fixed deposit and pickup positions, location-aware guidance, and Village view before returning to Runa.

**Player route.** Decisions 03, 05, 08, 16, 17, 20 and 27. In ProofMac `mill-rounds` go through Play → River Meadow → Start as Runa with hints off. Found the village, help Signe, repair the wheel, return the gift and complete the first paid batch. In Journal → River lamp → Mill story choose [Plan mill rounds in journal](../../../../captures/MillRounds/Offer.jpg). Before opting in, reaching the card takes three presses from the map. With the route active, Journal → Mill rounds takes two unless a deadline has priority. Back leaves the route active. Walking and viewing the map never transfer supplies.

**Repeat and interrupt.** Restore the choice. Set shared grain to zero and then two in this scripted shortage check. Inspect the [shortage](../../../../captures/MillRounds/Shortage.jpg). Pack one grain, stop and restart, switch to Village and return with the same grain. [Place the order](../../../../captures/MillRounds/Order.jpg), resume in progress, [collect](../../../../captures/MillRounds/ReadyAgain.jpg), [exchange](../../../../captures/MillRounds/Exchange.jpg), repeat the order and return. With [no grain left](../../../../captures/MillRounds/LastLoad.jpg), cancel and deposit separately. No second gift, free sack or extra grain. The simulation tests separately check a full pack, both ledger entries, unavailable grain after preview, cancellation while grinding, invalid agreements and both directions of ownership.

**Screen review.** Inspected 390×844, 844×390 and 1280×720 Mac players. Fixed a misleading hall destination and separated the deposit and pickup positions. The bottom card expands upward with Back and the pack at its foot. The journal keeps the next step above mail. The dock disappears while reading. In `dock`, inspected Solo and Founded Rest, Drag and Release at both phone sizes. The base stays at the lower left, the thumb moves and returns. Scripted inputs, no independent comprehension, physical device or Web test.

**Checks.** Passed `dotnet run -c Release --project Tests` and focused `--mill-rounds`. ProofMac passed `mill-rounds` and `dock` at all three window sizes, plus desktop `recovery` (foreign rejected, current restored), `millstory`, `mill-yard`, `today`, `mail`, `solo-trails`, `role-tab` and `bridge-margin`.

### Smith friendship and apprenticeship within 5.1.2

- [x] Smith 1 Exercise return visits and independent gear custody, teaching, role changes, staffing, a measured firing, exclusions and recovery.
- [x] Smith 2 Give Sindre a conversation and explain the named learner's effect at the hall and forge without displacing existing controls.
- [x] Smith 3 Play from River Meadow, check the handoff and a working forge, inspect the desktop and phone layouts with game-ui-review and rerun the order and furnace checks.

**Decisions 03, 05, 08, 14–17, 19, 20 and 27.** From Play with hints off in River Meadow, Runa [met Sindre](../../../../captures/SmithLesson/Introduction.jpg), backed out without committing, asked about his first winter, saved, fished, cooked, slept and [returned](../../../../captures/SmithLesson/Return.jpg). After founding she [offered the lesson](../../../../captures/SmithLesson/Lesson.jpg) to [Erik](../../../../captures/SmithLesson/Learner.jpg) at the completed hall. Village view retained the learner without unlocking Metalworking. The replay then supplies the study points, planks, ore and charcoal separately. After buying the study and building a forge, the batch command sent Erik to [smelt iron](../../../../captures/SmithLesson/Forge.jpg). Restoring the active charge delivered one iron to the hall.

**Checks.** Release `dotnet run -c Release --project Tests` and focused `--smith-lesson` passed. A matched unpowered charge went from 120 to 108 base ticks, using two ore and one charcoal in both cases. Kiln time stayed at 120. ProofMac `smith-lesson` and `dock` passed at 1280×720, 390×844 and 844×390. Reviewed the full conversation and inspector with game-ui-review. The phone joystick base stayed anchored at lower left during rest, drag and release before and after founding. These are packaged Mac windows. Physical touch and Web remain untested here.

Desktop `recovery` rejected a foreign build and restored the current save. `smith-order`, `forge`, `furnace-contacts`, `copper`, `village-copper`, `role-tab`, `mill-rounds` and `bridge-margin` passed. The discovered crop and family helped on the trail remain open in 5.1.2.

### Mosgrim’s turnips within 5.1.2

- [x] Crop 1 Check discovery, interrupted and completed hand sowing, field permissions, seed cost, timing, delivery and restore.
- [x] Crop 2 Explain the handoff at the red door, expose the learned field order and show the turnips through harvesting.
- [x] Crop 3 Replay the discovery through village delivery, review all three layouts with game-ui-review and regress existing field and shop play.

**Decisions 05, 15, 16, 19, 20 and 27.** ProofMac `ember-turnips` starts with Play → River Meadow → Start as Runa, hints off. Establish the hall, stop fishing, take the gem mine walk, mine quartz and [buy Ember turnips](../../../../captures/EmberTurnips/Receipt.jpg). Neither buying nor previewing enables field planting. In Actions → Tools → Sow → Crops, [choose the starred turnip](../../../../captures/EmberTurnips/Varieties.jpg), [plant it](../../../../captures/EmberTurnips/Demonstrate.jpg), reload and switch roles. [Fields](../../../../captures/EmberTurnips/Fields.jpg) now offers five crops. Confirm [one plot for one round](../../../../captures/EmberTurnips/Plan.jpg). Erik [digs the roots](../../../../captures/EmberTurnips/Ripe.jpg) and [lifts the basket](../../../../captures/EmberTurnips/Basket.jpg). Save in transit, restore and receive one serving and one mixed seed. [The field](../../../../captures/EmberTurnips/Taught.jpg) retains its variety.

The replay sets four village coins, positions Runa by the seam and near the door, then uses the shop controls. It sets eight planks for the farm, places it through the simulation and advances construction. The transfer and growth use real inventories, the normal field order and the actual farmer. The full Release Tests suite and focused `--gem-mine` and `--root-crops` passed. Tests include pre-founding hand sowing, walking away, personal starts, ordinary turnips, invalid saves, salvage, 300 base growth ticks, basket custody and supper.

**Player review.** Packaged Mac `ember-turnips` and `dock` passed at 1280×720, 390×844 and 844×390. Reviewed the receipt, garden, farm, order and restored count with game-ui-review. The crop controls stay in the bottom garden tray and the farm inspector. The phone joystick base stays at lower left through idle, drag and release before and after founding. Checked the basket against both palms at 45° intervals through a full turn. Desktop `recovery`, `red-door`, `map-dungeon`, `roots`, `crops`, `carrot-lift`, `potato-lift`, `role-tab` and `bridge-margin` passed, including foreign-build rejection. Web and physical phones untested here. The family helped on the trail remains open in 5.1.2.

### The orchard family within 5.1.2

- [x] Family 1 Test voluntary pack payment, stable identities through founding, square timing, ordinary visitors, valid recovery, shortages and departure.
- [x] Family 2 Connect the orchard and square through the named cousins and show what changed after the decision.
- [x] Family 3 Play from the village start with hints off through help, role change, shelter, admission and reload. Review desktop and both phone layouts with game-ui-review and replay the existing family routes.

**From Runa to the planner and back.** Run `trail-family` in the packaged Mac proof player. From the public Normal village start with hints off, follow rumour five to the [orchard](../../../../captures/TrailFamily/Orchard.jpg). Taking the seedling and [leaving the conversation](../../../../captures/TrailFamily/BrokenCart.jpg) preserved Runa’s log. On returning, giving the log [put Maja and Oskar on the road](../../../../captures/TrailFamily/Road.jpg). Reopening the save as planner and advancing to the next morning brought [that same pair](../../../../captures/TrailFamily/FamilyOffer.jpg) to the square. [Shelter](../../../../captures/TrailFamily/FamilyShelter.jpg) left the population at six. After a reload, offering a home raised it to eight. Follow [the cousins](../../../../captures/TrailFamily/NewNeighbours.jpg) to cottage four, [reload there](../../../../captures/TrailFamily/SettledAgain.jpg) and read [Runa’s journal](../../../../captures/TrailFamily/Remembered.jpg).

The replay advances the simulation for travel and dawn. After the cousins meet at their door it adds two stones and one plank to separate packs to check custody on reload. These are test supplies. The focused Release Tests run with `--trail-family` and the full suite passed. Tests include founding after the repair, no borrowing from village stock, insufficient meals or beds, a single shelter extension, farewell, timeout and twelve seeds keeping Signe and Nils distinct.

**Player review.** Packaged Mac `trail-family` and `dock` passed at 1280×720, 390×844 and 844×390. Reviewed the screens with game-ui-review. Both choices fit the rumour card. The phone joystick stays anchored at lower left through rest, drag and release before and after founding. Desktop `recovery` rejected a foreign build and restored the current save. `seven-places`, `travelling-family`, `personal-welcome`, `role-tab`, `smith-lesson`, `ember-turnips`, `red-door` and `bridge-margin` passed. Web and physical devices were untested in this slice. Together with #627 and #631 this completes 5.1.2. The harbour, pass and return journey remain open in 5.1.3.

### Harbour and pass within 5.1.3

- [x] Harbour 1 Test both openings, known banks, water clearance, pending and completed spans, sauna conflicts, separate personal repairs and same-build recovery.
- [x] Harbour 2 Carry one log by skiff. Check cancellation before launch, pause, midstream restore, role change, a full pack, single receipt and an empty return.
- [x] Harbour 3 Show the two repair choices, cost and crossing implications, cargo and travel from the world. Review the skiff at eight bearings and controls at three sizes.
- [x] Harbour 4 Follow a timber load from collection to use. Compare elapsed time and storage pressure with walking. Demonstrate fishing and trade traffic.
- [x] Pass 1 Open a mountain pass by choice and show its effects on connected trade.
- [x] Pass 2 Return with village-made equipment, lodging, transport and a companion. Verify in play after handoff and recovery.

**Harbour 1–2 simulation evidence.** Run `dotnet run -c Release --project Tests -- --harbour`. The two openings and both terrain choices passed. On seed 9 Runa walked to (7,16) and (16,31). The tests pay one personal log per landing, hold the hall balance steady during repair, reserve both ends and check the same legal bridge suggestion before and after. No current bridge site fits the bend. The test injects spans and pending orders on rows 14, 22 and 33 to exercise the two-tile margins and channel independently of the straight-reach filter. It checks sauna conflicts in both orders.

Both directions sample the pointed hull against the river at each of 201 positions. The 200-tick trip carried a freshly cut log, including its seed, through a zero-time step and same-build recovery halfway along. The village run changed roles mid-trip. A full pack left cargo aboard. One receipt and an empty return passed. Invalid duration, overload, lost repairs and occupied banks failed validation. The tests supply the second repair log and fresh timber. The player controls, actual skiff views, traffic and walking comparison are still open. No player acceptance claimed for 5.1.3.

#### Harbour 3 checks

- [x] Shore 1 Connect outdoor Actions and both shore selections to explicit walks, repairs, staging, launch and receipt. Preserve fishing and safe cancellation.
- [x] Shore 2 Show the landings, painted skiff and real timber through sailing, reload, receipt and return. Inspect eight bearings.
- [x] Shore 3 Play from public starts with hints off. Inspect desktop, portrait and short landscape, steering and recovery. Replay ordinary fishing and bridge clearance.

**Harbour 3 journey.** Run `harbour` and `solo-harbour` in the packaged Mac proof player. Start through Play → River Meadow → Normal with hints off. In the village choose “I’ll build” and switch to Runa. The solo replay skips the opening film. Open [Actions](../../../../captures/Harbour/Actions.jpg) → [Harbour](../../../../captures/Harbour/Survey.jpg), walk to Willows, [select the bank](../../../../captures/Harbour/Bank.jpg), cancel, reopen it and walk to Bend. Both visits left the starting log in Runa’s pack. [Repair Bend](../../../../captures/Harbour/Repair.jpg) first. Walking back to Willows shows [the shortage](../../../../captures/Harbour/Short.jpg).

The replay adds two test logs here, then uses the real controls and inventory for the second repair, return walk, [load](../../../../captures/Harbour/Loaded.jpg), withdrawal and reload of timber. It advances the ordinary simulation for walks and travel, frames the shore for inspection and restores [midstream](../../../../captures/Harbour/Midstream.jpg) after 100 ticks. The earlier run used Take over. With direct control Runa waits for the next order. [Arrival](../../../../captures/Harbour/Arrived.jpg), [receipt](../../../../captures/Harbour/Receipt.jpg), the [empty return](../../../../captures/Harbour/Empty.jpg) and [mooring](../../../../captures/Harbour/Return.jpg) check the same trip. The village run also switches roles before a further save and restore. Both starts finish by casting at the repaired bank. The supplied logs and camera framing are test setup. This does not measure walking against shipping.

**Rendering and clearance.** At first, the arrival timer sent the model to the opposite end while at rest. The player now checks the actual hull row, water and visible log against both landings and both midpoints. Reviewed every 45° at midstream. A foreground tree can briefly obscure part of the hull at 180°. The skiff uses the original clinker model, the sawmill log and the normal water plane. Visible boards and rope distinguish the landing from ordinary shore. Payment restores the missing boards. A sauna deck or a bridge approach hides the conflicting landing. Focused Release Tests `--harbour` and the full suite passed.

**Player review.** Packaged Mac `harbour`, `solo-harbour` and `dock` passed at 1280×720, 390×844 and 844×390. Reviewed the full screens with game-ui-review. The shore action stays on the selection tray. The lower-right harbour card leaves the berth above it in portrait and to its left in wider views. The mobile steering base stays at lower left through rest, drag and release before and after founding. The linked captures are from the same portrait village run. Desktop `recovery` rejected a foreign build and restored the current save. `reeling`, `bridge-margin`, `actions`, `skiff-flat` and `role-tab` passed. Web and physical devices were untested. Harbour 4 and both pass checks remain open in 5.1.3.

#### Harbour 4 · A matched timber delivery

- [x] Freight 1 Fork before a real cut, use one empty mill and match both walks and the final handoff.
- [x] Freight 2 Verify single custody, seed and output. Record time to delivery and production, occupied storage and waits from the packaged player. Keep fishing and trade traffic open.

- [x] Freight 3 Test and correct the stale sawmill shortage after a personal delivery. Verify the immediate heading, stop, rack, pack and crew on both routes in three layouts.

**Matched player replay.** Run `-valleyScenario freight` with `ValleyBuild.ProofMac`. Start through Play → River Meadow → Normal → Start with a village → I’ll build. Switch to Runa, survey both landings and repair Bend. Setup supplies the second repair log, registers an empty completed sawmill on a legal plot at (4,13), orders planting with a village seed at fine-grid (31,59) and lets the fir ripen for 900 ticks. Save at Bend before the cut and restore that same checkpoint for each trip. The replay frames the targets, advances in 0.05 s steps, orders the last walk to the mill gate through the simulation and selects the mill for the ordinary Deliver log control. Menu reading time is excluded.

| Time from Cut fir, in simulation ticks | Walk | Skiff |
| --- | ---: | ---: |
| Fir in pack | 34 | 34 |
| Log received at mill | 147 | 262 |
| Two finished planks | 364 | 479 |
| Ticks carrying one log in pack | 113 | 28 |
| Ticks with the one cargo space occupied | 0 | 200 |
| Ticks Runa waited at Willows | 0 | 115 |

Runa walked the same banks in both runs. The skiff freed her pack for the 85-tick walk between landings but she waited 115 ticks (6.9 seconds at 1× in #646) for it. The mill took a further 217 ticks to staff and finish the order either way. One freed slot can matter for another pickup. These measurements show no speed advantage for one person handling both ends. They do not measure separate carriers, other loads or the cost of returning the boat.

[Same fir](../../../../captures/Freight/WalkFir.jpg) · [Walk](../../../../captures/Freight/WalkLoad.jpg) · [Load](../../../../captures/Freight/SkiffLoad.jpg) · [Willows](../../../../captures/Freight/SkiffBank.jpg) · [Gate](../../../../captures/Freight/SkiffGate.jpg) · [Receipt](../../../../captures/Freight/SkiffReceipt.jpg) · [Sawyer](../../../../captures/Freight/SkiffSaw.jpg) · [Planks](../../../../captures/Freight/SkiffPlanks.jpg)

**Verification.** The new rack check failed on the old heading. After the fix, the full Release suite passed. In both runs the empty mill stopped for logs, then showed “Log received”, one log ready to cut and an empty pack immediately on delivery. The missing-log stop cleared without losing the recorded wait. A full output store still blocked the mill in the rack test. The replay checked the sawyer at the lever, one returned seed and two planks produced. Runa resumed fishing by the bank while the mill worked.

Packaged Mac freight and dock passed at 1280×720, 390×844 and 844×390. Reviewed the full screens with game-ui-review. The receipt tray leaves the sawmill visible and the mobile stick stays anchored at rest, through a drag and on release before and after founding. Desktop recovery rejected the foreign build and restored the current save. Workshop and yard stops, rack transfers, saw feed and bridge margin passed. Web and physical devices were untested. Fishing and trade traffic remain open in Harbour 4.

#### Harbour 4 · Fishing and market traffic

- [x] Traffic 1 Test both directions, both openings, one catch, the shared cart lot, full storage, refusal, pause, recovery and custody through the final delivery.
- [x] Traffic 2 Implement explicit net and trade orders, automatic returns, single collection and checkpoint validation.
- [x] Traffic 3 Show the orders and returning loads. Verify both jobs from public starts, compare eight bearings and review three screen sizes including steering. Record remaining pass work.
- [x] Traffic 4 Show the spent lot remotely. Replay ordinary cart visits after any outstanding catch, then inspect the journal after the skiff purchase in each layout.

**Simulation.** `dotnet run -c Release --project Tests -- --harbour` and the full Release suite passed. Seed 9 covered both openings and both terrain choices, sailing in opposite directions. The single hull takes 200 ticks out and 200 back. The tests interrupt a net run with a role change, retain a log through midstream restore, refuse a double dispatch, carry food home, hold both boards aboard for a full pack and confirm “Sold” at the cart. The last-call case launched at 18:30 and collected after closing. A closed market left the log intact. Malformed loads, missing sale and stalled outward legs failed validation.

**Player journey.** Run `river-orders` and `solo-orders` in the packaged Mac proof player. Each starts River Meadow on Normal with hints off. In Village choose “I’ll build” and switch to Runa. The solo replay skips the film. Follow the previous harbour survey and repair route. Supply two test logs after the shortage, one for the second repair and one for the trade. Take back the staged log and leave without spending. Open Actions → Harbour at Bend and choose [Send fishing](../../../../captures/RiverOrders/Net.jpg). In #653, after 100 ticks (six seconds at 1×) the [return timer](../../../../captures/RiverOrders/Fishing.jpg) read 18 seconds. Restore halfway back with [one catch](../../../../captures/RiverOrders/Fish.jpg). Runa may have a shore catch of her own to finish delivering. Walk back and [carry the boat’s fish home](../../../../captures/RiverOrders/FishHome.jpg) or [take it for camp](../../../../captures/RiverOrders/solo-orders844.jpg).

Advance to day 3 at 07:00 with idle help suppressed during the skip. Walk back as needed. Load one log and [trade for Yrsa’s planks](../../../../captures/RiverOrders/Offer.jpg). Restore halfway out and verify the [two planks](../../../../captures/RiverOrders/Boards.jpg) on return. [Collect both](../../../../captures/RiverOrders/BoardsHome.jpg) and reload to verify the pack and spent lot. The exchange occurs at the opposite landing. The cart stays at its usual market location. No passengers or additional merchant characters ride the skiff.

**Screen review.** ProofMac at 1280×720, 390×844 and 844×390, using the existing proof button handlers and camera framing. The [desktop](../../../../captures/RiverOrders/river-orders1280.jpg) and [short landscape](../../../../captures/RiverOrders/river-orders844.jpg) cards sit at the lower right, leaving the boat to the left. The portrait card sits below the berth. Back and both dispatch choices stay together. Checked the cargo at 45° intervals. [A tree partially screens the boat at 180°](../../../../captures/RiverOrders/Fish180.jpg) halfway down the reach. The berth, collection controls and other views stay clear. Mobile steering stayed at the lower-left safe edge during rest, drag and release both before and after founding in the dock replay.

**Market follow-up.** The cart replay originally pressed a disabled Walk while Runa carried a catch. It now waits for delivery. The journal used to list every lot identically from a distance. After the skiff sale and reload, the [portrait](../../../../captures/RiverOrders/Sold390.jpg), [landscape](../../../../captures/RiverOrders/Sold844.jpg) and [desktop](../../../../captures/RiverOrders/Sold1280.jpg) pages mark only the boards sold. Other lots and the walk remain on the journal page. The final build passed both river orders and cart-day in all three layouts. Before the journal adjustment, dock passed all three sizes. Desktop harbour, solo-harbour, reeling, freight, bridge-margin and recovery passed, including foreign-build rejection. Web and physical devices were untested. This completes Harbour 4. Pass 1 and Pass 2 remain open in 5.1.3.

#### Rowan Pass · Pass 1

- [x] Ridge 1 Test both openings, deferred and local payment, founding, blocked access, matched merchant dispatches, daily settlement, reserve, cancellation and recovery.
- [x] Ridge 2 Connect the surveyed route and persist the dispatch choice without changing the existing groundwork.
- [x] Ridge 3 Replay the trail and trade in the packaged player. Check the offers, countdown, skiff clock correction and anchored controls in three layouts. Record the remaining return journey.
- [x] Ridge 4 Follow the world action at the trail end through leave, reopen, pay, reload and inspect. Check anchoring beside the phone controls.

**Simulation.** `dotnet run -c Release --project Tests -- --rowan-pass` passed, as did the full Release suite after the larger hall in #652. Checked the tower-to-pass path on seeds 0–11 and both openings and terrain choices on seed 9. Arriving with no log, surveying, walking, leaving and inspecting remotely spent nothing. The pass stayed open through founding. An obstructed trail left an existing relay order unchanged and sent the next order by road. Cancellation, supper reserve, the daily limit, role changes and recovery passed. The full suite caught an early coordinate lookup on maps without a tower. Coordinates are now requested only for the surveyed trail or its discovery.

**Player journey.** Run `solo-pass` and `rowan-pass` in the packaged Mac proof player on Normal with hints off. Start as Runa (skip the film) or start with a village, choose “I’ll build” and switch to Runa. Open Journal → River lamp → Explore rumours and turn to the last lead. Walk to the [tower](../../../../captures/RowanPass/Tower.jpg), select it, [survey](../../../../captures/RowanPass/Survey.jpg) and walk to the far end. [Inspect pass](../../../../captures/RowanPass/Trail.jpg) opens the [price and choice](../../../../captures/RowanPass/Choice.jpg). Leave with the starting log. Restore, inspect again, pay one pack log, reload and inspect the [marked route](../../../../captures/RowanPass/Marked.jpg). This opens a trade route on the existing ground. The watchtower and inspection card identify the route. No new terrain or physical sign model was added.

**Matched pickup.** For the trade comparison only, the village replay installs a legal span, reveals the map and supplies river notes, research, millwrights, eight planks, four stone and twelve loaves before forking. Both branches switch to Village, open the trading post through the proof helper and use Offers to promise two planks for one stone. In the #653 recording, after 12 seconds at 1× the [ordinary road](../../../../captures/RowanPass/OldRoad.jpg) still has [12 seconds left](../../../../captures/RowanPass/OldHalf.jpg). The [relay](../../../../captures/RowanPass/Relay.jpg) resumes [halfway](../../../../captures/RowanPass/RelayHalf.jpg) after a second restore and [settles](../../../../captures/RowanPass/Receipt.jpg) at 12 seconds. The route and receipt use the existing merchant simulation.

**Screen review.** Inspected the local action, confirmation, leaving, reopening and both offer states in game-ui-review. In [desktop Village](../../../../captures/RowanPass/rowan-pass1280.jpg) the nearby card sits directly above the right end of the centred controls. On [short landscape](../../../../captures/RowanPass/rowan-pass844.jpg) and portrait it clears Gather. Solo uses the compass in the existing action slot at [390×844](../../../../captures/RowanPass/solo-pass390.jpg), [844×390](../../../../captures/RowanPass/solo-pass844.jpg) and [1280×720](../../../../captures/RowanPass/solo-pass1280.jpg). Trees can screen Runa at some bearings. The action stays readable. Dock passed all three screen sizes. The mobile stick stayed on the lower-left safe edge through rest, drag and release before and after founding.

**Trade clocks before the pace change.** See [current timing](../../ease-valley-time/design.md). The previous harbour card divided by the simulation frequency without allowing for the 5/6 clock. The corrected [net](../../../../captures/RiverOrders/Net.jpg) and [trade](../../../../captures/RiverOrders/Offer.jpg) forecasts read 24 seconds at 1×. The [timer](../../../../captures/RiverOrders/Fishing.jpg) reads 18 after 100 ticks. One-way freight takes 12. The previous comparison retains its tick counts. Running with an empty slot for 85 ticks represents 5.1 seconds at 1×.

**Regression checks.** Packaged Mac on the larger hall base passed 20 runs including the two pass journeys, river-orders and dock at the three sizes above, solo-orders in portrait, and desktop seven-places, trail-family, offers, harbour, bridge-margin, freight and recovery. The recovery replay rejected a foreign build and restored the current checkpoint. Web and hardware phones were untested. Pass 2 remains open.

### Equipped return · Pass 2

- [x] Return 1 Implement and test invitation, separate routes, safe recall, signing, homecoming and checkpoint rules in the simulation.
- [x] Return 2 Offer the named walk, early return and joint signing in the pass card. Show the signers on revisiting.
- [x] Return 3 Play the prepared return with lodging, freight, hall crafting, role handoff and recovery. Inspect both openings, phone orientations, desktop and movement controls.

**Return 1 · simulation.** Run `dotnet run -c Release --project Tests -- --rowan-pass`. On Normal seed 9 Runa surveyed the tower, opened the pass, came back to the hall and made a hammer with supplied village planks. The paired walk passed uninterrupted and through a role change and checkpoint. The neighbour has up to 1,300 ticks, including a 12-tick head start for Runa. The offer reserves walking time home before night. Tests cover refusal, cancellation, route loss, expiry, an unequipped hammer, signing once, homecoming and persistent credit. Review reproduced a manual staffing conflict. Both legs now exclude the guest from appointments and reject a save with conflicting work or a missing next step. Player controls and the combined journey remain open.

- [x] Return 3a Protect an early arrival from idle reassignment in either role. Verify the wait, cancellation and resumption of the idle clock before accepting Return 3.

**Early arrival.** The first solo replay reached the marker ahead of Marta. The rumour card stops time. [Wait on map](../../../../captures/RowanPass/Wait.jpg) closes it so Marta can arrive. That exposed another interruption. After 160 idle ticks Runa left to fish. The new `--rowan-pass` test reproduced Fishing, then passed with the rendezvous counted as occupied time. Both roles keep the guest timer running, and cancellation restores the idle clock on the next tick. The full Release suite passed.

### Equipped return · player acceptance

**Steps.** Run the packaged ProofMac player with `-valleyScenario solo-return` or `-valleyScenario return-walk` and a separate `-valleyProof` directory. Start River Meadow with hints off, alone or with a village. Repair both landings and send the skiff fishing, then trade a log for two planks on market day. Open Rowan Pass. Found the village if needed. Spend [the night at the Lantern](../../../../captures/RowanPass/Bed.jpg). The next morning [craft a hammer](../../../../captures/RowanPass/Hammer.jpg) at the hall. Both planks come from the skiff via Runa’s pack. Hall stock stays unchanged.

**Choices.** At the hall, open Journal → River lamp → Explore rumours and find Rowan Pass. [Close, walk alone or invite Marta](../../../../captures/RowanPass/Invite.jpg). Only the invitation sends [both travellers](../../../../captures/RowanPass/Pair.jpg). Change roles, save, restore the same neighbour and timer, then [send her home](../../../../captures/RowanPass/Recall.jpg) or rejoin her. On the solo branch Runa runs ahead via a waypoint. Wait on the map, [meet at the pass](../../../../captures/RowanPass/Together45.jpg), [sign](../../../../captures/RowanPass/Sign.jpg), save again and return to the hall. The journal [remembers both names](../../../../captures/RowanPass/Signed.jpg). The hammer stays equipped.

**Scope.** The proof drives player actions and advances the clock. It supplies two logs for the second repair and shipment and one for the marker. It walks directly to the watchtower, inn and hall, opens the inn and pack panels and orders the solo hall by simulation command. The skiff carries freight. Runa walks. The marker is recorded in the pass card. No new terrain model.

**Review.** Packaged Mac checks at 390×844, [844×390](../../../../captures/RowanPass/return-walk844.jpg) and [1280×720](../../../../captures/RowanPass/return-walk1280.jpg) passed from both openings. [Waiting](../../../../captures/RowanPass/solo-return844.jpg) and [returning](../../../../captures/RowanPass/solo-return1280.jpg) keep controls inside the card. The pass action sits above the field kit. Trees can screen one walker from some of the eight tested bearings. Free rotation reveals the pair. In `dock`, the mobile steering base stays at lower left through rest, drag and release before and after founding. No hardware phone or Web run in this slice. This completes 5.1.3 and story 5.1 together with the prior mill, smith, crop, family, harbour and pass checks. The six discovery journeys remain open.

### Stone circle · 5.2.1 and 5.2.2

- [x] Circle 1 Derive the local seven-day reading from the calendar. Remember and validate one gift day across both outcomes, both calendars and season boundaries.
- [x] Circle 2 Show a seasonal clue, a local reading, the two original gifts and a way back after either choice. Preserve Back and support leaving empty-handed. Open the circle and pass by kind from the local action.
- [x] Circle 3 Walk away, compare choices from a shared checkpoint, replay across a season and inspect phone portrait, landscape and desktop. Keep the parent tasks open for the other five places.

**Circle 1.** `dotnet run -c Release --project Tests -- --stone-circle` compared 448 local readings with the actual daily weather over 112 days, both openings and both calendars. Tested a full pack, a charted horizon, mutually exclusive gifts, later seasons and missing, future and unearned choice dates. Full Release tests passed. The seven days start tomorrow. The reading describes the first rain or snow or seven clear days. The carving uses the existing stone ring and weather.

**Circle 2–3.** In packaged Mac ProofMac run `-valleyScenario solo-circle` and `-valleyScenario stone-circle` with separate `-valleyProof` directories. Choose Normal, hints off. In Journal → River lamp → Explore rumours find the carved pine. [Walk there](../../../../captures/StoneCircle/Ring.jpg) and [read the carving](../../../../captures/StoneCircle/Choice.jpg). Leave empty-handed, walk home, come back and fork the same checkpoint. Take one pack stone without opening new land or lift the mist without receiving a stone. On each branch walk back, advance the actual simulation in a batch to summer, save, reload, [follow the clue again](../../../../captures/StoneCircle/MistTrail.jpg) and compare [stone](../../../../captures/StoneCircle/StoneSummer.jpg) with [sight](../../../../captures/StoneCircle/MistSummer.jpg). Rain tomorrow became seven clear days. Neither gift could be taken again. The proof uses a direct home walking order and suppresses automatic help while the season advances.

**Screen review.** Both starts and `dock` passed at 390×844, [844×390](../../../../captures/StoneCircle/stone-circle844.jpg) and [1280×720](../../../../captures/StoneCircle/solo-circle1280.jpg). Read carving stays in or just above the field kit. The phone joystick base stays at lower left through rest, drag and release before and after founding. No hardware phone or Web run here. The other five places remain open under both 5.2 tasks.

### Violet Wood · 5.2.1 and 5.2.2

- [x] Wood 1 Add the eighth lead, route and checkpoint tests. Compare seeds, ordinary herbs and studied herbs through real harvesting, transport and delivery.
- [x] Wood 2 Dress the clearing using existing plants and trees. Offer inspection, leaving and both choices from the world and journal. Show the correct crop amounts.
- [x] Wood 3 Check both starts and outcomes through season change and recovery, inspect all bearings and verify controls on desktop and both phone layouts.

**Wood 1.** Run `dotnet run -c Release --project Tests -- --herb-wood`. Follow the same seed 9 route from both openings and fork before choosing. Compare seeds immediately at planting, pickup and delivery because other villagers also use the seed stock as the herbs grow. After a reload in transit, the hall gets one seed plus one remedy with gathered seeds or two remedies with study. The solo visit survives founding. The same unexplored map is valid without a claim and rejected with one. The full suite walked 192 legs across eight destinations, both difficulties, four seeds and three openings.

**Wood 2–3.** In Unity 6000.3.31f1 ProofMac run `solo-wood` and `violet-wood` at 390×844, 844×390 and 1280×720. Start fresh on Normal with hints off. In Journal → River lamp → Explore rumours find Among the firs. Walk to [the clearing](../../../../captures/VioletWood/Clearing.jpg), [inspect and leave](../../../../captures/VioletWood/Choice.jpg), go home and return. Replay both actions from that checkpoint. After a summer reload, follow [the seed record](../../../../captures/VioletWood/SeedsTrail.jpg) or [the lesson](../../../../captures/VioletWood/StudyTrail.jpg) back. Compare [bare stalks](../../../../captures/VioletWood/SeedsSummer.jpg) and [intact flowers](../../../../captures/VioletWood/StudySummer.jpg). No second reward. Inspect the return at [0°](../../../../captures/VioletWood/Wood0.jpg), [45°](../../../../captures/VioletWood/Wood45.jpg), [90°](../../../../captures/VioletWood/Wood90.jpg), [135°](../../../../captures/VioletWood/Wood135.jpg), [180°](../../../../captures/VioletWood/Wood180.jpg), [225°](../../../../captures/VioletWood/Wood225.jpg), [270°](../../../../captures/VioletWood/Wood270.jpg) and [315°](../../../../captures/VioletWood/Wood315.jpg).

The action sits along the right side of the control bar and choices inside the journal. Check `dock` at each size, comparing Solo and Founded Rest, Drag and Release. The phone stick stays at lower left as its knob moves. Desktop uses the mouse layout. These are packaged player action replays and simulated phone viewports. No physical phone or Web run. Four destinations remain for 5.2.

### Reedbank · 5.2.1 and 5.2.2

- [x] Nets 1 Verify a reachable fishing bank and reserve its hut against bridges. Exercise both rewards, casts and custody through recovery.
- [x] Nets 2 Bring the Netters to the bank with the existing fisher hut and cast. Offer the journal, local conversation, leaving and return.
- [x] Nets 3 Replay both openings and outcomes through summer on desktop and phone layouts. Inspect the shore from eight bearings and recheck bridge clearance.
- [x] Nets 2a Correct the obscured approach observed at 45° and 90° in the first portrait proof. Compare all eight bearings again.

**Nets 1.** Run `dotnet run -c Release --project Tests -- --netters`. The Netters' hut occupies a three-tile yard centred at row 50. Of nine straight bridge channels, rows 47–53 fail placement and restore. Rows 46 and 54 pass. Hiding the hut does not open its row. From both starts compare shore fishing before and after the knot at skill 0 through 3. A neighbour can fish during Runa's return, so every delivery is checked against the carriers who actually arrived that tick. A saved fish remains in transit until the hall receives it. Solo supplies, founding, invalid dates and undiscovered claims are checked separately. The full suite walked 216 legs across nine destinations.

**Nets 2–3.** In Unity 6000.3.31f1 ProofMac run `netters` and `solo-netters`. From Normal with hints off, follow Journal → River lamp → Explore rumours → The silver herring. At [the hut](../../../../captures/Reedbank/Hut.jpg) [inspect both offers](../../../../captures/Reedbank/Choice.jpg), leave and return. Replay the same save twice. Reload [the catch](../../../../captures/Reedbank/Fish.jpg) and finish the delivery, or take the lesson and [cast beside the hut](../../../../captures/Reedbank/Cast.jpg). After reloading the gift, the village replay follows Runa at least four tiles down the path while carrying the fish. The final summer cast uses the shore command directly. Reload in summer and follow [the supper record](../../../../captures/Reedbank/FishTrail.jpg) or [the knot record](../../../../captures/Reedbank/KnotTrail.jpg). Check the same choice at the hut and no repeat gift.

**Nets 2a.** Revisit the riverbank at [0°](../../../../captures/Reedbank/Reedbank0.jpg), [45°](../../../../captures/Reedbank/Reedbank45.jpg), [90°](../../../../captures/Reedbank/Reedbank90.jpg), [135°](../../../../captures/Reedbank/Reedbank135.jpg), [180°](../../../../captures/Reedbank/Reedbank180.jpg), [225°](../../../../captures/Reedbank/Reedbank225.jpg), [270°](../../../../captures/Reedbank/Reedbank270.jpg), [315°](../../../../captures/Reedbank/Reedbank315.jpg). Compare the roofline and the approach through the firs. A first portrait trial obscured the hut at 45° and 90°. The final clearing leaves the roof identifiable without changing harvestable trees. The action stays beside the field kit. The phone joystick stays at lower left through rest, drag and release before and after founding in `dock`. Check all three scenarios at 390×844, 844×390 and 1280×720. Phone dimensions are simulated. No hardware phone or Web run. Three destinations remain in 5.2.

### Alder Ford · 5.2.1 and 5.2.2

- [x] Ford 1 Verify the reach, two-tile margin, paid repair and salvage, crossing, ordinary rebuilding, founding and invalid saves.
- [x] Ford 2 Show surviving timbers and a permanent bank stone. Support inspecting, leaving, choosing and revisiting from the bank and journal.
- [x] Ford 3 Replay both outcomes and summer returns in both openings at desktop and both phone dimensions. Inspect eight bearings and bridge placement again.

**Ford 1.** Run `dotnet run -c Release --project Tests -- --alder-ford`. On row −41 the near ramp is at x=3 and the far ramp at x=11. For each kind of building and all four orientations, count whole tiles between yard and deck along both axes. Repeat after restoring the bridge. Check a full pack, empty pack, blocked ramp, remote visit, unknown choice, unearned claim, missing or duplicate deck and invalid dates. In an isolated footprint test a three-row tent stored as a suspended hall fits where the four-row hall would not. That test bypasses the slope at this site. Travel to the far bank and back, found after either decision, and build an ordinary bridge after salvage. The full suite walked 240 legs across ten landmarks.

**Ford 2–3.** In Unity 6000.3.31f1 ProofMac run `solo-ford` and `alder-ford` from the two fresh Normal openings, hints off. In Journal → River lamp → Explore rumours follow The broken span. Inspect [the gap](../../../../captures/AlderFord/Broken.jpg) and [the plank shortage](../../../../captures/AlderFord/Shortage.jpg). Leave for later. Advance to day three and [trade the starting log for two boards](../../../../captures/AlderFord/Market.jpg). Walk back. From [the same checkpoint](../../../../captures/AlderFord/Choice.jpg) compare [salvage](../../../../captures/AlderFord/Salvaged.jpg) with [repair](../../../../captures/AlderFord/Repaired.jpg). The pack ends with three or one. Save [midway across](../../../../captures/AlderFord/Crossing.jpg) and resume to [the far bank](../../../../captures/AlderFord/Across.jpg). Return using the journal after the season changes and check both records, [salvage](../../../../captures/AlderFord/SalvageTrail.jpg) and [repair](../../../../captures/AlderFord/RepairTrail.jpg). Neither offers the reward twice.

**Views.** Compare [0°](../../../../captures/AlderFord/Span0.jpg), [45°](../../../../captures/AlderFord/Span45.jpg), [90°](../../../../captures/AlderFord/Span90.jpg), [135°](../../../../captures/AlderFord/Span135.jpg), [180°](../../../../captures/AlderFord/Span180.jpg), [225°](../../../../captures/AlderFord/Span225.jpg), [270°](../../../../captures/AlderFord/Span270.jpg), [315°](../../../../captures/AlderFord/Span315.jpg). At 390×844, 844×390 and 1280×720 check the action beside the field kit, centred choices and the two-tile warning in `bridge-margin`. In `dock`, compare the lower-left phone joystick at rest, drag and release before and after founding. These are packaged Mac player replays with simulated phone sizes. No hardware phone or Web run. Two destinations remain in 5.2.

### Birch Abbey · 5.2.1 and 5.2.2

- [x] Abbey 1 Test both openings, full packs, deferred scholarship through founding, duplicate claims and recovery.
- [x] Abbey 2 Place the scriptorium and keeper. Add directions, inspection, explicit choices and a lasting journal entry.
- [x] Abbey 2a Keep the scriptorium visible from behind, including 135° and 225°, without moving managed trees.
- [x] Abbey 3 Replay both outcomes and summer returns in both openings across three layouts. Inspect the eight bearings and control anchors.

**Abbey 1.** Run `dotnet run -c Release --project Tests -- --abbey`. Start alone or in a village. Decline distant requests, full packs, undiscovered claims and a save claiming a reading with no earned points. In the solo branch carry the copy through founding. Order a woodcutter, sawmill and school. While the scholar walks, the balance stays zero. Check 201 study ticks on arrival, 202 after restoring and studying again. Buy Nursery at 30 points and recover with zero left. The full suite covers 264 route legs to eleven landmarks.

**Abbey 2–3.** In Unity 6000.3.31f1 ProofMac, run `abbey` and `solo-abbey` on Normal with hints off. In Journal → River lamp → Explore rumours follow [the abbey bell](../../../../captures/BirchAbbey/Clue.jpg). [Meet the scribe](../../../../captures/BirchAbbey/Door.jpg), [leave both gifts](../../../../captures/BirchAbbey/Choice.jpg) and walk home. Return and fork the same save. Compare [two loaves](../../../../captures/BirchAbbey/Bread.jpg) with [the copy](../../../../captures/BirchAbbey/Copy.jpg). In the village replay the proof orders all three buildings and assigns the scholar through simulation commands, using the ordinary timber reserve. Leave the solo copy unread. Advance to summer, reload, check [bread](../../../../captures/BirchAbbey/BreadTrail.jpg) or [a completed reading](../../../../captures/BirchAbbey/CopyTrail.jpg), and [walk back](../../../../captures/BirchAbbey/CopySummer.jpg) without collecting a second gift.

**Views.** Compare [0°](../../../../captures/BirchAbbey/Abbey0.jpg), [45°](../../../../captures/BirchAbbey/Abbey45.jpg), [90°](../../../../captures/BirchAbbey/Abbey90.jpg), [135°](../../../../captures/BirchAbbey/Abbey135.jpg), [180°](../../../../captures/BirchAbbey/Abbey180.jpg), [225°](../../../../captures/BirchAbbey/Abbey225.jpg), [270°](../../../../captures/BirchAbbey/Abbey270.jpg) and [315°](../../../../captures/BirchAbbey/Abbey315.jpg) on return. Only decorative trees recede. At 390×844, 844×390 and 1280×720 check the contextual action above the dock, centred gift card and `dock` before and after founding. On phones the joystick stays at the lower left through rest, drag and release. These were Mac windows. No hardware phone or Web run. Winter village remains in 5.2.

### Snowstead · 5.2.1 and 5.2.2

- [x] Snow 1 Survey a reachable village row. Check both choices, blocked attempts, winter gardens, farm beds, forecasts and recovery.
- [x] Snow 2 Show the homes and growers, journal lead, nearby action and remembered choice. Keep the frontage free.
- [x] Snow 2a Walk both ends of the frontage and check winter estimates after conversion to whole player seconds.
- [x] Snow 3 Replay both outcomes and winter visits in both openings at three window sizes, inspect eight bearings and reconcile all six discoveries.

**Snow 1.** Run `dotnet run -c Release --project Tests -- --snowstead`. At (−24, 32) the seven-tile row reserves both cottages, tavern and frontage. Walk both ends and the centre. Verify a full pack, both choices and rejection of remote, repeated, unknown, unseen or wrongly dated claims. On both difficulties and starts compare 80 winter ticks of turnips, wheat and barley on isolated beds. Check the care countdown, estimates through the thaw and unchanged spring growth. The full suite walked 288 legs to twelve landmarks.

**Snow 2–3.** In Unity 6000.3.31f1 ProofMac run `snowstead` and `solo-snow` on Normal with hints off. In Journal → River lamp → Explore rumours follow [Straw in the snow](../../../../captures/Snowstead/Clue.jpg). [Meet the growers](../../../../captures/Snowstead/Door.jpg), [leave both gifts](../../../../captures/Snowstead/Choice.jpg) and walk home. Return and inspect at both cottages. Fork one save. Compare [two logs](../../../../captures/Snowstead/Logs.jpg) with [the lesson](../../../../captures/Snowstead/Straw.jpg). Advance the clock through autumn and reload in winter. Compare [ordinary growth](../../../../captures/Snowstead/LogsTrail.jpg) with [straw](../../../../captures/Snowstead/StrawTrail.jpg) and [return](../../../../captures/Snowstead/StrawWinter.jpg) without collecting a second gift. In #664 the garden estimated 30 seconds at 1× for turnips after the lesson.

**Views.** Compare [0°](../../../../captures/Snowstead/Snow0.jpg), [45°](../../../../captures/Snowstead/Snow45.jpg), [90°](../../../../captures/Snowstead/Snow90.jpg), [135°](../../../../captures/Snowstead/Snow135.jpg), [180°](../../../../captures/Snowstead/Snow180.jpg), [225°](../../../../captures/Snowstead/Snow225.jpg), [270°](../../../../captures/Snowstead/Snow270.jpg) and [315°](../../../../captures/Snowstead/Snow315.jpg). At 390×844, 844×390 and 1280×720 check the contextual action above the dock, centred choice card and `dock` before and after founding. On phones the joystick stays at the lower left through rest, drag and release. These were Mac windows. No hardware phone or Web run.

**5.2 acceptance.** Replay all six places on this build at 1280×720 from both starts. Compare sight or stone at the [circle](#stone-circle--521-and-522), seeds or remedies in [Violet Wood](#violet-wood--521-and-522), supper or faster fishing at [Reedbank](#reedbank--521-and-522), timber or a crossing at [Alder Ford](#alder-ford--521-and-522), loaves or knowledge at [Birch Abbey](#birch-abbey--521-and-522) and logs or winter growth at Snowstead. Each route includes a seasonal return. Repeat `bridge-margin`, `role-tab` and `recovery`.

### Timber comparison · 6.1.1

- [x] Timber 1 Forecast all five uses from the same public stock. Test held and carried materials, heating, changing prices and recovery.
- [x] Timber 2 Link Readiness to five selectable alternatives and the existing action destinations. Check Back, live eligibility and no implicit orders.
- [x] Timber 3 Follow the normal village opening and a matched autumn save in the packaged player. Compare three layouts, role changes, dock anchors and actual confirmations.
- [x] Timber 3a Restore the Easy winter regression on its original crossing and replay through the final supper.

**Timber 1.** Run `dotnet run -c Release --project Tests -- --timber-plan`. Four starting planks cover the two protected suppliers. The cottage or bridge would leave one plank missing. Compare staged and travelling planks and keep Runa’s pack and woodcutter racks outside shared stores. With six shared logs and two needed per supper, selling one leaves two warm nights instead of three. Walk to the post on day nine. Two bonus sales pay two coins each, two ordinary sales pay one each. Restore after each trade, reject a fifth and check the next morning.

**Timber 2–3.** In Unity 6000.3.31f1 ProofMac run `timber-plan` with hints off. Start a Normal village, choose I’ll build and select the hall. Meals and homes → Seasons → [Readiness](../../../../captures/TimberChoices/Readiness.jpg) → [Timber](../../../../captures/TimberChoices/Opening.jpg). Check [empty stores](../../../../captures/TimberChoices/Empty.jpg) and Back. For comparison the proof stages day 36, seven planks, three shared logs and heating on. Reload that save before each option. Compare the [cottage](../../../../captures/TimberChoices/Home.jpg), [sawmill](../../../../captures/TimberChoices/Mill.jpg) and [crossing](../../../../captures/TimberChoices/Crossing.jpg). Use the placement handler to confirm each and finish the work. [Heating](../../../../captures/TimberChoices/Fires.jpg) protects all three logs, stopping it releases three for workshops. [Check the bid](../../../../captures/TimberChoices/Bid.jpg), walk to the post, reopen through the [personal clock](../../../../captures/TimberChoices/AtPost.jpg) and sell one log. [After reloading](../../../../captures/TimberChoices/Sold.jpg) the village has two logs, two more coins and three sales left. Runa keeps her pack.

Inspect the bound village book and footer at 390×844, 844×390 and 1280×720. In `dock`, compare the lower-left phone joystick base before and after founding through rest, drag and release. These were Mac windows. No hardware phone or Web run. Contrasting full winters remain in 6.1.2.

**Timber 3a.** The workshop fixture moved the starting crossing and switched Easy to Normal. Run `winter` with the original Easy opening and verify the mode and crossing after restoring a cold night. All three Mac sizes showed zero of two logs burned with no penalty, the personal loaf and log gifts, full readiness and the final supper served. Desktop `seasons`, `firewood` and `timber-plan` passed again.

### Two winters · 6.1.2

- [x] Winter 1 Compare all fourteen suppers and spring from one autumn checkpoint with and without recovery. Check heat, portions, bids, coins and quota.
- [x] Winter 2 Replay both decisions in the packaged player. Check the post, readiness, missed meals, cold work and thaw, then record the matched results.
- [x] Winter 3 Show the last supper outcome and fuel shortfall in Readiness. Inspect both branches and the surrounding controls at three sizes.

**Winter 1–2.** Run `dotnet run -c Release --project Tests -- --timber-plan` for both paths with and without recovery. Run `two-winters` in ProofMac from Start with a village → I’ll build. The proof stages [day 42](../../../../captures/TwoWinters/Autumn.jpg) with the cottage frame paused, no trees or plots, one coin, 29 loaves, 14 logs and heat on. Runa stays busy. Six neighbours bring three shore fish to each supper. Readiness counts only food already in store, so its opening forecast covers nine full suppers. Future catches stretch the bread to within one loaf of feeding everyone.

Fork the same checkpoint and advance the ordinary simulation through the last autumn meal and all fourteen winter suppers. On day 45 visit the trading post. Sell one shared log for [two coins](../../../../captures/TwoWinters/First.jpg) and another for two. The [filled order](../../../../captures/TwoWinters/Filled.jpg) leaves two sales at the ordinary log price of one. [Spend all five coins](../../../../captures/TwoWinters/Bought.jpg) on a loaf. Reload after each exchange and after the last supper. Check the previous meal, heat, prices, quota, stores and purse before advancing. Check cold work on days 55 and 56 and its end on day 57. Both paths finish with no shared bread or fuel. The log in Runa’s pack stays private.

| Choice | Day 56 before fishing | After supper | Winter total |
| --- | --- | --- | --- |
| Keep logs | [One warm night](../../../../captures/TwoWinters/Keep.jpg) | [Five of six fed](../../../../captures/TwoWinters/Hungry.jpg) | 83 of 84 portions, 14 warm nights, one coin |
| Trade for bread | [One log short](../../../../captures/TwoWinters/Sell.jpg) | [All fed, no fire](../../../../captures/TwoWinters/Cold.jpg) | 84 of 84 portions, 12 warm nights, no coins |

**Winter 3.** ProofMac in Unity 6000.3.31f1 passed `two-winters`, `winter` and `dock` at 390×844, 844×390 and 1280×720. Use Sky clock → Daily report → Seasons → Readiness. The last supper replaces the forecast with counts and bars. Seasons takes you back. The Easy gift trial ends with eight fed and two logs burned. Both roles keep the controls inside the book. Before and after founding the phone joystick base stays on the lower-left edge through rest, drag and release. No Web or physical phone run. The next comparison is matched hauling routes in 6.2.1.

### The mill queue · 6.2.1

- [x] Haul 1 Run matched simulation shifts with hand carries, carts, trained cutting, congestion and deliberate roads. Measure throughput, custody, recovery and release.
- [x] Haul 2 Use the ordinary planning controls to inspect the limiting stage, change the route or free room and verify actual deliveries in the packaged player.

**Haul 1.** Run `dotnet run -c Release --project Tests -- --mill-queue`. Compare the first 1,800 simulation ticks (108 seconds at 1× in #667). Each row starts with six logs and one fir. Count pickups separately from completed trips. Validate each rack withdrawal, receipt, log conversion and board balance every tick. Compare uninterrupted work with a checkpoint at tick 180.

| Condition | Pickups | Trips completed | Logs delivered | Logs on rack | Cutting ticks | Sawing ticks | Boards in hall |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Walk | 5 | 4 | 4 | 2 | 33 | 272 | 8 |
| Road | 5 | 4 | 4 | 2 | 33 | 272 | 8 |
| Cart | 3 | 3 | 6 | 1 | 33 | 340 | 9 |
| Trained cutter | 5 | 4 | 4 | 2 | 30 | 272 | 8 |
| Full hall | 0 | 0 | 0 | 7 | 33 | 0 | 0 |

The cutter walked 166 ticks in each run. Each first pickup took 141 ticks, the loaded walk another 81, and the first board reached stores at tick 488 except when blocked. A cart gets the second log there earlier. Axe practice saves three work ticks but cannot speed this delivery. Decision 02 keeps the [marked route](../../../../captures/MillQueue/Preview.jpg) at walking speed. Compare the [bridge shortcut](#shortcut-comparison-within-3223) for a change in distance.

**Haul 2.** In Unity 6000.3.31f1 ProofMac run `mill-queue`. Start through Play → River Meadow → Start with a village → I’ll build. For repeatability the proof then loads a prepared Normal seed 9 village with a named hauler and cutter, two completed workplaces placed through normal site checks, and the cottage frame on hold. Fork a common save. The cart research, axe experience and extra grain filling the hall are staged individually. Use the road tool to connect both gates and confirm Lay road. Compare the same porter [by hand](../../../../captures/MillQueue/Hand.jpg), [on the track](../../../../captures/MillQueue/Track.jpg) and [pushing a cart](../../../../captures/MillQueue/Cart.jpg) after reloading mid-trip.

Select the mill → Supply routes. Compare [eight stored](../../../../captures/MillQueue/Foot.jpg) and [nine stored](../../../../captures/MillQueue/CartShift.jpg). Switch to Logs for the [trained cutter](../../../../captures/MillQueue/Trained.jpg). In the [full shift](../../../../captures/MillQueue/Full.jpg) seven logs wait. Visit the trading post as Runa and [sell the last copper ore](../../../../captures/MillQueue/Copper.jpg) for two coins. Restore that sale, switch to Village and inspect the [same mill](../../../../captures/MillQueue/Released.jpg) after 900 more ticks. Four logs remain on the rack. Three planks are stored and one is on its way. The history includes the walk to the post. No further storage delay occurred after the sale.

Mac windows at 1280×720, 390×844 and 844×390 passed. Desktop `bridge-margin` and `shortcut` passed. No Web or physical phone run. The next check is the powered mill in 6.2.2.

### A sawyer off the grid · 6.2.2

- [x] Power 1 Compare the sawyer and feeder through outage, checkpoint, reconnection, hauling, refunds and manual finish. Follow the released worker to another job.
- [x] Power 2 Walk both paths in the packaged player with ordinary power and staffing controls. Inspect the work, compare stock and verify M6.
- [x] Power 3 Distinguish hand fallback from held feeder progress in the drive panel. Inspect both after restore at three sizes with the surrounding controls.
- [x] Power 3a Check the operator after disassembly, active drive ratios and uninterrupted timer across disconnect and reload.

**Power 1.** Run `dotnet run -c Release --project Tests -- --sawyer` and the full Release suite. The Normal seed 9 trial starts with two logs in the mill and a paused, supplied cottage frame. Five planks remain in the hall after fitting a pole and turbine. The frame holds a separate plank. Count inventory, loads, output, frame consumption, gears, brass and wire during each wait. Check that a second recovery cannot refund parts again. WindChecks compares a treadle and a waterwheel with and without Millwrights, including switching the craft during a cut.

**Power 2.** Run `sawyer` in ProofMac. After Play → River Meadow → Start with a village → I’ll build, the proof loads the prepared village and forks the same checkpoint.

1. Select the sawmill and install the motor. [Marta on the motor](../../../../captures/Sawyer/Motor.jpg) used 20 of 68 work ticks in ten simulation ticks. Recover the turbine in Build → Power. The 48 ticks remaining survived disconnection and restore. [Marta on the treadle](../../../../captures/Sawyer/Fallback.jpg) finished the same log in 48 ticks.
2. Fit the motor and feeder before starting the cut. In [Builders](../../../../captures/Sawyer/Builders.jpg), assign Marta by identity and resume the cottage. Interrupt the [quarter cut](../../../../captures/Sawyer/Feeding.jpg) by recovering the turbine. After restore the [feeder holds at 25%](../../../../captures/Sawyer/Held.jpg). Marta [hammers the frame](../../../../captures/Sawyer/Building.jpg) and finishes the [cottage](../../../../captures/Sawyer/Home.jpg). Neither log has moved.
3. Rebuild the turbine. The first pair of boards takes exactly 30 remaining ticks. Remove the turbine before the next cycle. Check [blocked recovery](../../../../captures/Sawyer/Collect.jpg) and restore [during collection](../../../../captures/Sawyer/Hauling.jpg). Once both planks arrive, recover the idle feeder and motor. [Staff the treadle](../../../../captures/Sawyer/Manual.jpg) and inspect [Supply routes](../../../../captures/Sawyer/Delivered.jpg). Both branches finish with 12 planks stored, including the three from the recovered turbine. Four came from the two logs. The pole remains.

**Power 3–3a and M6 acceptance.** Unity 6000.3.31f1 Mac `sawyer` and `dock` passed at 390×844, 844×390 and 1280×720. The lower drive panel keeps the status, disabled recovery controls and Back together. The phone joystick base stays on the lower-left edge through rest, drag and release before and after founding. Desktop `wind-power`, `utility-yards`, `mill-queue`, `bridge-margin` and `recovery` passed. No hardware phone or Web run. With #665, #666 and #667 this closes M6. Next is the five districts comparison in 7.1.1.

### 7.1.1 · District exports

- [x] District 1 · Account for five exports, leadership, public breaks and restore. Test failed sales, missing workplaces, ties, supper and first gathering priority.
- [x] District 2 · Show standings, conditions, smoked sale and public gathering in play. Inspect the complete screens with mouse and both phone layouts.
- [x] District 3 · Fork one Meadow into five working districts, verify architecture, stock and attendance in the packaged player and publish matched evidence.

**District 1 evidence.** `dotnet run -c Release --project Tests -- --district` forks seed 9 at the post. With workplaces and stock staged, two residents reached fishing stories at tick 1981 and copper samples at 2418 on day one. Harvest dancing and merchant meetings started at 498 and timber songs at 541 on day two. The checks include rejected fifth sales with stock left, food movement, staffing, a leadership change during a gathering, a return to a tie, first celebration priority and checkpoint rejection. The player controls and architecture comparison remain open.

**Districts 2–3 acceptance.** [Five futures on the same plot](../../../../captures/Districts/README.md) records the supplies, sale amounts, architecture, guests and checkpoint boundaries. Unity 6000.3.31f1 `ValleyBuild.ProofMac`, `-valleyScenario districts` and `dock` at 1280×720, 390×844 and 844×390. Both post lists, the modal board and its footer stay together. The phone joystick base stays at the lower-left edge through rest, drag and release before and after founding. Desktop `bridge-margin`, `mill-queue` and `recovery` passed. No hardware phone or Web run. Next is 7.1.2, tracking a building tradition from newcomer through apprentice to workshop.

### 7.1.2 · Green shingles

- [x] Roof 1 · Teach on shared completion, record both faces on a subsequent bakery, validate saves and test eligibility, timing, credit and recovery.
- [x] Roof 2 · Show the learned technique and workshop record, reuse the existing green shingles and compare ordinary and taught roofs in the packaged player.
- [x] Roof 3 · Follow the orchard family through admission, shared work and a later bakery. Check both roles, phone layouts, bearings, reload and ordinary baking. Publish the evidence.

**Roof 1 evidence.** `dotnet run -c Release --project Tests -- --trail-family` followed seed 9 through the cart repair, square and shared home. Lykke and Oskar finished an ordinary bakery together. After a restore and Lykke's departure, Oskar finished a second bakery. Both names survived another reload after Oskar also left. The test staged warnings and missed meals to trigger each home review. The tests also cover an ordinary mentor, separate first and shingle teachers, a carrier, reversed crews and damaged records. Rendering, controls and packaged evidence remain open.

**Roof 2–3 acceptance.** [The orchard crew, matched roofs and both inspection views](../../../../captures/Shingles/README.md) show the same player journey through a shared project and the next bakery. The existing forager green shingle treatment stays on the finished bakehouse only. The first run caught a stocked bread store. Staging a shortage revealed that one loaf is picked up immediately, so check the rack and carrier together and then both deliveries. A second visual check moved the names clear of the 68-point workplace buttons.

Unity 6000.3.31f1 `ValleyBuild.ProofMac`, `shingles` and `dock` passed at 1280×720, 390×844 and 844×390. Reviewed the four reference and four intermediate bearings, separate model portraits and the whole inspector. The mobile stick stays at the lower-left edge through rest, drag and release before and after founding. Desktop `teacher`, `bridge-margin`, `recovery` and the full Release simulation passed. No hardware phone or Web run. With Districts 1–3 this completes 7.1. Next is 7.2.1, family succession.

### Household succession · 7.2.1

- [x] Generation 1 Retain birth, adult entry and first completed building through a delayed childhood, work and restore.
- [x] Generation 2 Transfer a named builder post on voluntary retirement. Verify staffing, blocked actions and household accounts.
- [x] Generation 3 Show the two lives and confirm succession in play on desktop and both phone layouts. Verify a later job and supper after reload.

**Generation 1 evidence.** `dotnet run -c Release --project Tests -- --household` followed one missed supper and four fed nights to adulthood. The same face kept its home and last meal on restore. An appointment and an unfinished walk earned no date. Two simulated crew releases preserved the first working day. Impossible dates failed validation. Actual play and retirement remain open.

**Generation 2 evidence.** `dotnet run -c Release --project Tests -- --household` transferred a named appointment after a delayed childhood. The trial refuses an early, busy, duplicate, homeless or understaffed handover, including a third worker away or at school. It keeps both meal histories and the first mentor. In a separate seed 9 River Meadow with staged service dates and possessions, a full day with twelve checkpoint restores covered a walk to the square, supper, sleep and waking. The elder kept a hammer and the successor kept two logs in their chest. A later departure and reuse of the face passed validation. A conflicting predecessor or active retiree failed. Controls, actual childhood through a later building in the player and 7.2.1 acceptance remain open.

**Generation 3 evidence.** Unity 6000.3.31f1 `ValleyBuild.ProofMac` passed [two graduates and post 2](../../../../captures/Generations/README.md) at 1280×720, 390×844 and 844×390. Marta kept her appointment on cancellation. Lykke inherited it on confirmation, finished another cottage after reload and ate with all twelve residents. The report links the household, trade and both names in Village and as Runa. The linked route records seeded supplies and automated input. Full Release simulation, three dock layouts and desktop families, bridge-margin and recovery passed. This closes 7.2.1. Regional exchange and migration remain open.

### Snowstead exchange · 7.2.2

- [x] Exchange 1 Negotiate both terms and authorise a measured trip. Verify interrupted travel, custody, cancellation, production, stock limits and exact daily accounts through restore.
- [x] Exchange 2 Connect the growers to migration at the square. Verify invitation, contribution, household, visitor priority and recovery.
- [x] Exchange 3 Show offers, agreement, travel, migrant and both balances. Walk out and back in the packaged player and compare specialisations on desktop and phone layouts.

- [x] Exchange 1a Test a depleted secondary supply, a stall through dawn, a tie and a change of speciality.

**Exchange 1 and 1a evidence.** `dotnet run -c Release --project Tests -- --exchange` walked Runa to Snowstead from the inhabited seed 9 start. Both offers took 828 ticks for the round trip. A test obstruction on the protected frontage stopped the journey across reload. Once removed, a missing payment held up both transfers until restocking. Tests cover two stored suppers, timber protection, full storage, space claimed by a carrier, personal ownership, cancellation, damaged checkpoints, a walk home and both stock limits. Three flour shipments and three grain shipments reversed the lead after a dawn waiting for grain. Migration, controls and packaged evidence remain open.

- [x] Exchange 2a Verify a connected arrival, delayed welcome, priority, one bed and supper, harvest timing, departure and roster reuse.

**Exchange 2 and 2a evidence.** `dotnet run -c Release --project Tests -- --exchange` passed. On seed 9 a family kept its extended stay. With an injected closure the next guest came from the local roster and stayed after reconnection. With an open route the grower waited through a food shortage and a reload, joined by invitation, took one bed and ate supper. A prepared ripe plot yielded one sheaf and seed after 24 base harvest ticks. After a forced departure and reuse of the slot, the next resident took 32 base ticks for the same yield. Exchange 3 still needs the in-game controls and player journey.

- [x] Exchange 3a Connect both roles to one account and the grower to the existing guest forecast.
- [x] Exchange 3b Compare both trades through a return on desktop, portrait and short landscape. Check cancellation, delay, recovery, invitation and control anchors.

**Exchange 3 and M7 acceptance.** [The Snowstead account](../../../../captures/SnowTrade/README.md) compares planks for grain with stone for flour on the same save. The `exchange` ProofMac run cancelled a trip, restored the replacement in transit, restored again with one payment item remaining and settled after restocking. Runa went home, Elin arrived after a family visit, Village invited her and Runa returned to different production totals on day three. Check the two stores, guest forecast and named skill at 1280×720, 390×844 and 844×390. At all three sizes `dock` retained its anchors before and after founding. On desktop repeat `bridge-margin`, `recovery` and `snowstead`. Automated Mac input and prepared stocks are documented with the captures. M8 retains Web and integrated acceptance.

### Two timed openings · 8.1.1

- [x] Trial 1 Time a solo opening through Signe, founding and two flour deliveries. Reload the partnership.
- [x] Trial 2 Time a settled opening through local construction, the fishing lesson and the return catch.
- [x] Trial 3 Ignore the stories from both starts, continue work after dawn and reload, compare layouts and record timing limits.

**Trial 1–3 evidence.** [The first half hour](../../../../captures/FirstHalfHour/README.md) records twelve Unity 6000.3.31f1 ProofMac runs at 1280×720, 390×844 and 844×390. Run `opening-mill` from Play to the repeat partnership and two flour in stores. Runa now waits at the mill until the player collects the flour. In `opening-knot`, close the inspector after ordering a woodcutter, switch through the role tab, compare skill-zero casts at Reedbank, then check the catch and three logs at home. In `quiet-camp` and `quiet-yard` leave the stories alone and continue after dawn and reload. All four routes stayed under 30 minutes on the normal-speed clock, including sleep. Automated submissions and batched simulation leave human discovery time unmeasured.

### Market day · 8.1.2

- [x] Day 1 Establish a single dawn checkpoint with eight named residents and verify both branches in the simulation. Trace the harvest, payments, road, guest, supper and rest.
- [x] Day 2 Follow the same day in the packaged player with controls and without intervention. Compare the eight residents, evening, night and recovered outcomes with matched evidence.
- [x] Day 3 Reproduce and correct the trapped harvester. Verify visible arrival and departure in both branches, check standing neighbours, movement and delivery, and inspect play.

**Day 1–3 evidence.** [The same market day, twice](../../../../captures/MarketDay/README.md) follows eight residents from a prepared 06:00 save through 02:10 and recovery. Run `dotnet run -c Release --project Tests -- --market-day` and ProofMac `market-day` with hints off at 1280×720, 390×844 and 844×390. Both forks gained grain and seed, Olav and Hedda gathered at the fire and everyone ate. Only the active fork repaired Willows, bought two boards, laid the farm road and welcomed Knud. The original replay showed Marta still outside the hall during harvest. Harvesters lagging a tile behind on departure can now pass between two standing neighbours. The regression checks stationary feet, bounded movement, arrival at the crop and departure with a sheaf. The unattended fork keeps Runa’s two logs and leaves Knud waiting. Web and the longer calendar remain in 8.2.

### Calendar and recovery · 8.2.1

- [x] Calendar 1 Prove the week, winter, succession and 32-resident workload with deterministic simulation and checkpoint checks.
- [x] Calendar 2 Replay in ProfileMac at all three sizes. Check restart, continued play, fallback and foreign-only refusal.
- [x] Calendar 3 Repeat in ProfileWeb using cold browser launches. Inspect matched views, compare outcomes and document limitations.

**Calendar 1–3 evidence.** [A week, a full village and the last winter supper](../../../../captures/Calendar/README.md) records the six matched states, 18 player views, prepared history and supplies. Run `dotnet run -c Release --project Tests -- --calendar` and `node Tools/calendar.cjs mac`, then `node Tools/calendar.cjs web` against the local ProfileWeb build. The 24 launches cover both Unity 6000.3.31f1 performance players at 1280×720, 390×844 and 844×390. Recovered and continued records matched across both platforms and all sizes. Each resumed trial confirmed rollback from a foreign head and refusal with both slots foreign. Erik kept Marta’s post for seven days, all 32 neighbours ate and retained their homes, and one diner missed the final winter supper before thaw. The winter uses the six-person no-trade fixture. The week begins with a prepared graduate. [The earlier family journey](../../../../captures/Generations/README.md) covers growing up. Desktop Chrome uses phone-sized viewports with touch emulation. No hardware phone or deployment. Final story audit remains open.

### Existing street · 4.2

- [x] Street 1 Record matched River Meadow and powered street views through eight bearings. Check occupancy, calendar, seasonal colour, rain, snow, lamps and blackout.
- [x] Street 2 Compare motion settings and frame cost in the player. Record limits and present the existing entrances with the plan for trial details. Leave final comparisons for after the yard work.

**Street 1–2 evidence.** [The cottage by the bend](../../../../captures/Street/README.md) shows the current player through eight bearings, with weather, motion, seasonal foliage and powered lanterns. Unity 6000.3.31f1 ProofMac `street` passed at 1280×720, 390×844 and 844×390. Replayed `district`, `home-life` and `bridge-margin` at 1280×720. The hall obscures part of the doorstep at 45°. No frame met 33.3 ms on this Intel Mac, consistent with the earlier performance concern. This is the comparison before changing any yards. No change to ordinary play or visuals. Both yard work and its final review remain open.

### Yard trial for 4.2.1

- [x] Yard 1 Fit household details inside covered rows in a proof journey. Compare both homes through eight bearings and check furnishing, vacancy and returning residents.
- [x] Yard 2 Follow an actual sawyer through a cut. Compare the working and idle bench through eight bearings and account for timber.
- [x] Yard 3 Present matched Mac views on desktop and phone layouts with the reference and limits. Keep adoption separate.

**Yard 1–3 evidence.** [A wash line and a winter stack](../../../../captures/Yards/README.md) compares both homes and a staffed cut. Unity 6000.3.31f1 ProofMac `yards` passed at 1280×720, 390×844 and 844×390. Replayed `saw-feed`, `home-life` and `bridge-margin` at 1280×720. The vertex check caught an overhanging growth ring. Matched captures exposed buried logs on slopes. Corrected the ring, kept low fittings off the bank, moved the chip tray straps between rollers and checked the sawyer at the handle mid-cut. Trial only. Keep 4.2.1 and 4.2.2 open for selection, integration and final comparison.

## Story evidence

See the [integrated replay](#integrated-replay) for 8.2.2 after the art selection. Earlier entries record what each build showed at the time. Follow the links in each row for controls, setups, other window sizes and limitations. The [issue](https://github.com/mortenbroesby/beyond-the-hills/issues/528) links the delivery PRs.

| Story | What to look for | Packaged player evidence |
|---|---|---|
| 1.1 | Marta learns twice as much beside Erik, with the same bill. | [Alone and paired](#player-replay-for-123) |
| 1.2 | She names her teacher and they walk together. | [Conversation and walk](#player-replay-for-123) |
| 2.1 | A wish changes into a memory of the actual outing. | [Wishes](#verification-order-for-21) |
| 2.2 | Follow work, the rainy visit, supper and the way home. | [Household day](#verification-order-for-22) |
| 2.3 | The cousins settle into the completed cottage and keep their belongings. | [Move and restore](#verification-order-for-23) |
| 3.1 | Trace the sheaf to supper and distinguish a stalled bench from a working one. | [Paused transfers](#checks-within-312) and [workplace comparisons](#busy-village-within-w4) |
| 3.2 | Inspect the carrier, cancel the shortcut and compare a later delivery after building it. | [Cause](#delivery-inspection-within-321), [route](#shortcut-comparison-within-3223) and [bridge clearance](#bridge-clearance-detour-within-m3) |
| 4.1 | Follow the worn road through the clearing and cross both ramps. | [Selected ground](../../../../captures/MeadowPlaces/Selected/README.md#along-the-bank) |
| 4.2 | Compare occupied streets through weather, shutter light and a blackout. | [Fittings and timing](../../../../captures/MeadowPlaces/Selected/README.md#around-the-house) |
| 5.1 | Return with a working mill agreement, a taught trade, a crop and a family. Compare the freight and travel routes. | [Rounds](#repeated-journeys-within-511), [smith](#smith-friendship-and-apprenticeship-within-512), [turnips](#mosgrims-turnips-within-512), [cousins](#the-orchard-family-within-512), [harbour and pass](#harbour-and-pass-within-513), [return](#equipped-return--player-acceptance) |
| 5.2 | Compare choices on a seasonal revisit to each place. | [Circle](#stone-circle--521-and-522), [wood](#violet-wood--521-and-522), [Reedbank](#reedbank--521-and-522), [ford](#alder-ford--521-and-522), [abbey](#birch-abbey--521-and-522), [Snowstead](#snowstead--521-and-522) |
| 6.1 | Spend the same timber reserve differently and compare the two winters. | [Forecast](#timber-comparison--611) and [consequences](#two-winters--612) |
| 6.2 | Compare matched deliveries, a staffed cut, automatic feed and loss of power. | [Mill queue](#the-mill-queue--621) and [sawyer](#a-sawyer-off-the-grid--622) |
| 7.1 | Compare five districts and follow green shingles to a later workshop. | [Districts](../../../../captures/Districts/README.md) and [apprentice](../../../../captures/Shingles/README.md) |
| 7.2 | Follow the graduates and the handover, then reconcile stocks after regional trade. | [Generations](../../../../captures/Generations/README.md) and [Snowstead](../../../../captures/SnowTrade/README.md) |
| 8.1 | Compare both openings and two versions of the same eight-person day. | [First half hour](../../../../captures/FirstHalfHour/README.md) and [market day](../../../../captures/MarketDay/README.md) |
| 8.2 | Compare recovered villages with uninterrupted play and reject a foreign build. | [Calendar and recovery](../../../../captures/Calendar/README.md) |

### Earlier audit at 55f702c1

- Checked the 70 PRs that changed this checklist through #683. Their merge commits match the history of remote main. Each final PR head passed simulation, coverage and replay. The 17 story boxes and eight milestone boxes match [#528](https://github.com/mortenbroesby/beyond-the-hills/issues/528). The bridge request remains a separate check outside the 37 epic tasks.
- Ran `dotnet run -c Release --project Tests`. [Orientation checks](../../../../Tests/OrientationChecks.cs) cover every building kind in four orientations and include separate cases for each build order. In the player the blocked plan says “Leave 2 tiles by the bridge”. Moving the same cottage out of the margin permits building. Runa then walks across the deck.
- In `teacher`, Marta had 1/3 building practice alone and 2/3 with Erik. In `bread-count`, 124 paused transfers ended at tick 3400 with 20 loaves made and four served. Fourteen were stored, one in transit and one at the bakery. In the #684 replay of `shortcut`, the next two-stone trip took 8.7 seconds against 18.9 seconds before construction.
- Rechecked the [calendar run](../../../../captures/Calendar/README.md) from #681. All 24 launch logs contain the expected pass records. Six Mac and Web records match byte for byte, including 32/32 fed after the crowded supper and 5/6 in the depleted winter. All 18 recovery launches recorded fallback and foreign rejection. Changes under Assets since that run through #683 are proof-only. These checks reuse the recorded builds.
- The player runs exercise scripted controls, prepared states and inspection views as detailed above. They do not measure a new player's unaided discovery time or establish performance on physical phones. All 384 sampled rain intervals exceeded 33.3 ms on the Intel Iris Plus Graphics 640 Mac. The [earlier frame comparison](#busy-village-within-w4) found a similar interval with the world hidden. The cause remains unresolved.
- At this point the owner had yet to choose the ground and yards. The [selected valley](../../../../captures/MeadowPlaces/Selected/README.md) records the later combined street review.

### Repeating the desktop audit

The Unity 6000.3.31f1 ProofMac build from #683 matched the source on main at 55f702c1. All 73 launches below exited successfully and printed `VALLEY SCENARIO PASS` with the requested name. Use the [Mac proof command](../../../../README.md#build-and-check) once per name at 1280×720 with a separate output directory. For example, append `-valleyScenario teacher -screen-width 1280 -screen-height 720 -screen-fullscreen 0`. Use the separate Calendar runner above for the cold starts.

| Check | Scenario names |
|---|---|
| Teaching and households | `teacher`, `wish`, `household-day`, `travelling-family` |
| Food | `food-cart`, `grain-bind`, `bread-work`, `supper-plates`, `bread-count` |
| Workplaces | `trade-contacts`, `workshop-stops`, `furnace-contacts`, `outdoor-work`, `service-work`, `trestle`, `yard-stops`, `millstory`, `mill-yard` |
| Orders and public services | `winding`, `fuel-rack`, `boiler-rack`, `carrot-lift`, `potato-lift`, `public-stores`, `haul-bay`, `home-fittings`, `barrel-sauna`, `power-signals`, `busy-shift` |
| Delivery and placement | `trace-supply`, `trace-load`, `shortcut`, `bridge-margin` |
| Mill, forge, farm and family | `mill-rounds`, `smith-lesson`, `ember-turnips`, `trail-family` |
| Travel and trade | `solo-harbour`, `rowan-pass`, `solo-pass`, `solo-return`, `freight`, `river-orders`, `solo-orders`, `harbour`, `return-walk` |
| Six places from both starts | `solo-circle`, `solo-wood`, `solo-netters`, `solo-ford`, `solo-abbey`, `solo-snow`, `stone-circle`, `violet-wood`, `netters`, `alder-ford`, `abbey`, `snowstead` |
| Winter and mill capacity | `timber-plan`, `two-winters`, `mill-queue`, `sawyer` |
| Districts and generations | `districts`, `shingles`, `succession`, `exchange` |
| Ordinary starts and market day | `opening-mill`, `opening-knot`, `quiet-camp`, `quiet-yard`, `market-day` |
| Recovery and controls | `recovery`, `dock` |

The paired winters ended with 5/6 fed and a fire versus 6/6 fed without a fire. The two opening journeys reached repeated milling in 6,419 ticks and a faster cast in 888 ticks. The quiet routes continued through dawn. Both market days reached 02:10. The extra guest and the road appeared only after player action. Some district gatherings share poses and venues. The resident activity and the board identify the event.

### The fitted street within 4.2.2

- [x] Lane 1 Replay both streets with and without the trial, including the edge of discovery at sunrise and the power failure.
- [x] Lane 2 Compare three Mac layouts, motion settings and frame intervals. Show the visibility limits and leave adoption and final acceptance open.

**Lane 1–2 evidence.** [At the edge of the village](../../../../captures/Street/Yards/README.md) compares the original and fitted streets in one Unity 6000.3.31f1 ProofMac build. `street` and `yard-street` passed at 1280×720, 390×844 and 844×390. Replayed `bridge-margin` at 1280×720. Each of the six runs recorded 88 frames across eight bearings. The wider dawn views show the same discovery boundary with drift stopped. Family laundry repeats and remains out at night. Of 768 measured frame intervals, 766 exceeded 33.3 ms. No physical phone or Web run. Ordinary play still uses the original ground and homes. Owner choices, integration and final comparison remain open.

### Washing within the yard trial

- [x] Wash 1 Separate washing from permanent fittings and vary placement by home. Check vacancy, sharing and covered rows.
- [x] Wash 2 Compare the same neighbours in clear weather, rain, snow, powered and unpowered night, and clear daylight again. Check three layouts and both motion settings before seeking adoption.

**Wash 1–2 evidence.** [Washing between showers](../../../../captures/Yards/Washing/README.md) shows the revised trial. Unity 6000.3.31f1 ProofMac `wash-day` and `yards` passed at 1280×720, 390×844 and 844×390. The dry view returned byte for byte at all eight bearings per layout. Replayed `yard-street` and `bridge-margin` at 1280×720. The address selects among three arrangements, so other homes can repeat a pattern. This is a visual response to fixed weather samples. No new resident task or ordinary player change. Adoption remains open.

### Morning replay · 8.1.1

- [x] Trial 4 Require a daylight morning after reload in both quiet openings. Check the new village dawn and the return catch.
- [x] Trial 5 Repeat all four timed routes and both market-day branches at three sizes on the slower clock. Check current forecasts and the protected bridge approaches.
- [x] Trial 6 Reproduce the stale Snowstead forecast check and verify both rewards after winter recovery from each opening.
- [x] Trial 7 Verify the early Fish once refusal, delivery of the retained fish and a second successful cast from the same morning.

**Trial 4–7 evidence.** The [daylight replay](../../../../captures/FirstHalfHour/README.md#daylight-replay) corrects the earlier claim about dawn. The original village trial checked day two at 03:00 while the HUD still read Night. The revised player restores at 07:00, shows the delivery reminder, deposits the fish, casts and delivers again. The solo camp reloads at 08:20. Both remain optional.

Unity 6000.3.31f1 ProofMac on a69b9a28 passed both market branches and bridge-margin at all three window sizes, including repeated rejection, the legal two-tile boundary and crossing. The [four-step road](../../../../captures/MarketDay/ActPlan.jpg) now reads 3.2 seconds. Desktop passed shortcut, river-orders, rowan-pass, netters, freight, mill-queue and mill-rounds. The old Snowstead check failed expecting 30 seconds. On ebfbbceb both snowstead and solo-snow passed at all three sizes. The restored garden calculation returned 54 seconds for logs and 45 for straw. These are scripted player checks, with no physical touch or Web run.

### Fourteen-minute day · 8.1.1

- [x] Trial 8 Reproduce the stale grind caption, verify the individual and repeat order against the current clock, then restore and collect flour.
- [x] Trial 9 Repeat both public openings and their quiet alternatives at all three window sizes. Check both half-hour limits, the bridge boundary and current route forecasts.

**Trial 8–9 evidence.** [The fourteen-minute day](../../../../captures/FirstHalfHour/README.md#fourteen-minute-day) records both timing limits. Unity 6000.3.31f1 ProofMac at the tree merged as 3b310e94 stopped at the missing 14.4-second button in all three opening-mill windows. With the proof correction in 2d62ee00, each window submitted the 28-second order, restored, collected and returned. The slowest route used 1,166.20 of 1,800 normal-speed seconds.

Across the two builds, 41 successful checks. At 1280×720, 390×844 and 844×390 the four timed routes, mill-rounds, village-help, market-day, bridge-margin, rowan-pass, river-orders, snowstead and solo-snow passed. The bridge refused a close site and permitted two clear tiles before the walk across. Each winter restore gave 105 seconds for logs and 88 for straw. Desktop also passed bridgegain, skiff-flat, shortcut, millstory and mill-yard. Automation advances time in batches. No physical touch or Web run for this proof correction.

### Selected valley · 4.1, 4.2 and 8.2

- [x] Owner selected ground B and the revised yards with weather-responsive washing after the comparisons in #624, #683, #685 and #686.
- [x] Apply B, compare all four places and replay the bridge boundary and walk.
- [x] Dress occupied homes and working sawmills in ordinary play. Check changes of household, weather, furnishing, bank clearance and blade contact.
- [x] Record the fitted street through eight bearings, seasons, power and motion settings. Compare timing and captures against the original.
- [x] Verify integrated journeys and cross-platform recovery. Reconcile all story evidence with remote main.
- [x] Sync the accepted requirements, archive the change and update the roadmap.

**M4 integrated evidence.** [A walk through River Meadow](../../../../captures/MeadowPlaces/Selected/README.md) records the ordinary renderer at b21144ac, the [original ground comparison](../../../../captures/MeadowPlaces/README.md) and [yard selection](../../../../captures/Yards/Washing/README.md). The trial patch now matches the live shader changes. The proof inspects the actual fittings. It no longer adds them. The street journey replaces the separate yard-street comparison.

ProofMac passed places, river, street, yards, wash-day and bridge-margin on desktop. The last four also passed portrait and landscape. All 24 pairs of dry and restored views matched. Mesh checks covered four building orientations, changes of occupancy, a furnished home, rising ground and a staffed cut. The existing mixed grove, clearing, deck and approaches remain. The Intel Mac remained slow in rain. See the linked frame distributions and limitations.

## Integrated replay

[The reviewed game](https://github.com/mortenbroesby/beyond-the-hills/pull/696) merged as `6a6a2b2f`. Its Assets, Tests, ProjectSettings, Packages and Tools match `b21144ac`, the source of the three players below. The [story index](#story-evidence) links the 17 journeys, their setup and limitations. The [selected valley](../../../../captures/MeadowPlaces/Selected/README.md) records the owner's two choices and the frame comparison.

**Mac desktop.** Repeated all [73 scenarios](#repeating-the-desktop-audit) and `river` in Unity 6000.3.31f1 ProofMac at 1280×720. Each fresh launch returned success and logged its own scenario name. The four opening runs started at Play. The calendar includes skipped sleep at 175 ms per step.

| Outcome | Script elapsed | Ticks | 1× seconds |
| --- | ---: | ---: | ---: |
| Mill partnership and two flour | 8.18 | 6,664 | 1,166.20 |
| Knot, two fish and three logs | 6.54 | 888 | 155.40 |
| Independent camp | 2.77 | 5,081 | 889.18 |
| Village yard and fish | 3.87 | 4,611 | 806.93 |

**Cold starts.** Ran `node Tools/calendar.cjs mac` with ProfileMac `6987c27518eb4fb78a62bed088cbba70` and `node Tools/calendar.cjs web` with ProfileWeb `f40830e2e8e7411b99665408163e7e46` in Chrome on loopback. All 24 launches passed across 1280×720, 390×844 and 844×390. Every one of the 18 resumes matched uninterrupted play, recovered the older valid slot and refused two foreign slots. Both reports matched the [six reference records](../../../../captures/Calendar/records.txt) byte for byte. Erik kept the building post, 32 residents kept their beds and the short winter ration fed five of six.

**Scope and review.** These are scripted packaged journeys, including prepared comparisons and batched advances. They establish the stated outcomes for these routes. They do not measure unaided learning, production hosting or hardware phone performance. The Intel Mac remained slow in rain. The [issue](https://github.com/mortenbroesby/beyond-the-hills/issues/528) links all 79 checklist changes through #696. Their merge commits matched remote main and their final heads passed simulation, coverage and Web replay. The first #696 Web run loaded the engine before the cache worker took control. A rerun passed unchanged.

**Archive.** The [acceptance replay](https://github.com/mortenbroesby/beyond-the-hills/pull/697) merged at 9c300342. After `openspec archive grow-river-meadow-life --yes`, compared the 67 requirements and 217 scenarios with all 12 affected canonical specs. All earlier requirements remain. The [roadmap](../../../roadmap.md) links the accepted checklist. No story was deferred.
