# The Living Village

[Guide only Runa](../guide-only-runa/specs/hero-control/spec.md) supersedes personal takeover and Resume job in playable valleys. Appointments and autonomous delivery stay in effect.

[Design](design.md) · [Acceptance](specs/living-village/spec.md) · [Related economy work](../develop-village-economy/tasks.md)

Work top to bottom. Before each slice refine edge cases, commit the scope, then verify the playable change. Record the revision, commands and remaining acceptance here. Do not mark a phase complete from a proposal.

## 1. Persistent occupations
- [x] 1.1 Preserve the named forager on takeover, finish a loaded trip to the hut, show the pause, resume on release and test replacement, switching and restore.
- [x] 1.2 Give the fishing hut a named appointment, automatic staffing and the same handoff guarantees. Preserve personal shore fishing.
  - [x] 1.2.1 Verify exclusive automatic and manual appointments, meal demand, handoffs, suspension and save integrity.
  - [x] 1.2.2 Verify the inspector, personal takeover and Resume job in the packaged player.
- [x] 1.3 Extend workplace appointments to forestry, farm and harvest, hauling, building, milling and baking. Verify unassigned rotation, daily rest, dismissal and staffing shortages.
- [x] 1.3a.1 Verify named and automatic forestry, grove boundaries, full rack relief, resumption, delivery and restore.
- [x] 1.3a.2 Check Village staffing and existing timber controls in both player orientations.
- [x] 1.3b.1 Test distinct staffing, rotation, shortages, reassignment, rest, suspension and saved delivery.
- [x] 1.3b.2 Add two optional farm roles and inspect their status without taking over a worker.
- [x] 1.3b.3 Verify the integrated simulation, strict specs and both Mac player orientations.
- [x] 1.3c.1 Verify named and automatic crew, rest, departure, replacement, in-flight saves and physical delivery.
- [x] 1.3c.2 Expose the same crew editor at sheds and the post, preserving quantity and priority controls.
- [x] 1.3c.3 Verify both player orientations, Release simulation and strict coverage.

- [x] 1.3d.1 Test camp hiring, optional village limit, priority and blocked work, replacement, cancellation, tool custody and recovery.
- [x] 1.3d.2 Surface the shared crew and site priorities in Village and verify both layouts and the automatic opening.
- [x] 1.3e.1 Test independent mill and bakery appointments, rest, reassignment, batch custody, shortages, release and recovery.
- [x] 1.3e.2 Verify the shared Staff controls and bakery options in portrait and landscape with same-build restore.
## 2. Local logistics
- [x] 2.1 Give the farmhouse, mill and bakery bounded inputs and outputs. Trace one loaf to supper with and without a post.
- [x] 2.2 Route direct to demand. Test road timing, full stores, cancellation, blocked bridges, private stock and restore in transit.
- [x] 2.3 Verify local counts and active deliveries in both player orientations and retain same-build recovery.
- [x] 2.4 Verify forge fuel custody through both mining trips with production running.
- [x] 2.5 Keep all 56 meals in the guided opening and check priority under a labour shortage.

## 3. Fields and personal gardening
- [x] 3.1 Designate fields, choose crop and replant policy, stagger sowing, maintenance and harvesting across beds.
- [x] 3.1a Verify boundaries, staggered jobs, crop changes, finite rounds, seed custody and recovery.
- [x] 3.1b Add field orders, preview and visible beds and verify both player layouts and the existing opening.
- [x] 3.2 Use the same soil and seeds for personal hoeing and repeat planting. Trial six crops and compare yield, growth and uses.
- [x] 3.2a Check row custody, crop timing, competing ground, delivery and village uses.
- [x] 3.2b Show seed choices and row actions and verify both layouts and restore.

## 4. Visible production
- [x] 4.1 Show actual inventory and carried loads along the loaf route. Verify by watching five minutes without menus on phone and desktop.
- [x] 4.1a Replace static props with exact local stock, carriers, baking state and the four-loaf hall display.
- [x] 4.1b Verify a five-minute menu-free shift in phone and desktop layouts and record device gaps.
- [x] 4.2 Extend proven local storage, deliveries and working animations to fishing, forestry, mining, construction and smithing.
- [x] 4.2a Match carried bread to the grip and show fresh fish at delivery.
- [x] 4.2b Connect timber, quarry, construction and metalworking visuals to real stock and working poses.
- [x] 4.2c Exercise handoffs and reduced motion in the player and compare captures.

## 5. Priorities and stewardship
- [x] 5.1 Show output, staffing and blockers. Offer separate production and hauling priorities and optional stock targets.
- [x] 5.1a Separate labour, food and timber dispatch decisions and support optional workshop targets.
- [x] 5.1b Show today’s output, staff, blockers and controls in the inspector. Preserve same-build settings.
- [x] 5.1c Check competing orders, fallback, custody, recovery and both player layouts.
- [x] 5.2 Compare a shortage before and after intervention. Verify Liv can manage an unattended village and resume after override.
- [x] 5.2a Compare a late shipment, commitments and meals in matched towns and observe unattended growth.
- [x] 5.2b Allow a planning pause without dismissing the mayor and show daily supper coverage beside bakery delays.
- [x] 5.2c Verify both handoffs, save and restore, dawn and both player layouts. Record the limits of the comparison.
- [x] 5.2d Keep mayor decisions private, vary review intervals within bounds, remove fast expansion and test continuity.

## 6. People, regions and magic
- [ ] 6.1 Balance experience, tools, traits, relationships, happiness and housing against automatic and personal play.
- [ ] 6.2 Compare viable regional starts and test harbour trade for missing goods.
- [ ] 6.3 Return from a discovery, change production and save the result. Extend the proven loop to the remaining discoveries in the design.

## Across every phase
- [ ] Replay settlement-first and resident-first journeys, cancellation, pause, same-build restore and foreign-build rejection. Track phone, desktop and web evidence separately.

## 1.1 evidence

The initial regression failed at “Keep workplace during personal play”. After the fix, `dotnet run --project Tests -c Release` passed 57 groups, including the loaded return, single hall credit, roster switch, replacement, suspension and malformed pickup. The packaged Mac player passed the full `-valleyProof` in [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResumeJob.png) and [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResumeJobWide.png) including save recovery and foreign build rejection. Replay the focused proof with `-valleyScenario forager`. The proof calls the same handback action as the button. Physical touch and live web acceptance remain open.

## 1.2 evidence

The first test failed because the hut forgot the experienced fisherman. The two-hut test also caught dispatch ignoring priority for the last meal. With both fixes, `dotnet run --project Tests -c Release` passed 58 groups including mixed food, independent fishing, loaded takeover, restore, replacement, duplicate and missing workers, and two appointments competing for one meal.

The full packaged Mac proof passed in [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/NamedFisher.png) and [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/NamedFisherWide.png) with save boundaries. It restores a cast, enters personal control, checks that gardening did not start, uses the [Resume job](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FisherResume.png) action and verifies the first delivered catch. Repeat with `-valleyScenario fisher` alongside `-valleyProof`. The two-hut priority regression is covered in simulation. Physical phone taps and live WebGL acceptance remain open.

## 1.3a evidence

The initial check failed at “Appoint a cutter”. All 58 groups subsequently passed with `dotnet run --project Tests -c Release`. Tests include full-rack relief at a quarry, takeover during a loaded trip, automatic staffing, both species, same-build restore and marking a grove before the last seed is spent.

Full Mac proofs passed in portrait and landscape before #84. After integrating Runa-only play, both `-valleyScenario grove` and `-valleyScenario rack` passed alongside `-valleyProof` at 390×844 and 844×390. See [Staff](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ForesterStaff.png), [wide Staff](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ForesterStaffWide.png) and [rack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageRack.png). Physical touch and live browser play remain open.

## 1.3b evidence

`dotnet run --project Tests -c Release` passed 59 groups. The first new test required a second appointment slot. Coverage includes automatic rotation, independent role selection, missing or busy hands, rest and dawn, full stock, no seed, invalid identities, reassignment, suspended sowing and exactly one grain and one seed after a loaded restore.

Unity 6000.3.31f1 via `Tools/unity-batch.sh`, `-executeMethod ValleyBuild.Mac`, full `-valleyProof` passed at 844×390 and 390×844. After adding explicit next-worker text and keeping picker identity through roster changes, both sizes passed `-valleyScenario farm-staff` on 6304182. Compare the [farmer tending](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FarmStaff.png) and the [harvester finishing a trip](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HarvestStaff.png). Physical phone comfort and live web play remain unverified.

`openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed. Field drawing and crops remain in 3.1.

After integrating #86, repeated the farm-staff scenario in both orientations. The [farm inspector](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FarmControls.png) keeps the demolition warning separate from Staff and shows one delivered seed and one grain.

## 1.3c evidence

Decisions 17, 19 and 27. After integrating #89, `dotnet run --project Tests -c Release` passed 62 groups. The crew tests cover mixed automatic and named positions, appointment conflicts, rest, departure, changing jobs before pickup, saving a loaded trip, duplicate bookings, a suspended mill, hall delivery after downsizing to zero and staffed berry collection.

Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac` passed `-valleyScenario haul-staff` at 390×844 and 844×390 on 0c94673. At the [woodcutter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HaulerChange.png), Erik finishes a cart trip while Signe waits. After two logs reach the hall, the [post](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HaulerPost.png) shows Signe fetching the third. Suspending the post leaves the last log on the rack. Physical phone comfort and live web play remain unverified.

`openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed.

Full Mac player proofs passed at both sizes on 45d6f14. After integrating the building portraits from #91, both sizes passed the hauling scenario again on 57b7a95. Captures above show that final run.

## 1.3d evidence

Decisions 17, 19, 20 and 27. The combined tree at 8ff2227 includes #89, #90 and #91. All 63 groups passed with `dotnet run --project Tests -c Release`. BuilderChecks exercises the camp, automatic cover, competing appointments, changing limits while working, stable ties, missing stone, unreachable gates, cancellation, loan returns and invalid saves.

Full Mac proofs passed before integration at 390×844 and 844×390. Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac` passed `-valleyScenario crew` at both sizes on the combined tree. [Portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageBuilders.png) and [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageBuildersWide.png) show Marta at the hall after restore with both loans in use. The [warehouse](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BuildOrder.png) shows its own crew limit and Very high priority after the hammers return.

Physical device and live WebGL comfort remain unverified.

## 1.3e evidence

Decisions 17, 19, 20 and 27. At 10aa74f, `dotnet run --project Tests -c Release` passed 64 groups. A miller and a separate baker take one grain through to two loaves. Tests cover a replacement mid-batch, a sleeping baker resuming at dawn, an automatic job after release, duplicate jobs, suspension and a miller leaving without clearing the baker.

Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac` passed `-valleyScenario bread-staff` at 390×844 and 844×390. [Erik mills flour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillerStaff.png). After same-build restore, [Signe finishes while Nils is next](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BakerStaff.png). Four initial loaves become six and the [bakery still offers biscuits](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BakeryControls.png).

Physical phone and live web checks remain open.

## 2.1–2.5 evidence

Decisions 17, 19, 20 and 27. At 12fdfda, `dotnet run --project Tests -c Release` passed 65 groups. [BreadRouteChecks](../../../Tests/BreadRouteChecks.cs) traces one harvest to supper with and without a post. It exercises loaded restore, duplicate custody prevention, closed gates, a missing bridge, suspension, demolition, private flour and a store filling before pickup. The same delivery took equal time with and without a decorative road. Social visits now check the actual supper deadline because spare workers may make the next visit on a different day.

Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac` passed `-valleyScenario bread-route` at 390×844 and 844×390. Oskar [collects grain](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FarmPickup.png) and [walks it directly to the mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillDelivery.png). The [oven receives flour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/OvenDelivery.png). The player restored the pickup, loaded trip and oven input. Two loaves reached the hall. Easy's packed supper preserved both and the next supper consumed both.

Physical phone, live WebGL comfort and longer balance trials remain open.

After merging #92 the full Mac player passed at both sizes, including both mining trips with a rack log kept in the pack until smelting. The guided harvest initially left two diners short on day two. When the next meal is short the automatic bakery now takes spare hands ahead of routine work. Both full runs verified 56 meals and eight beds in seven days. The same 65 simulation groups passed with a one-worker priority test. Captures reflect the integrated interface.

## 3.1 evidence

Decisions 17, 19, 20 and 27. Spec 135d9e3 preceded implementation 6930b04. A farm retains its two automatic starter beds. One additional rectangle of up to six beds keeps the first expansion manageable. Wheat and slower, untended barley share grain seed and the mill. The choice changes future sowings only.

- `dotnet run --project Tests -c Release` passed 66 groups including field boundaries, interrupted work, seed recovery and finite rounds. The field checks also run with `-- --dispatch`.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac`. Run the Mac player with `-valleyProof <capture-directory> -valleyScenario fields` at 390×844 and 844×390. Both restored growing barley and a loaded harvester, then delivered eight grain and returned eight seeds in one round.
- [Two corners](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldPlan.png), [field orders](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldOrders.png), [staggered barley](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageBarley.png) and [carrying a sheaf](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldHarvest.png).
- Physical phone, live web and long-term balance remain unverified.
- Both full Mac playthroughs passed before the final screenshot-only refresh. Both focused runs passed again after it. OpenSpec strict validation and the cumulative change check passed.

## 3.2 evidence

Decisions 17, 19, 20 and 27. Spec dd3fbd5 preceded implementation f127971. [Crop table and controls](../../../README.md#play-as-runa) compare growth at normal speed and output. Runa can prepare up to three cells along one grid axis. There is no separate tool purchase. Wheat and barley share farm grain seed. The other four varieties use mixed seed and return by basket. Roots supplement supper. A blanket or remedy can delay a matching dawn warning without meeting the underlying need.

- `dotnet run --project Tests -c Release -- --crops` exercised arrival, steering, interrupted soil, wild seed, six growth periods, custody, supper and dawn. The full Release suite passed 67 groups after preserving queued walking for a loaded porter.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac`. At 390×844 and 844×390 the Mac player passed `-valleyProof <capture-directory> -valleyScenario crops` with Runa, hints off. Restored a three-square row after one sowing and a basket before credit. One hand order plus Harvest focus delivered three servings and returned three mixed seeds.
- [Seed menu](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SeedChoices.png), [prepared row](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PreparedRow.png) and [ripe turnips](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TurnipRow.png). Physical touch, hosted WebGL and long-term crop balance remain open. Next in 4.1, follow a loaf from grain to bread without opening menus.
- Review regression bf5c0f9 covers interrupting an empty cast while preserving a loaded catch. Integrated #98 at 6c218c2, moving root portions and packed-supper coverage into the shared supper plan. All 67 Release groups, both focused crop runs, both full Mac player runs and strict OpenSpec validation passed together.
- Final integration bf6189b retains #97, #98, #99 and #100. All 68 Release groups, both full Mac runs, and both crops scenarios passed on the same game and test files as the merged integration.
- The button-level crops scenario reproduced a nullable selection error in both layouts before 31242e7. Both then passed with the bound Turnip, Hoe row, Hoe 3 squares, Sow 3 and single Plant buttons. The final single Plant spent exactly one grain seed.

## 4.1 evidence

Decisions 12, 16, 17, 19 and 20. Spec 5e364b5 preceded implementation bf5c830. The [bread route](../../../README.md#where-did-the-bread-go) includes captures of each handoff. No changes to recipes, walking speed, storage limits or save format.

- `dotnet run --project Tests -c Release` passed 68 groups. The focused `--dispatch` group covers idle, suspended and restored baking, including biscuits.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac`. At both 390×844 and 1280×720, `-valleyProof <capture-directory> -valleyScenario bread-shift` passed 1,000 observations over 5,000 ticks (five minutes of normal play) in an established Easy village. The scenario starts with empty food stores and a ripe bed. It follows nine events through supper without opening a menu.
- Checks compare visible goods with stock and cargo, including [flour in transit](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CarrySack.png), [two finished loaves](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FreshLoaves.png) and the [four-loaf hall display](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallLoaves.png). Separate checks cover reduced motion, a mixed recipe bench and supper consuming the final two loaves.
- Phone-sized coverage uses the Mac player. Physical phone readability and the live release remain unverified. A worker passing the bench can briefly obscure a loaf.
- Full Mac playthroughs at 390×844 and 844×390 also passed. All 85 OpenSpec items passed strict validation.

## 4.2 evidence

Decisions 12, 16, 17, 19, 20 and 27. Spec 89aa8cd preceded b2e1acb. Integrated the interior work in #106 before final poses dca3737. [Watch the village work](../../../README.md#watch-the-village-work) links the handoffs. Compare [carried bread](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CarryLoaf.png) with the full-sized loaves on the bakery bench.

- `dotnet run --project Tests -c Release` passed 70 groups on the integrated simulation. No changes to the economy, controls or saves. The fisher and quarry worker still deliver directly. The hall tray represents available fresh fish and adds no capacity.
- Built with Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac`. At 390×844 and 1280×720, `-valleyProof <capture-directory> -valleyScenario trade-shift` passed through casting, trout pickup and delivery, chopping, log arrival, plank pickup, quarry work, stone deliveries and a complete kiln and forge order. Checks include reduced motion, actual mesh counts and no charge duplicated in hands. Both `-valleyScenario bread-shift` runs passed the smaller load and normal scale checks over five minutes of game time.
- The first camera angle hid the catch and the hammer. Moved the tray to the left wall and aligned the worker with the anvil. Trees and neighbouring roofs can still obscure tools at some bearings. Physical phone and live web acceptance remain open. Next in 5.1, can a player spot the reason a staffed mill is idle and change the right priority?

## 5.1 evidence

Decisions 17, 19, 20 and 27. Spec 8f6d442 preceded implementation 190cd71. Integrated #108 in 800c49f before the final button changes in 14c8043. [Workshop orders](../../../README.md#workshop-orders) shows the idle mill, delivery preference, working baker and target reached.

- `dotnet run --project Tests -c Release -- --dispatch` exercised competing receivers, queued food pickups, log delivery, targets on the rack and in stores, malformed settings, in-flight work, fallback, demolition and dawn. The full Release run passed 71 groups.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac`. At 390×844 and 844×390 the Mac player passed `-valleyProof <capture-directory> -valleyScenario orders`. Used bound inspector buttons while paused, stepped both sides of the default, restored the two different preferences, supplied grain, watched the baker finish two loaves and cleared settings independently. Both full runs also passed before the final target stepper adjustment.
- Each target is a stopping point for that site’s primary output. Direct stone deliveries and separate biscuit orders have no additional haul queue. A custom target leaves in-progress work alone. Physical phone and live web usability remain open. Next in 5.2, compare a sustained shortage before and after intervention and hand back to Liv.

## 5.2 evidence

- Decisions 17–20 and 26–28. OpenSpec 819a6bd preceded 3874fd9. The owner’s private planning and single mayor amendments 1386fb4 and f1d87ab preceded 5f557c0. Integrated workplace supplies from 80c2565.
- `dotnet run --project Tests -c Release` passed 73 groups. The focused comparison runs with `-- --supper`. In an untouched Easy River Meadow, seed 0, eight people ate for seven days including packed food on arrival. All had beds after four days. Blocked reviews varied within bounds without changing project preference. Night, a pause and same-build recovery preserved progress.
- Two stored loaves and one late sack of flour gave [4 of 8 fed](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SupperLate.png) under ordinary routing and [8 of 8](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SupperRouted.png) when the bakery nearest the hall received flour first. Both baked two. The late pair reached storage by dawn. The preferred trip also worked with a paused mayor and restore in transit. This staged comparison tests travel distance and custody. It does not establish a universally best bakery or balance every seed.
- Unity 6000.3.31f1 Mac player with `-valleyScenario mayor -valleyProof` passed at 390×844 and 844×390. Open [Mayor](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MayorProfile.png) from Tools, [pause](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PlanningPause.png), restore, [resume](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PlanningResumed.png) or [take charge](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MayorVacancy.png). Runa stays selected. The guide and inspector also use Mayor. No fast expansion or decision preview remains.
- Physical phone and live WebGL remain unverified. Next question for 6.1 is how housing, happiness and equipment affect autonomous and personal work.
