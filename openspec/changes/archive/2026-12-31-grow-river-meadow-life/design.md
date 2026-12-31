## Context

The Builders slots already let players pair workers. ConstructionWork.Release knows which workers are still processing when a project finishes. Build practice currently caps at three. Meetings affect walks and conversation already has authored first and second lines.

## Goals / Non-Goals

Make deliberate pairing worthwhile while retaining solo progress, existing construction costs, the current job duration and the right to refuse a walk. Keep this independent of Unity. Later milestones retain their own art and decision reviews.

## Decisions

Choose the lowest stable face among already skilled, non-adventuring processors at this site before anyone gains practice. A less experienced village builder earns normal practice plus one capped lesson and remembers their first teacher. This also covers a final lesson at two practice. Do not copy the carpenter's special speed. Keep the teacher as a roster slot plus one, with zero meaning none. Resolve their seeded name even after departure. Reject impossible slots, self teaching and insufficient practice. A remembered teacher can break equal meeting and housing ties on a walk. Never manufacture a meeting. Mention the lesson on the third conversation and every fourth visit thereafter.

## Risks / Trade-offs

Faster training may concentrate assignments. Compare otherwise identical solo and shared crews. The extra point and dialogue cadence are tuning. A last-moment active helper qualifies under the same finish rule as ordinary practice. A traveller en route does not. Revisit participation if playtests show abuse.

## M1 player replay

Use the Mac proof player and existing controls with matched seeded villages. Seed hammer experience for the teacher to avoid three unrelated builds. Capture the crew, both Details views, third greeting and walk. Use real construction, clock, conversation and checkpoint paths. Keep setup shortcuts explicit in evidence. No changes to ordinary gameplay.

## M2.1 · Personal ambitions

“I want to see what Marta hopes to do, help her take a walk, and hear her remember the day.” Use one short line inside the existing unspoken profile. Keep the introduction, second conversation, named teacher and household information. Use recurring conversations at the hall or inn for personal recollections. No new button, quest log, reward or compulsory job.

Use names, as the seed shuffles identities across slots. Marta wants to share a woodland walk, Signe a garden visit, Ida a visit to the berry hut. Freja hopes to spend a break at home with a housemate. Erik wants to saw boards, Liv to bake bread, Nils to mill flour and Oskar to build a home. Other neighbours can share a visit to the first workplace in their existing interest profile. Allow a pending destination to break a tie between hobby choices, preserving household priority, work and journey limits.

Observe real batch and construction completion and the existing shared conversation threshold. Store the first day and, for shared breaks, the companion's stable roster identity. Resolve the name even if the friend moves away. Never infer a past meeting from present assignments, stock, home or proximity. Validate the date, identity and kind of memory on same-build recovery. A later day cannot overwrite the first. Keep other starts and foreign build rejection intact.

Compare matching and unrelated work, an interrupted meeting, a change of job, restore, and a repeated event. Replay the book and memory with the packaged player and compare the dock and joystick in portrait, landscape and desktop.

## M2.2 · The evening pair

“I want to follow a neighbour through work and see who they spend their break with.” Keep the rotating first available resident. For scheduled company and games prefer a free friend with the most shared days (two or more). Break ties in the existing rotation. A late joiner uses the same rule and the original deadline. Preserve work reservations, appointed jobs, cargo, control and the founding pair's invitation.

In rain try the Lantern Inn frontage before the usual fire, square and inn order for social time. Only take that detour if travel leaves a full conversation, the gate is known and the guest seat is clear. Use the existing outside visit with no purchase, indoor seat or extra encounter. Retain the usual fallback if the trip cannot fit and keep the existing games policy. No new persisted state. The saved trip already includes the destination and remaining time.

Compare matched days with spare hands, deliveries and rain. Use a founded Meadow fixture with real family membership. Let the clock run through waking, work, play, a shared visit, supper and walking home. Check actual positions and stock, not only activity labels. Capture in a Mac player with the ordinary simulation and compare same-build restore mid-visit.

### Following a public outing

Keep the same card and book. Identify the bonfire, square or recreation destination from the trip as the simulation does. A positive timer on a scheduled outing includes the walk. Distinguish travel from arrival by actual gate position and remaining steps. Do not spend or open another activity. Preserve site visits and greetings. Capture the selected resident on the way and with the friend at the gate, then check Back, role changes and the anchored dock.

For Rest and Sleeping show Home with the existing site name before the generic workplace branch. Let the proof camera settle after time jumps before recording the resident.

### M2.3 · From the square to the door

“I want to see which house I am offering and watch the cousins make it theirs.” Decisions 08, 11–13, 17–18, 27–28 and 30. Show the actual first eligible shared home from the settlement rule. Recheck on acceptance. Show the existing shortage instead when blocked. Only a planner accepting an actual move-in walk follows the carpenter automatically. Keep Back available and leave Runa in control for a personal welcome. Preserve the existing admission and save even if there is no walk near supper.

Use the existing follow card to show the numbered home on shared visits there. Preserve the companion, distinguish arrival and show no workplace label for a home visit. Keep the existing face-based shutters and shared flower box. Verify their appearance after real construction and settlement, before and after a reload. Exercise separate personal pack contents as test inputs with public counts unchanged. No new possessions are awarded for accepting. No new models, save fields or movement commands.

When a moving visitor falls behind in a crowd, use the existing approach path to steer the visible steps around the bend instead of pulling through the wall. Keep the existing spacing, wall clearance, step limit and logical route clock. Check both rendered positions during the conversation on a crowded approach and after restore. Do not shift waiting workers or change cargo, terrain or route costs.

The two guests already stand apart on the square. Use the same two local offsets, rotated with the square, when replacing them with workers on admission. Keep logical coordinates at the square. This removes a first-step shove from a shared origin. The spacing pass caps approach before corrections for walls and other residents. Check final displacement against the existing GrowthChecks ordinary arrival bound of 0.28 tiles per tick.

After the illustrated neighbour book landed, check both facts together. When the displayed friend shares a current home and has one meeting, show Housemates and First meeting. Never infer kinship from a shared address. Keep the existing friendship levels on later days and for residents in different homes.

## M3.1 · A field, a cart and a supper table

“I want to see who is making tonight’s bread, where the flour went and who actually ate.” Watch one ordinary chain first. Interrupt the same chain before counting it as evidence.

### Current player and visual plan for review

The 1280×720 ProofMac bread-shift replay passed 5,000 ticks on the tree delivered in #535. These are staged work sites and supplies with the normal running clock. The three frames below are the starting point.

| Moment | What the player sees | Change to test |
| --- | --- | --- |
| [Flour on the path](../../../../captures/BreadJourney/BeforeCarrySack.jpg) | The worker carries the sack by hand even with handcarts learned. | Fit the existing load to the existing cart for an eligible food delivery. Show the empty bed, loading hands, rolling wheels and removal at the destination. |
| [Busy bakery](../../../../captures/BreadJourney/BeforeBusyOven.jpg) | The oven glows but the workers stand outside. | Show the baker working the dough at the counter before the hot phase. Keep the existing loaf display for finished batches. |
| [Supper](../../../../captures/BreadJourney/BeforeSupperCollection.jpg) | The hall stock changes among people with several different jobs. | Show served portions changing hands. Connect the visible recipients to the recorded plates and distinguish an unserved person. |

Use the same art, scale, silhouettes and fixed tilt. Compare these views again, including all four bearings and intermediate angles, phone and desktop. Inspect motion and contact at working zoom. Preserve free rotation, reduced motion, pause and mute. Keep the owner’s review gates for substantial rendering changes and unfamiliar art. No floating symbols, new visual identity or replacement models.

### Implementation order

1. **Binding and freight.** Drive reach, binding and pickup from the field job and production handoff. Reuse the handcart frame, grip and wheels. Keep the two-log load separate. Use the existing handcart research and hauling role to distinguish a cart delivery from a hand carry. The cart holds the worker’s one actual food load. Its mesh never owns inventory. Show a hand carry before research. Derive load/unload poses from progress and changes of custody. Wheels follow displacement.
2. **Mill and bakery.** Tie milling, flour output, dough work, oven heat and shelf appearance to the current worker, input, recipe clock and ready quantity. Do not light idle ovens or show the same batch both baking and available. Match the same phase indoors and outdoors. Attach short original work sounds to the relevant contacts or running operation, with distance, sound setting and pause respected. Prevent repeat contact sounds on a paused frame or load.
3. **Supper.** Use the actual meal allocation and recorded diners. Preserve the existing automatic meal and clock. Show collection for served residents without drawing extra stock, assigning fictitious plates or dragging distant workers home. Check mixed food, children and a shortage.
4. **Accounting and recovery.** At the last tick before and first tick after each transfer compare source rack, reserved output, worker load, destination, processing, finished product and consumption. Pause and render repeatedly. Interrupt a trip, suspend a receiver, redirect goods, restore and finish. Keep household and personal possessions separate. Reject a foreign build.
5. **Workplace audit.** Enumerate the live building catalogue, including hall, storage, construction and service jobs. For each applicable state record the player view, tool, load, movement and sound. Explain any impossible state from the real rules. Repair missing or misleading cues and replay them before checking 3.1.3. Recheck a busy village for overlapping sounds and rendering cost.

### M3.1.1 · Food cart detail

Use HaulTrip, the existing handcart study and actual FetchFood, DeliverFood and loaded Back tasks. A porter approaches empty and carries one unit after pickup, including a carrier returning to the hall after a receiver closes. Use the existing cart frame, axle, wheels, food meshes and palms. Keep CartLog exclusively for two logs. Do not change work ticks, save fields or shelf ownership. Drive loading from the observed empty-to-full transition and unloading from the last approach to the receiving point. A restore starts from current cargo and never invents a pickup. Use non-musical contact and wheel sounds tied to the existing Nature sounds setting, within earshot and only while running.

### M3.1.1 · Bind the grain

A ripe bed currently stays upright through a repeating sickle stroke, then disappears as a tied sheaf appears in the worker's arms. Keep VillageFields.WorkField in charge of the exact harvest tick. Show cut stems gathering between the hands near the end of the current countdown. Draw the existing sheaf geometry with the loose stalks spread, then close the hands around the existing cord and lift. Suppress standing stalks only for the bed being bound. Cancellation must show the uncut crop again if no harvest was booked. Show no tied sheaf for roots. Use the same bind phase after a same-build restore, with no replayed contacts. Keep all intermediate visuals outside inventory and storage. Use a short original dry stalk sound at contact with the same distance, pause and mute rules as the cart.

### M3.1.1 · From millstone to counter

At 571d8e48 the outdoor sails use frame time and the room drive uses ambient time. A baker rolls throughout the shift while all loaves already appear in the oven. The renderer keeps the complete input on the shelf as it works. Keep ProductionWork.Finish as the only settlement, with no change to bonuses, allocation, duration, research or saved state. Use Work.Processing, recipe, remaining work ticks and interpolation to share a phase between interiors and exteriors. Allow a short final oven phase even for a happy baker whose shift takes fewer ticks. Leave town.Baking as the public busy predicate so work, reports and chimney preheat stay consistent.

Use existing tools, worktops, the moving stone and the village rig. Match the grip to the tool at contact. Represent the input once, at the work surface during production, and return it to the shelf on suspension. Show the real upcoming loaf count in the hot oven only after kneading. Expose actual ready output at completion, allowing for immediate collection. Trigger nonmusical grinding and dough contacts only in earshot of active work, and once per contact even if both room and outside refresh. Do not replay old sounds after restore. Verify a powered or shortened shift, a stopped shift, reduced motion and a reload. Capture both views and compare changes with the bread ledger.

For the player review use the existing side bench as the work surface outside and the existing station inside. Reuse the rolling pin, millstone and loaf meshes. Keep the final 30 work ticks for the oven. The pin stops when the dough leaves the bench. The millstone follows the same remaining work as the sails. Reduced motion holds each pose still while allowing changes in phase. Do not change the art direction, menus or camera.

**Placement after checking the buildings.** Use the mill input bench and the bakery's empty front counter for kneading. The side rack faces away from the oven and remains the flour delivery point. This keeps the baker beside the fire and clears the delivery lane. Use the existing room stock interaction for the ingredient at work. Limit room sound to the occupied workshop.

## Bridge clearance detour during M3

Decisions 09 and 11. The one-tile minimum from rotate-building-plans checks village plans, but CampIssue and HallIssue reach ClearYard directly. A tent can also replace a campfire. Use two complete tiles as the placement margin, measured in the existing fine grid from the outer ramp tiles and sides to the nearest rotated yard cell. Include diagonal corners. Apply the same rectangle to both order directions and checkpoint validation, using actual channel width. Keep the entrance, roads and walking rules unchanged. A rejected preview needs an explanation. Demonstrate the nearest legal site and a failed order one step closer, without relying on the apparent gap at one camera angle.

Use MachineArea for two-by-two works and the same expanded deck as other buildings. Preserve the existing rules for single-cell battery banks, poles and turbines.

### M3.1.1 · Supper collection

ServeSupper records the meal at 20:00. At present ShowChildren stops at 20:00 and an observer sees a stock change without a handoff. For the first few seconds after allocation let a resident with free hands take up their portion and a child swap their pinwheel for food. Keep a working resident's tools, load and route intact. Show their portion at their belt until they have free hands. For an empty plate leave the resident empty-handed and show the unfilled gesture when free. Use the existing cast, materials, isometric camera, lighting and meal palette. Each serving illustrates a receipt, never usable stock. Runa has her own food.

Sample a bounded interval from DayTick and the latest MealRecord. No new timer in saves, second food spend or interruption to work. A brief local dish sound follows pickup, with no replay on restore or repeated refresh. Reduced motion keeps a readable fixed pose. Check the original hall view, the doorstep, a mixed table, an empty table and a loaded worker. Compare the four reference angles and intermediate views at working zoom.

### M3.1.2 · Stop on both sides of a transfer

Use the existing seeded bread shift. Find transitions from the actual simulation in a second copy, so the player can pause on the last tick before each move and again immediately after it. Include a sheaf on foot, a gate, a cart, workshop inputs and processing, outputs, delivery to the hall and service. Check each local display, including the four-loaf limit at the hall. An active batch represents its stored input until completion. Oven previews and diners’ bowls do not add stock. Compare public storage, carried units and local holdings to reported goods and the day's production less consumption. Compare meals against individual records. Repeat an interrupted trip through a checkpoint and a short supper. Use proof-only checks and keep the existing full shift.

### M3.1.3 · What the village currently communicates

Starting point at d92c5d49. Compare Kind in Town.cs with ProductionCatalog.Building, WorkDispatch.Assign, WorkplaceShifts.AtWork and the current world renderers. This is a source inventory for player review. It does not certify any of the four states.

| Place | Current visible work and completion | Remaining check |
| --- | --- | --- |
| Woodcutter | Axe and cut tree, hand lift and log rack | Hear the bite. Separate an empty forest or closed lodge from an idle crew. |
| Sawmill | Incoming log, lever and blade, split timber, stacked boards | Hear the cut with hand and automatic feed. Check power loss, waiting for logs and blocked output. |
| Quarry | Drum and line, loaded skip, new cut, carried stone or copper | Hear loading. Distinguish an exhausted bed, closure and waiting. |
| Farm, Windmill, Bakery | Grain, filled shelves, workbench and cart verified in 3.1.1–2 | Check root crops, waiting versus blocked supplies and orders. |
| Kiln, Blacksmith | Furnace inputs, glow, apron and metal loads | Compare fire, charge, output and interrupted work with sound. |
| Forester, Forager, Fishery | Planting, baskets and patches, casting and trout | Check the field destination and return against depletion and missing assignments. |
| Carpenter, Tavern, School | Joinery and flat pack, shared meal, assigned scholar | Check the outside view of a room job, the result and an unmet order. |
| HaulingPost | Porters travel to other gates | Check an available or missing porter and return. There is no manufactured output here. |
| Hall, Warehouse | Public trays and stored goods | Compare empty, receiving, stocked and full. A warehouse is passive storage without a processing crew. |
| Cottage, FamilyCottage, Longhouse, LoftHouse | Home visits, beds, shutters and occupation | Homes do not run production batches. Check construction, furnishing and arrival separately. |
| Construction and services | Trestle and hammer, frame, commissioning, fuel runs | Check stalled materials, completion, repairs, dismantling and powered yard work, including sound. |

The existing trade-shift, saw-feed and timber captures are the visual baseline for the first group. Keep that lighting, framing and tool motion unchanged. Use the actual axe swing, the blade entering wood and the skip taking the load. Sample the work already being drawn. Never start a second work clock. Suppress first samples, jumps, pause and repeat refreshes. Use local, original non-musical contacts. Limit simultaneous sounds in busy views and keep the player's nature setting and room boundary. Check reduced motion and a newly restored world. Later visual changes require their own evidence and plan.

### W3 · Trial beside the work bay

Compare the [first cut](../../../../captures/WorkShifts/FirstCut.jpg) with the [stopped saw](../../../../captures/WorkShifts/Stopped.jpg). The player should be able to say “I can see the mill is closed before I select it.” Trial a timber stand at the outside corner of the apron, within the existing yard. Use chamfered posts, iron fittings and painted pine in the existing workshop palette. Cross two red rails when the player suspends a site. Put out one ochre rail when the last recorded dispatch reports missing supplies, storage, route or feeder power. Keep normal waiting for staff, growing crops, met targets, idle orders and pickup clear. Active work and completed output retain their own models. Leave the gate, crops, work surfaces and stored units clear. Nothing follows the camera or receives input.

Use the current suspension bit first and the existing shift observation for other obstacles. Avoid the default Flour value before any observation and at dawn. A suspension is immediate even while paused. A feeder waiting for power is different from manual suspension. Never parse Status or rerun dispatch to draw a rail. Keep the mesh reusable and separate from the building key so changes do not replace the site, restart moving equipment or rebuild paths.

Check all eight tracked workplaces in the packaged player. Compare the same saw waiting, obstructed, closing, cutting and ready. Inspect four bearings and intermediate views, reload while suspended, resume, remove and replace. Compare a working-scale view and village scale. Reject intrusive placement, hidden goods, clipping into paths and floating controls. Keep the other trades and service jobs in W3 open.

### W3 · Hear the charge and the blow

Use the kiln rack changing from empty to a firing log and the existing hammer drop reaching the first spark at 1.525 seconds in the stroke. Compare the hand treadle, wheel, electric motor and steam drive without adding a timer. Use two short original effects in the local trade mixer, a low dry crackle and a struck iron ring. Bound each to one voice. Keep the existing distance, room, Nature sounds and large time step rules. A new rack or a restored blow has no previous state. A steady reduced-motion hammer never strikes. A real log arrival remains a contact even with reduced motion. Check empty, active, stopped and completed yards, stored output and returned cargo with real orders and existing camera views.

### W3 · At the bush, grove and bank

The existing forager, grove and fisher replays show the staffing choices. With panels closed a forager and forester currently wait upright over the plot. Reuse the field gesture, existing actor, rod and cargo meshes. Stand off the plant and turn towards it only at the destination. Hold a steady working pose under reduced motion. Leave the staff panel and all input unchanged.

Observe the previous staffed job at its actual work tile and the real change to basket, wood harvest, new cultivated tree or trout. Use the existing local trade mixer with a rustle, soil pat and small splash measured from the patch or bank. Reject travel, hall pickup, gate waits, interruption, a fresh sample and large time jumps. Exclude Runa's personal fishing game. Test orders, missing supplies or assignments, harvest and delivery with the menus closed. Inspect rotation, the ground contact and the full return trip before accepting.

### W3 · From the street to the table

The joinery replay shows the order and destination. The street bench currently has a plane baked into the building and the worker holds the plank throughout. Reuse the working bench plane at the same scale as construction. Rest it on the board, guide both hands on the cutting stroke, then show the existing packed furniture. Never show a second carried plank at the bench. Use the actual remaining work ticks, including powered work. Reuse the tower lamp for attendance. Draw smoke at the tavern flue only while the guests are sharing a loaf.

Use local plane, page and table contacts. Sample the service at the door using the same worker predicates as the room. No first-sample or recovery sounds. Mute, pause and time jumps consume missed contacts. Keep reduced motion steady. Suspended services use the crossed stand. A refused furniture or supper order must leave the bench, table and stock untouched. Check the real plank, delivery, school progress and bread reserve in play, including interiors, matched bearings and phone views.

### W3 · At the trestle

The existing peg contact, three saw strokes with a rest and the unassisted plane run from the builder's timer. Tie a wooden blow, a short rasp and the joiner's scrape to these strokes. Reuse the local trade mixer, with at most one voice for each tool. Dismantling occupies a shell without a production site. Follow its worker at the gate and keep it outside rooms. Do not ring the smith's anvil for wood.

Sample successive poses at the same job. Reaching the yard, raising the trestle, fetching a loan, fitting an upright, switching tools and first samples after restore are silent. Consume muted, paused, reduced and skipped beats without replay. Compare unfunded or suspended work, resumed construction, completion, hand work without a loan and dismantling. Inspect player motion at normal speed and verify sounds at the source. Keep repair, power and busy village comparisons separate.

### W3 · At the yard entrance

Compare [the suspended cottage](../../../../captures/WorkShifts/BuildStopped.jpg) with the working foundation. Reuse the crossed rails for an explicit suspension and one rail when the next plank or stone cannot leave public stores. Ask the same question as the dispatcher, including timber and sawmill reserves. While a load is on its way, let that carrier speak for the delivery and reassess the next material on arrival. A free builder, a loaded carrier, clearing, fully staged work and an unopened personal camp have different meanings. Avoid implying a shortage from a status string or an absent crew.

Use a ground contact inside the front row, clear of the gate centre and stacked goods. The two-cell cottage extends to the left. Respect facing, the farm offset and the scaled forager. Keep the reservation guide in world space while trees are being cut. Replace the stand when the stage changes and leave completed buildings to their existing rules. No simulation writes, added save fields, new models or map overlays.

### W3 · The miller's bench

The repaired waterwheel turns even with an empty order book. The two millstory replays currently go from repair to the first gift in one frame, and from a checkpoint to the finished journal in one jump. Preserve the wheel and the propped stone. Place the existing bread bench beside the entrance opposite Nils, clear of the door and bank. Reuse the runner stone, grain, striped flour sack and local grinding sound. Show the grain and turn the runner only during a paid batch. Use the same remaining ticks for movement and sound. Keep reduced motion steady and avoid catch-up sounds on pause, mute, large advances or restore. Respect camera distance and room boundaries.

Read the gift flag separately from the paid order. The journal requires taking the gift before making the agreement. Keep both receipts accurate even if an independent simulation has a gift left over. Never add a settlement site, transfer stock on sight, or change the player's actions. Follow both timber routes, restore a working batch, fill the pack before collection and inspect the same entrance through the turn.

### W3 · The winding bench

The current utility-yards Engineer view covers the front of the bench with its controls. Both mandrels spin together using elapsed presentation time, even though only one recipe is under way. Keep the existing canopy, equipment and worker. Wind the copper reel for wire or turn the wooden gear for gears, using paid work ticks for the angle. A powered engineer advances twice as fast. Keep reduced motion steady. Use a short local ratchet or scrape and a final release at the real credit to shared stock. No output waits for a hauler. Reuse the single supply rail and crossed suspension rails inside the pad opposite the gate. Use the existing missing-input and suspension predicates, independent of status text.

Inspect the same order before and after hiring, suspension, recovery, cancellation and completion. Check both rates, a replacement pad, muted and distant views, time jumps and eight angles. Never infer a contact from a first sample or a different machine reusing a pad. Fuel handoffs and other machine types remain separate checks.

### W3 · From the hall to the firebox

The utility-yards Rack and steam BoilerDelivery views establish the stock models. Existing carriers take real timber to these machines, but an empty idle rack and a stalled fuel order look alike. Use the existing ochre and crossed red rails fixed to the rack posts, inside the pad and opposite the approach where the layout allows. Show a shortage only for an outstanding order without a carrier and without a crew slot or eligible timber. Reuse the dispatch source rule, including heat and claims. Suspend takes precedence. Leave log models tied to actual stock.

Sample the same machine's total energy in logs and unspent fuel. A delivery raises that total even if it lights the grate in the same step. A cancellation, a burn and a restore cannot do so. Use the existing local trade contact mixer for a short timber knock. Check demand, suspended stocks, recovery, cancellation before and after pickup, a heating reserve, reduced motion, mute, distance, time jumps, both rack widths and the taller twin. Do not generate an order, delivery or fuel on the presentation side.

The dock rehearsal stops before the first steering capture because it still expects an unsolicited Later control. Match the accepted river arrival and the existing letter rehearsal. Keep both letters unread, the journal reachable and the screen clear during steering. Retain all joystick and role checks. This changes verification only.

### W3 · Lift roots from the bed

The roots replay captures an already carried basket after skipping the harvest. Farmers hoe until a loaded basket appears at carrying height. Use the existing carrot or potato basket and two-hand gather pose over the final eight work ticks. Replace the visible plants with the lift only while the worker is present. Show the real bed immediately on interruption. Reconstruct the lift from work remaining after restore, hold a steady pose in reduced motion and leave wheat and barley binding alone.

Use the local trade mixer for the soil contact and the delivery to the farm gate. Avoid false sounds when walking, cancelling, pausing, jumping, muting, restoring or moving out of earshot. Keep the simulation authoritative. The basket during the lift represents the crop on the bed. The carried harvest returns one mixed seed and two or four servings only on delivery. There is no additional slot in the grain store and no automatic trip to the hall.

### W3 · The last public slot

The hall trays show four public loaves across the village. Warehouse platforms show up to 24 individual items from that building's blue chests. Neither limit measures free space. Reuse the ochre supply rail by the door at a completed hall or warehouse when no local public slot can take another item. A partial stack still admits matching goods. With no public chests the building cannot receive any. Leave item-specific dispatch and the hall's village-wide food count alone.

Read the chests when drawing the existing stop, including while paused. Do not cache a parallel balance or turn a passive warehouse into a staffed job. For the last delivery follow the existing bakery cart to the hall, its unloading sound and the public deposit. A tray refresh, chest edit or restore alone must never play that sound. Check empty, sampled, crowded, full and reopened stores beside each other.

### W3 · A cart beside the loading bay

The crates, spare wheel and direction boards at the hauling post are fixed scenery. The haul-staff replay covers changing the appointed driver in motion but opens the crew controls over the post. Compare the same yard with the map unobstructed. Park one existing empty handcart on its wheels beside the gate when Handcarts is learned and at least one hauling position can take work. It signals availability, never a count of carts or supplies. Before research keep the open bay and show the actual porter at work on foot.

Use the live shared roster and the same free-slot check as dispatch. Show a single supply rail if nobody is ready and nobody has a current haul. Keep the bay clear while the last porter is away, even if a successor is appointed or the crew is cut to zero. A second free position can keep the spare cart out. Crossed rails take precedence on suspension. Leave basic hauling and the original trip untouched. Keep contact sounds with the actual pickup and delivery. A roster edit, a parked cart, suspension and restore are silent.

### W3 · From an empty house to a furnished home

The packaged large-homes replay shows a plain longhouse and loft even after arrival. The home-life comparison shows the cottage sequence of painted shutters, a flower box and carved trim. Reuse those parts at the dimensions of existing large-home windows. Leave the veranda doors and outside stairs clear. Use the same stable resident palette, sharing flag and delivered furniture state as cottages. Leave previews and the personal cabin alone. Evening smoke in River Meadow can rise from the longhouse’s actual ridge hood. The loft has a finial and no flue.

The large-home dining set currently sits directly on the ground near the walking lane. Seat the existing set on the cottage terrace alongside the home, outside all door approaches. Use the local table contact once on transition from a completed unfurnished home to delivered joinery. Do not trigger it on the first frame, on a change of occupants, on pause or after reloading. Let the simulation keep sole ownership of the one-plank order and the physical delivery.

The live construction trace shows two occupants and six beds in each large home but dispatch writes “Two beds”. Use the existing capacity value for the status. Keep the inspector’s separate count of occupied and total beds. Check the home and Back, plus the dock before and after founding. No layout or input change is needed.

The baseline family cottage, longhouse and loft screenshots show Suspend because a numeric comparison sends all later building kinds to the trade controls. Limit those controls to their four trades. Reuse the turf cottage inspector with residents, furnishings, Meals and homes and the existing demolition confirmation. Identify households larger than the four-name space without implying everyone is listed. Use “homes” in the carpenter’s empty state. Recheck order, Back, repeat selection and the adjacent demolition action. Keep construction suspension and the personal controls.

### W3 · Sauna visits

The packaged barrel-sauna replay shows an empty deck, two guests with a lit door and steam, then suspension. It skips the journey between the first two views and ends without an ordinary departure. Follow the actual walk from the pre-visit checkpoint. Compare both endings, including recovery while seated.

Use the existing service light transition and local trade mixer for one short non-musical hiss at the vent. Ignore initial samples, repeated refreshes, reduced motion, muted or distant arrivals, pause and skipped time. Consume the transition even when inaudible. A second guest joining a lit sauna is part of the same visit. No new simulation or save fields.

### W3 · Drive and bank signals

At dfdd7b06 utility-yards and wind-power show panels over the change in supply. Steam shows moving cranks and exhaust, but a stopped converter looks the same with no demand, no fuel or a closed valve. Battery gauges and copper links show stored charge and neighbours. They do not show isolation of a single bank.

Use the existing oak stand at the front sill beside the drive and the bolted rack rails across a battery hatch below the terminals. Crossed rails mean local suspension. One rail means a missing or stopped boiler, empty boiler or missing electrical connection. Keep a supplied idle converter clear. Show neither shortage for a connected empty or full bank nor a new electrical fault when the feeder reserve is protected. Reuse the status checks in the simulation. Avoid a second allocation from drawing each machine.

Use one brief local mechanical contact when an observed resting flywheel starts. Keep passive cells silent. Consume the transition while muted, distant, paused, reduced or skipping, and suppress initial poses on restore. Check live shafts, gauge levels and exhaust against allocation without drawing fuel in presentation. Compare the same equipment with panels closed and through rotation. No changes to delivery, storage, power priority, building footprints or the owner-selected models.

The battery panel already explains a missing pole in its grid row. Preserve the separate stored energy description. In a district blackout a wired bank or dynamo is also isolated. Keep its suspension higher priority and leave a mechanical engine independent.

### W4 · Initialise the threshold with the world

The Mac development player reported MaterialPropertyBlock.CreateImpl during AddComponent before the world could register its assets. The packaged proof player did not flag the same constructor. Initialise the dedicated sill block beside the existing world block in Init. Keep the two separate so stepping through a door cannot overwrite other renderer state. Use the actual profile player to confirm startup and a completed 300-frame sample. Replay both threshold crossings, without changing their timing, art or controls.

The Editor reported an extra Played field on ValleyWorld.Voice in Mac Proof. Mark just this conditional counter nonserialized. Keep the assertion paths and the separate save format intact. Exercise the profile switch and the sound replay in the same project.

### Simultaneous tools

Keep the nearest new hit per trade. Share the level of two close hits (0.78 total source volume) proportionally across new trade voices and any still sounding. Never raise an old tail. Exclude stopped, muted and out-of-range tails before sharing. Leave ambience, cart, food and music channels alone. No extra simulation queries, per-frame collections or changes to visual detail. Exercise deterministic coincidences separately from naturally timed construction. Compare paired frame windows and report presentation waits separately from measured work.

### Trace the assigned load

“I can touch the sack, see who is carrying it between which doors and tell whether it covers the shortage.” Keep the existing worker card and Runa’s neighbour path. Derive a second hit point from the active rendered cargo. Use the closer of body and load within existing selection radii, preserving action tools, visibility and sleeping exclusions. Read pickup coordinates, current receiver and actual cargo afresh, including an empty walk out and redirection to storage. Distinguish numbered workplaces. Do not infer a pickup from a convenient nearby producer. Keep construction and food dispatch autonomous.

On a receiving site separate delivered quantities, incoming assignments and the remaining shortfall. Give suspension, clearing and work in progress precedence over hypothetical shortages. Use existing recipe amounts, project costs, dispatch and stock rules. Keep the current panels, Back hierarchy and role controls. Exercise live pointer selection at zoom, interrupted orders and same-build recovery. Compare desktop and both phone orientations, including the joystick before and after founding.

Pickup coordinates alone can point at a replacement building. Capture the source site number when loading food, retain it on a diverted return and clear it on handoff or deposit. Before pickup use the current reservation. This field records history for the same build only. A garden harvest has no assigned food source.

### Follow the next comparable delivery

“I want to see whether my plank saved the carrier time.” Keep the round-trip and first-crossing advice. Use the existing hypothetical route search with the proposed row for a separate, one-way comparison from a producer gate to a receiving gate or hall. Record the latest completed loaded trip per producer, with numbered endpoints, good, quantity, elapsed simulation ticks, and map revision. Observe real output pickup and acceptance for direct food and returns from ordinary production, including quarry pairs. Exclude redirection, failed custody, and changed layouts. No dispatch, movement or route preference changes.

Compare only a measured route for which the proposed deck shortens walking. Display actual and predicted durations at 1× separately. Freeze the displayed comparison on a valid confirmed order. Cancel spends nothing. Measure the first equivalent complete trip that starts after the deck opens. Use traversed cells to distinguish using the new deck from taking another route. Preserve the comparison in same-build saves, retire a stale comparison on changed geography, and report a result inside the bridge tool. Avoid promising throughput. Compare actual receipts over equal intervals in a controlled village with the same demand.

Use the current bottom panel and buttons. Verify the empty preview, cancel, moving the row, construction, return, restoration, and completed result at three window sizes. Replay the roles from the public start with hints off and keep the dock anchored.

### Return from the crossing

The first player captures show the previous preview line after a row change and the walking controls over an empty stretch of river on Cancel. Redraw the selected deck immediately. Reframe the controlled resident on leaving personal bridge planning without changing speed or sending a movement command. Group the previous result separately from the price of another bridge so the old saving cannot be read as a new offer.

Fit the measured span once at selection, using projected deck extent and the space between the header and the timed offer. Keep manual panning and rotation afterwards.

### M4 · Matched valley review (11, 21, 22, 26, 28)

Keep the ordinary player unchanged for review. In ProofMac start seed 9 River Meadow in a fixed season with known terrain for meadow and managed woodland. Use the existing inhabited valley and a finished second bridge for a working street and crossing. Keep the same seed, world state, camera centre, orthographic size, tilt, bearing, light and clock for each pair. The close view should show grass around feet, species at the woodland edge, both approaches and wear at the doorstep. The wider view should keep continuous open ground, a distinct woodland edge, the direction of the stream and the route into the village legible. Inspect quarter turns and intermediate bearings.

The existing Habitat samples, tree distribution, worn path masks, RiverCurrent and Meadow shader already distinguish moisture, spruce, birch, broken banks, gravel and moving streams. Compare the existing rendering before adjusting any of them. Preserve owner-selected quiet grass, occasional low shrubs, the current tree models, crops and unobstructed ramps. Limit wear to placed roads and thresholds. No change to soil, fish, trees, water simulation, paths, buildable cells, cost, clock, camera controls or regular starts.

Reuse the Play card camera render and restore the target after every reference. Frame the mixed grove beyond the river instead of the three managed firs at home.

### Trial B · A quieter river bend

Use a separate local ProofMac build with only the Meadow shader changed. Retain the source delta as a review patch outside Assets so normal builds cannot select it. Restore the shader after capture and verify byte equality. Do not change the route texture, water geometry, submerged bed, seasons, vegetation placement, fog, visibility, camera, fixed tilt or clock. Reuse world-space grass, patch, grain and flow samples. Break the grey transition with sheltered moss and warm pasture in open light, keep bare stone on the steeper face, let grass interrupt road verges and keep a continuous tread. Leave lakes and the coast alone. Use a lighter broken gravel fringe, less contrast over quiet pools and short white crests over moving shallows. Match seed 9 and all poses of the original set and replay the existing crossing.

### 5.1.1 · From the hall to Nils and back

Persist one route choice alongside the agreement. Derive guidance from the actual pending batch, pack and village stores. No reservations, hidden cargo, artificial reward or second mill. Starting and stopping only change the choice. Neither walking nor a role switch authorises a transaction. Keep the existing eight-second order and wait for an explicit pickup. At the hall use the existing transfer and daily accounting methods after checking both directions in the same command. Offer the exchange only while there is personal flour, no grain already packed and immediate room for grain. If full, store separately to make space. Recheck stock at the press. The player can always use the one-way controls without taking on another trip.

Place the choice on the existing mill card once Nils has given his gift and agreed. Keep Back separate. On the journal front page, after pending time-sensitive requests, show Runa the next leg and an entry back into this same card. Continue to show village priorities in Village view. Start the proof with Play, River Meadow and Runa, repair the wheel and complete the existing journey before starting rounds. Seed shortages only in labelled checks. Inspect the full screen with game-ui-review.

Keep individual transfers in separate fixed slots. A repeat press after a deposit must not become consent to take grain. Say what can be done at the current stop.

### 5.1.2 · A visiting smith and a local apprentice

The existing smith already takes overnight orders at camp, post, cabin and hall. Keep the same service points. Record the day of a voluntary first conversation and a later friendship. Purchases, inspecting or walking do not advance it. The travelling smith stays independent of the resident roster. Use the existing illustrated smith counter for his conversation. Preserve the upgrade comparison and Back route.

After founding, offer Runa one named idle local at the hall gate. Check the same person again at confirmation. Attach the lesson to the worker so departure removes the local skill and a replacement cannot inherit it by index. Allow another lesson if the original learner leaves. Prefer the trained worker on an otherwise eligible forge assignment like existing trade preferences. Trial a tenth fewer base work ticks on actual iron charges, before applying ordinary village and drive rules. No effect on fuel, hauling, output collection, kilns, study costs or knowledge. Tell the player the effect before teaching and identify the teacher and learner at the working forge. Keep one trained local at a time. Never spend the visitor's submitted axe or add a new worker.

### From the red door to village fields · 5.1.2

The existing red door trades quartz knowledge and coins for three mixed seeds and a quarter-grown hand start. Give its receipt a clue. Record the first completed turnip sowing by Runa with that knowledge in River Meadow, including before founding. A player with only ordinary mixed seeds keeps the existing personal crop. Do not infer consent to paint land from a discovery, order a crop on purchase or take a second seed to teach.

Unlock a painted turnip choice beside the other farm roots and show the plot count. Recheck permission in field validation and on recovery. Use the existing turnip plant at all three stages and distinguish its basket contents. Keep the 15 second base growth, existing soil and seasonal rules, mixed seed debit and one serving plus one mixed seed at delivery. The merchant’s head start stays personal. A saved introduction belongs to the settlement even after the original bed is harvested.

### Two cousins on the orchard road · 5.1.2

After taking the seedling, Runa may give a single personal log for a broken cart shaft at the orchard. The orchard card doubles as the record and way back. Use existing portraits and the existing cart at the square. No new models or changes to walking. Choose two unused resident slots, starting with the extra cast variants whose names stay stable when founding rearranges the first residents. Reserve these identities after repair so births and single visitors cannot take them. Count neither mouths nor beds on the road.

Remember travel, arrival, welcome and departure separately. Route the pair through the next eligible family morning at a free square with six neighbours, never evicting another visitor. Keep the usual shelter limit, food, shared home, pack custody, training and admission checks. Release reservations when they arrive or leave. Keep the orchard record after retirement without assigning its story to future visitors. Verify rejected checkpoints and existing ordinary visits.

### The north reach · 5.1.3

Use the west bank upstream of the eastern junction, beyond the starting crossings. Derive the dry landing from the surveyed trunk at each end. Sample the water between them with clearance for the existing painted skiff. Treat every deck as too low until there is a measured underpass. Both ends must be known and the whole run clear before spending. The first repair protects the channel and both landings against new decks, pending orders and sauna decks. Warn about this before confirming. Neither walking nor a fishing order commits the player.

Use one skiff at the first repaired landing. The two independent repairs cost one personal log each. A further log can be loaded and taken back before launch. The skiff can return empty. Count time in simulation ticks, derive position from the same route for either direction, leave the load aboard until Runa takes it and refuse a full pack. Keep custody through role changes and same-build recovery. A cargo run moves no people and creates no bridge for walkers.

First check the simulation independently of presentation. Follow with the world controls, skiff, packaged comparison with walking and full harbour traffic. Reuse existing assets and present the visual plan before rendering work. Keep the pass and return journey open.

### Harbour 3 · Shore controls and freight

Give both openings the same anchored harbour card. Name each landing, offer walks and explain the two visits before the first payment. Show the personal cost, crossing reservation, freight direction and what to do when blocked. Close back to the world for movement. Keep fishing on the bank tray. Read discovered banks from the simulation. Give the landing timber piles, rope turns and worn boards that change after repair. Reuse the clinker hull and mill timber on its seats. Follow the surveyed path and float at river height. Preserve orientation at rest and reverse along the return course. Avoid floating markers and new camera modes.

### Willows delivery comparison

Use a completed, reachable empty sawmill near Willows and the same ripe fir near Bend. Fork before the explicit tree order. Use the same approach and gate at both ends and compare the bank walk with carrying the log aboard the skiff while Runa walks alongside. Count fixed steps through harvest, delivery and the first finished batch. Separately count ticks occupying Runa’s pack and the boat, including any wait before receipt. Confirm that the fresh log returns its seed exactly once. Disclose any fixture supplies, framing, accelerated time and differences from an unassisted journey. A slower voyage is a valid result.

### Sawmill feedback at handoff

The last recorded shift is history. Keep it intact. When a personal delivery fills an empty mill that was waiting for logs, replace its stale shortage message with a receipt until normal dispatch updates it. Preserve unrelated work and failed handoffs.

Use the mill’s actual log count to clear a shortage stop at the same handoff. Preserve the last recorded tick, unrelated stops and the separate suspension override.

### One skiff for the net and market

Keep one hull on the surveyed reach. At either repaired berth an idle empty boat can fish with a trailing net. A loaded boat can trade its one personal log for the market cart’s pair of planks only when that lot is offered and unsold. Mark the same lot sold at launch. No merchant coins or village materials change hands. Settlement is binding through market close. Use the existing 200 ticks per leg. Turn at the opposite landing, replacing the outward cargo once and returning automatically. The fish goes to solo food on collection or into Runa’s hands for the ordinary walk home. Two planks wait together until the pack can take both. Forbid a second order or collection at the turn. Keep orders and receipts through pauses, role changes and same-build recovery.

Keep one shore card with the walk actions, load or take, a distinct one-way dispatch and a labelled round trip. Say what returns, when trade is available and what collecting does. Show the existing trout and two carried planks resting on the seats of the painted hull. Compare at the same bearings as [the timber run](../../../../captures/Harbour/Midstream.jpg). No new camera or character treatment.

### Market journal after dispatch

Read the same sale bits in the remote cart list and at the counter. Mark sold lots by name while keeping available offers visible. At opening the existing cart replay can catch Runa bringing fish home. Let her finish before submitting the walk and verify the ordinary counter sale as well as a remote visit after a boat sale.

### Rowan Pass · Pass 1

Use the surveyed trail twelve tiles beyond the ruined watchtower. Reach its far end on the ordinary walking grid, using the existing rumour card and movement controls. A separate local confirmation spends one personal log marking the way. Only Runa can do this. Survey, walking, inspecting and leaving are free. The marked pass opens an optional relay for future regional merchant visits. This changes trade access, never terrain, building rights or character movement.

Check the connection from the far end through the tower approach to the finished hall gate at dispatch. On a continuous route the new trip takes 200 ticks instead of 400. If access is blocked use the old route. Preserve the route chosen and remaining time through reload and role changes. Keep both regional offers, craft prerequisite, supper and project protections, daily limit and cancellation. The player can inspect the difference at the tower and in Offers. The ordinary merchant stays available if the pass is left alone. No combat or new terrain art.

At the [approved slower pace](../../ease-valley-time/design.md), 400 ticks take 70 seconds at 1×. Preserve this pace when adjusting construction or replay expectations. Use SimulationClock.NormalSeconds for the skiff and merchant forecasts and countdowns. Correct prior timing notes and repeat the player captures. Keep the actual tick counts intact.

### A local action at the pass

Use the existing nearby discovery card above the work controls at the exact trail end after survey. Offer inspection even after opening, retain the journal route and keep walking and payment separate. Respect the ordinary work, pause, resource selection and steering priorities.

### Rowan Pass · Pass 2

Use existing beds, skiff freight and the hall recipe. These are useful ways to prepare, never an arbitrary sequence of unlock flags. The return walk needs an open connected pass and an equipped hammer. Offer a specific free resident at the hall, recheck that person at departure and send both walkers by ordinary routes, at walking pace with a staggered start. The neighbour stops one step short, leaving the marker to Runa. Reserve one worker through a distinct work task. A player can steer away or dismiss the companion. Allow a finite visit and return home independently if abandoned or blocked. Management view does not cancel the invitation.

Only on confirmation at the marker with both present does Runa use her hammer to sign, keep the tool and head back with the neighbour. Remember the co-signer by roster face even if they later move out. No second trade bonus or new terrain art. Keep the existing choice to visit alone. Record transport as freight, with Runa travelling on foot. Show who is going, waiting and remembered through the pass card and existing resident status.

### Waiting at the marker

Return to the map to wait because rumour cards pause the simulation. Treat a stopped Runa at the marker with an active pass companion as occupied in both roles. Calendar time and the guest deadline continue. Once the invitation ends or Runa leaves, use the normal idle timer again.

### Stone circle · first of six places

Use the pine stone and its existing ring in River Meadow. Keep the two permanent, mutually exclusive gifts. Give the player a seasonal reason to visit even after the gift. At the stones, read the first rain or snowfall over the coming seven days, using the same calendar and weather function as the valley. Offer a specific use for the reading, such as a wet midday trout trip, and distinguish rain from snow. Nobody receives supplies for viewing the forecast. Record the day a gift was accepted so a later visit can contrast that season with the present. The journal keeps a route back to the quiet stones. Route nearby actions for the stone and pass by landmark kind so more leads cannot redirect them. Earlier generic scenarios retain their four leads.

### A medicinal woodland on the home bank

Append Violet Wood after the watchtower without consuming random numbers for prior leads. Use the existing discovery footprint, walking approach and selection. Dress the clearing with the existing herb and tree meshes at their game scale. Compare views around the clearing. Preserve walking lanes, bridge exclusions, the first seven leads and non-Meadow journeys.

The two outcomes are exclusive. Collecting seeds uses the mixed garden seed stock, as for a wild patch. The seed heads disappear. Studying leaves the flowers in place and changes the yield of garden herbs at handoff. The skill is permanent. It never credits remedies before delivery or changes growth, seed return, an unrelated crop or the mine lesson. Show the real amount when planting, carrying and receiving. Keep the visit day and outcome through founding, handoff and recovery. Let the player return from the journal to inspect either outcome after a season.

### Reedbank beside a fishable reach

Append a ninth lead without moving prior destinations. Place the existing fisher hut, drying rack and fishers at a dry, walkable approach beside a known fishing spot once reached. Protect the yard through the same bridge exclusion used for village construction and save validation. Keep the skiff channel clear.

Give Runa the same physical custody as a skiff catch. A solo fish goes to her camp supply, a village fish travels home in her hands. The alternative saves 20 simulation ticks (3.5 seconds at 1×) on Runa's ordinary shore casts, including at full skill. Leave ordinary hut work, fishing skill, reeling, species and delivery unchanged. Record the day and one choice. Let the player inspect, leave, decide and follow the journal back next season. Compare all bearings and both openings.

In the first portrait pass, firs in front of the hut hid the roof and both fishers at two intermediate bearings. Keep the sightline around this particular yard clear of tall decorative trees. Retain the bank plants, small shrubs, working woodland and trees planted by the player. Keep both fishers grounded at the terrain height under their feet.

### A crossing with a history

Use a straight, dry-banked River Meadow reach away from the harbour, Reedbank and ordinary openings. Append a tenth lead. Set a quiet stone beside the near ramp so a player can return after either choice. Reuse the game's timber bridge, showing only the surviving boards and exposed posts while broken. Retain the current tilt, controls and placed scenery elsewhere.

A ruined span is impassable and reserves a full bridge approach. Reject overlapping buildings and conflicting bridge work in either order. The stone and its walking approach remain outside the through route. Inspecting and walking away change nothing. Spending one personal plank at the site adds a real deck, reveals the far landing and invalidates routes once. Permit this single restored span during the solo and founding stages. Ordinary bridges still need a hall and a village builder. Salvaging deposits one plank in Runa's pack and removes the ruined crossing. The village can build there later under normal rules. Keep the choice and its season independent of subsequent village construction.

### The abbey scriptorium (05, 11, 15, 20, 27)

Append a fixed home-bank lead without perturbing the other ten. Reuse the finished House of Learning, keeper and manuscript setting. Reserve the building and approach. Runa can leave, carry two loaves or bring back a copy for a scholar. Track the spring or later decision separately from reading it. Only a working scholar at the House of Learning can convert the copy into 20 pooled Knowledge Points once, in addition to ordinary progress. Keep existing plans, purchase conditions and delegation intact. Check invalid dates, unknown gifts, premature readings and hidden claims through shared validation.

At 135° and 225° on the first summer return, decorative crowns covered the rear windows. Extend the existing two-cell scenery exclusion for incidental trees only to five cells around the scriptorium. Keep the normal cutaway for Runa, all terrain and managed timber.

### Snowstead (05, 11, 16, 20, 23, 27)

On the near bank, place two cottages and a tavern with winter growers using the existing models. Reserve the entire row and its open frontage, keep managed trees and the existing leads intact. Inspect in any season. Offer two personal logs together or learn to shelter beds with straw. The lesson adds ten percentage points to eligible winter growth ticks in gardens and farm fields (Normal 50 to 60, Easy 75 to 85). Preserve barley cadence, summer river soil, farm care, tree growth and optional heating. Use the same rule for predictions. Return in winter to see the village and recall the choice without a second benefit.

The winter views put the cottages beyond the central door's reach. Use distance to the row rather than the centre alone. Avoid an extra second from rounding a rate formed by multiplying by a floating point hundredth.

### Five uses of timber (6.1.1)

From a founded village’s Seasons → Readiness, compare a turf cottage, another sawmill, a bridge, fires and the trading post's current bid for one public log. Use the existing village book. Show the shared plank, stone and log balances. Keep planks distinct from raw logs. Compare each alternative independently. Net construction against undelivered active commitments and the timber safeguards using Projects. The first mill can use its own reserve. A crossing needs a spare plank immediately and still requires the separate bank, worker and clearance checks. Show the mill's ordinary yield per log and the logs workshops can draw after heating and machine claims. Forecast fires at current occupancy through spring, excluding future deliveries. Compare selling one log with keeping it, including nights covered, actual daily price and quota. Avoid promising that a future price or dispatch is locked.

Review and Back spend nothing. From the selected row hand off to ordinary placement, bridge preview, winter fires or post prices. Use the existing visit, sale and build controls. Retain all access, owner and location checks. Re-read stock and price when opening the comparison and when acting. No saved choice, new currency or remote sale. Exercise from a normal start and a matched late-autumn save. The full contrasting winter journeys belong to 6.1.2.

The winter Readiness regression failed on the Easy cold-night assertion. FourCottages calls BeginWorkshopProof, which moves the bridge and explicitly switches to Normal. Keep the unmodified Easy crossing for this replay, preserve the two-tile margin and verify Easy through the cold checkpoint. Keep the other workshop trials on their current layouts.

### Two winters · 6.1.2

Stage a Normal village at the end of autumn with heat on, one coin, fourteen nights of fuel and enough food for all but one loaf. Fork a single checkpoint. Hold the logs in one branch. In the other, visit the post for the day 45 order and spend the proceeds and one coin on bread. Advance the regular simulation across all fourteen winter suppers and thaw. Keep the roster and sources fixed by choosing a settlement without new producers or immigration. Compare actual diners, fire use, prices, limits, coins and stores at each transition. Repeat with recovery around the exchanges and final supper. Do not fast-forward the calendar by writing days after the fork.

The six neighbours still provision three fish each day from shore. Exclude garden and tree harvests, keep Runa busy and pause the cottage frame. Count the fish alongside 29 loaves over the last autumn supper and fourteen winter suppers. One unserved diner and two cold nights were observed on opposite branches. Readiness currently says “Last supper served” and “Current needs covered” in both cases. When there are no suppers left before spring, use actual fed and burnt counts and drop the assurance. Keep the forecast for all other dates.

### The mill queue · 6.2.1

Use the real timber chain and the same gates, stock, workers, tools and clock for each comparison. Change one condition at a time. Count actual loads and arrivals, logs waiting for room, sawing time and planks received. Test a genuine storage or labour bottleneck, remove it with a normal player action and check that work resumes without losing cargo. Track logs from the rack through cart, input and conversion to boards. Use a trained axe worker for the skilled labour leg. Keep travel separate from work time. Confirm a player-laid road and compare against grass. Preserve unchanged walking speed, route length and through traffic under decision 02. Use the existing bridge comparison for a change that actually shortens a walk. Keep the two-tile margin.

### A sawyer off the grid · 6.2.2

Use the same mill, crew and two logs from a shared checkpoint. Identify the actual sawyer and follow that villager by face into construction. Compare a staffed cut with a motor and the same setup with an automatic feeder. Use existing grid and building controls. Interrupt a staffed cut and check its slower manual finish. Interrupt a partial feeder cycle, save and restore while stopped and preserve the log and cutting position. Reconnect for the remaining work, collect output, then recover idle equipment and cut by hand. Count every log, plank, component and refund, including hauler cargo. Keep the two-tile margin on bridges. No change to grid priority, rates or recipes.

The motor panel currently reports no supply during a staffed cut and hides feeder progress while waiting. Show the current operator and hand fallback, or the percentage held while the feeder waits. Preserve the millwright drive, idle, paused, missing-input and collection states. Keep the existing panel, equipment prices and confirmations.

The manual return capture showed the installation offer during an active cut. Keep the operator visible after motor recovery. The powered speed comes from the current batch, so display the actual drive ratio, including waterwheel assistance, and use the worker’s locked boost for an active Millwrights cut. Verify the interrupted timer immediately before and after the disconnect and after recovery.

## M7.1.1 · District exports

Use the existing fisher hut, farm, sawmill, warehouse and quarry as the visible anchors of fishing, farming, forestry, trading and industry. Count smoked fish, grain, planks, stone freight and copper sold at the fixed post respectively. A finished, unsuspended workplace vouches for the export, regardless of the supply route. This measures trade, not provenance. Use ordinary prices and reservations. Add one explicit smoked serving for one coin within the four sales, including its movement in food accounts.

Two qualifying sales establish a reputation. Only a higher total replaces it. A leading sale invites one pair at the next free public break, at most once per day. Coalesce invitations and keep a late one until a free day. Fishing stories and timber songs use the fire when available, harvest dancing, merchant meetings and copper demonstrations use the square. Use the existing square as fallback. Preserve first celebration priority, spare hands and supper. Remember the event separately from later leadership changes. Reuse existing architecture, animation and controls.

**Districts 2–3.** Group Districts with the daily order, keeping the tabs and original ordinary sale routes. Require the active workplace for a sale through the district board. Show the five existing building portraits and a one-unit price. Compare the same staffed Meadow with the same initial cargo and studies across five confirmed plans. Verify completed buildings, both sales and two actual attendees through the packaged player.

## M7.1.2 · Green shingles

A settled visiting carpenter, including the orchard cousin, can teach green shingling to a less experienced builder while both finish the same job. Reuse the existing selection of the first skilled mentor, practice caps and stable roster faces. Record the technique separately from ordinary hammer practice. Keep the lesson if the carpenter leaves. Only active graduates present at the finish of a subsequent bakery can apply it. Credit the lowest roster face among qualified finishers before awarding any new lessons. Retain both identities with the site even if people leave. Do not change materials, duration, production, visitor admission or the first teacher.

Show the two names in the village's existing inspection controls. Compare matched ordinary and taught bakeries, reusing the forager hut's existing green shingle treatment on the existing bakehouse roof. Keep the same structure, oven, footprint, ordinary catalogue preview and stages. No new model or visual identity. Inspect the result across bearings before acceptance. Keep owner review for any uncertain new art.

### Household succession trial

Count dawns from birth for local children and adult service from arrival or maturity. Keep the two dates separate because missed meals and lost beds delay growth. Remember the day of the first completed site at which a local graduate actually worked a hammer. Retain the existing lesson and experience rules.

Try one ordinary season (14 adult dawns) as the earliest retirement offer. A serving named builder can permanently retire in favour of a grown local who has finished construction. Require free hands, housing and two available workers remaining. Move only the appointment. Keep stable roster identities, memories, equipment, meals and beds. Preserve the two names through reload and later changes of job. Use the existing village controls and a separate confirmation.

### Snowstead exchange trial

Runa negotiates in person after founding and meeting the growers. An offer alone moves nothing. Village authorises one public shipment, including while Runa is away. Trade two spare planks for three grain or two spare stone for two flour. Protect the timber and project budgets, two stored suppers and room for the incoming goods. No charge to a personal pack or purse. Allow cancellation before settlement. Limit completed exchanges to one per day.

Use a measured round trip between the hall and the settlement frontage. Stop progress on disconnection. Recheck both sides at settlement, retaining goods with their owners until both can transfer. Blocked stock stays pending. Use the existing daily trade account. Record the neighbour's supplies, deliveries and production separately. Begin with three grain and two flour. The leading trade (latest on ties) specialises the growers. On subsequent dawns grain growers harvest up to three grain, or millers harvest and grind up to two grain into flour. Cap each store at twelve. Keep the same simulation clock regardless of camera or role.

After successful trade let a grower travel to an eligible square at dawn. Respect existing guests, housing, meals and roster claims. Require an invitation before joining. Keep a visible origin and contribution. Exercise a later return, both trades, stalled delivery and recovery, including both places' stock and the named arrival. Reuse Snowstead, existing cast and village controls.

**Keep both trades viable.** Depleting the other good would otherwise make an established lead irreversible. In addition to the specialist batch, the growers replenish one unit of the other product per dawn up to its own cap. A unit of flour always records one grain harvested and milled. This gives a depleted secondary flour lot in two dawns or grain lot in three. The first grant stays separate.

### The first Snowstead grower

On a connected dawn after the first delivery, one grower may fill the next eligible single guest place. Use the usual free face at arrival so a prospective migrant cannot reserve the last roster slot from an existing family. Preserve waiting guests, family mornings and lodging. Keep the date, face and origin while waiting and after departure. Match the join day as well as the face to avoid transferring experience to a later occupant. A welcomed grower takes 24 base ticks to harvest instead of 32. Apply normal work benefits and preserve travel, yield, sowing and custody.

### Reading the exchange

After the first gift, enter from the growers in person or from More → Explore and trade in Village. Use one fixed panel. Show grain, flour, planks and stone for both parties, the leading trade and the named migrant. Keep both proposed prices visible before agreement. Explain how to switch roles, how to resolve a shortage and where to welcome the grower. Keep the existing guest forecast and invitation. Closing the panel leaves a pending agreement intact.

### The first half hour

Start from Play → River Meadow → Normal with hints off. Keep the public opening's supplies and people. On foot cook and share supper, found a village, repair Nils's mill, return the gift and mill a second sack from real grain. From a settled village order a woodcutter before travelling to Reedbank. Learn the knot, reload, time the next cast against the same skill and follow the fish home. Check that the woodcutter works while Runa is away. For each start also leave the story alone, pass dawn, reload and continue productive work.

Record elapsed packaged automation time from Play and time on the settlement clock through the outcome. Include sleep in the latter and convert simulation ticks at normal speed. Bound both at thirty minutes in proof only. Record shortcuts and the limits of automated input. These runs cannot establish how long an unfamiliar human needs. Keep proof routes out of the ordinary menu.

### A day with eight residents

Use one same-build checkpoint before the morning harvest on market day. Prepare eight adults, enough homes and food for a guest, a ripe field and the timber Runa will need before the fork. Disclose all preparation. Serialise once and start both branches from the same bytes. In the control, issue no orders, visits or changes to the village. In the other branch, repair the Willows landing, visit Yrsa during market hours, trade a personal log for boards, confirm a useful stretch of road and invite the waiting guest. Keep the ordinary walking rules for roads.

Observe each of the original eight by stable identity during work, around supper and at night. Identify the harvester and record a real delivery. Follow the visitor to a bed. Compare public and personal property, dinner and the quiet hours. Time may advance in batches, but the normal simulation chooses work, routes and social activity. No forced work states, weather changes, restocking or teleports after the fork.

### Leaving the hall for a harvest

Trace the visible position as well as the logical route. Address trapping in the local spacing pass. Preserve the movement limit, walls, stationary residents, route, payments and tick deadlines. Check the original crowded departure in both forks and inspect the field and the return load in play.

### Calendar recovery across players

Use the existing performance players and checkpoint store with isolated trial prefixes. Start with documented legal fixtures. Follow eight adults for a complete week, run through a winter, confirm a builder succession and exercise the full 32-resident settlement. Disclose any prepared calendar, stock, family history or stress state. Advance ordinary simulation ticks in batches and check the actual roster, households, food, heating and builder records. Show the village in play at representative milestones.

Start fresh processes on Mac and separate browser launches with the same temporary profile on Web. Compare resumed outcomes with the uninterrupted simulation. Use otherwise valid encoded foreign-build data to test fallback to a valid same-build slot and refusal when neither matches. Keep normal saves untouched. Use 1280×720, 390×844 and 844×390 and record layout, local player revision and limitations. Keep browser testing on loopback.

### Street comparison

Use the proof player and the existing fixed-tilt camera. Keep the same seed, occupied cottage, road, framing and seasons for future comparisons. Use actual seasonal and weather rules with fixed calendar samples, without advancing work. Compare the same eight bearings on the existing electric village lane before and during a blackout. Check the motion switch against the precipitation renderer, breeze and lighting clock. Measure interleaved normal and reduced frames without capture or file writes, disclosing the sample size, frame budget and hardware limits. No changes to the ordinary game, settings, art, power allocation or simulation. A later proposal must cover any new yard models before trial.

### Yard trial

Limit the new meshes to a proof journey. Use the existing fitted household transform and stable resident palette. Keep kindling on a low covered rack, tuck a pegged wash between family window bays and give the rack a short slatted fence. Attach fittings to the sill so they travel with hillside construction. Keep additions within the covered body, clear of the walking row and table. Catch cuttings below the saw rollers during a staffed cut. Reuse the sawyer journey and check its inventory. No new capacity, collision, saves, interaction or terrain treatment. Compare before and after at matched angles, check furnishing, absence and returned occupants, and review the trial with the owner before extending to ordinary play.

### Matched street and yard runs

Use the same ProofMac binary for the original street and a second run with the trial meshes on occupied cottages. Keep the two existing villages, motion blocks, simulation times and camera turns. Warm the cached meshes before timing, check that they remain present and exclude capture work from the samples. Compare the discovery texture at the same camera and sunrise across motion settings. Include a wide view of the known bank, its mist and the unrevealed ground without changing the saved extent of discovery. Maintain the [lighting and mist direction](../../../../art-direction.md) and the existing ground treatment. This evidence does not authorise ordinary rendering changes.

### Drying outdoors

Use the existing household palette and one or two towels according to occupancy. Let the address choose among three arrangements without adding simulation state. Reuse the same folded cloth, hems, pegs and line. Keep permanent fittings on the fitted structure. Show the washing only in clear daylight using the village calendar, independent of electric power and motion settings. Prove a return to the same dry arrangement after a shower, snowfall and night. Compare the street and both approaches with the previous trial. Keep all changes within the proof build.

### Check daylight after a quiet night

In the quiet village route, advance through the daily boundary and then to day two’s seasonal sunrise using the settlement clock. Save and restore before starting another job. For both quiet routes require day two, daylight and the morning phase after reload. Keep the existing solo sleep, available supplies, household checks and delivery outcomes. Count the extra wait toward both half-hour limits. Record the observed clock and distinguish the earlier night capture from the new daylight view.

In Snowstead, compare a full 15-second turnip at 50% winter growth after the log gift with 60% after learning straw. At 2/7 valley seconds per second the timers show 105 and 88 seconds respectively. Use the garden's displayed forecast calculation after restoring both forks from both openings. Keep explicit expected seconds so a clock or crop regression is visible.

The settled sunrise replay reached Runa carrying an automatic catch. Exercise Fish once while the delivery is still in progress. Verify the refusal preserves the catch, let her walk home, check the deposit and then ask again. Count both trips. Do not clear the load, teleport her or assume a second cast can interrupt a delivery.

### Mill orders on the fourteen-minute day

Decisions 27 and 28. Keep the 160-step mill batch and the existing explicit order. The proof should submit the full journal caption for both individual and recurring orders. Derive the expected time from batch steps and wall seconds per step independently of the journal formatter. Check the displayed duration in a packaged player and follow the paid batch across restore. Keep earlier elapsed times as historical evidence.

### Owner selection and integration · decisions 11, 21, 22, 26 and 28

The owner agreed to continue with both recommended treatments on 31 December 2026. This supersedes the earlier proof-only limits for [ground B](../../../../captures/MeadowPlaces/README.md) and [the revised yards](../../../../captures/Yards/Washing/README.md). Keep the existing habitat distribution, clearings, walking surface and bridge exclusion. Apply the reviewed shader to the existing terrain. Keep the patch as historical evidence.

Create fittings when dressing occupied completed homes. Check the fitted sill once for rising terrain, reuse meshes by palette, address and occupancy, and switch washing with clear daylight. Keep a staffed sawmill's chip tray with the visible cut and outside the stock system. Keep geometry assertions in the proof build. Remove the duplicate yard-street journey. The ordinary street, yards and wash-day journeys inspect the live renderer and compare against the earlier captures. Check the existing rainy frame sample without changing quality or motion settings. Replay recovery on both platforms and review all stories against the integrated tree before archiving.
