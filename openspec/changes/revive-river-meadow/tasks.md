## First hour delivery ledger
The owner approved all twelve items. Keep an item open until implemented and verified. Add detailed design and scenarios before coding each further slice.

### Village opening
- [x] 1.1 Test and deliver six housed neighbours, two occupied cottages, a furnished hall and cultivated garden on the public start. Preserve solo founding and both planners.
- [x] 1.2 Weather the hall, add the broken cart, communal fire and unfinished work. Check all bearings.
- [x] 2. Offer sawmill, farmland and bridge restorations with real costs, consequences, optional order and mayor support.
- [x] 3. Show clearance, foundations, frame, enclosure and furnishing with workers and delivery activity.
- [x] 4. Bring families by cart, with temporary shelter, permanent housing or departure and skills that matter.

### Personal progression and trade
- [x] 5. Progress through camp, tent, enterable timber cabin, furnishing and homestead with garden and animals.
- [x] 6. Upgrade visible axe, rod, weapon, backpack and clothing through three tiers, including overnight smith work.
- [x] 7. Place the lumber camp, waterfall, orchard, hunter, stone circle, cave and watchtower with persistent discoveries.
- [x] 8. Bring a merchant cart every third morning with rotating stock, arrivals, trade and departure.

### Valley life
- [x] 9. Add casting, tension, species, size, quality, records and weather or time catches while preserving automatic fishing.
- [x] 10. Give neighbours evening routines, lit homes and Lantern Inn activities, sound and rumours.
- [x] 11. Offer occasional optional village events with named participants and proportionate outcomes.
- [x] 12. Celebrate village growth with decorations, food, dance and a choice of trade, farming, craft or exploration.

### Combined acceptance
- [x] Compare both starting paths over one hour at 1×, with both difficulties and planner choices. Verify packaged mouse, portrait and landscape, recovery and remote integration. Record owner review separately.

### 1.1 evidence · 27 December 2026
- Based on main 13ad755b. The scenario failed against the two-person opening. The initial square also skipped the planner's housing target. With the target restored, seven Normal seeds ran eight days under Marta, served every diner and reached 12–13 residents with valid checkpoints.
- Passed the full Release simulation suite and the extended `dotnet run --project Tests -c Release -- --scenarios` matrix. Four seeds cover both planner choices on both difficulties, including restored control and first supper.
- Unity ProofMac passed `quick-village` at 390×844, 844×390 and 1280×720 and `place-hall` and `meadow` at 390×844. Local player captures under `Builds/Hour-{width}-quick-village` show MeadowChoice (centred, legible), VillageChoice (bottom panel), VillageStart (bottom toolbar) and QuickRuna (right action stack and lower-left phone stick, no desktop stick). The garden falls outside the initial portrait frame. No physical phone or web acceptance yet.
- All six Village Lab tests passed (`python3 -B Tools/VillageLab/test_lab.py`). The broader Mac proof verified foreign-build rejection and current-build recovery, then stopped at frame 44 in the separate workshop fixture (`No solid wheel beside river`). Investigate during construction verification. The full packaged suite remains open.

### 1.2 details
- [x] Seed a staged cottage. Verify unfinished capacity, material custody, both planners, completion and recovery.
- [x] Show the scaffold, repaired boards, broken cart and evening fire without blocking residents.
- [x] Inspect four bearings and the opening journey on phone-sized and desktop views.

### 1.2 evidence · 27 December 2026
- [1.1 merged](https://github.com/mortenbroesby/beyond-the-hills/pull/323) at ed5800ef. Verified the remote tree against the checked PR head. Review confirmed the specification was in its own parent commit.
- Release scenarios passed with four seeds across Easy and Normal, manual and delegated planning, four loose planks, six occupied beds before construction and at least eight beds after work and recovery.
- ProofMac `quick-village` passed at 390×844, 844×390 and 1280×720. Under `Builds/Hour-{width}-quick-village`, Morning0–3 show the frame and hall from four bearings. Morning3 exposes the separated wheel and EveningSquare shows the lit fire, finished housing and anchored bottom toolbar. The hall obscures part of the cart from the initial bearing. These are desktop-player captures, not physical-device acceptance.

### 2 details
- [x] Verify explicit orders, one-time costs, reserves, recovery and all six orderings on Easy and Normal.
- [x] Add Marta’s advice and three projects to the Mayor route and check manual and delegated paths.
- [x] Verify the actual completion effects and packaged interaction including safe exit in portrait, landscape and mouse layouts.

### 2 evidence · 27 December 2026
- [1.2 merged](https://github.com/mortenbroesby/beyond-the-hills/pull/324) at 4f82f1f1. Verified the remote tree. Decisions 01, 08, 11, 12 and 19 guide these optional orders.
- Release scenarios covered both difficulties, all six orderings, both planners, refusal with insufficient stone, no double claim, save recovery, an added bridge, and actual plank and grain output. The first field test produced no grain. Reserving a validated field with the order gave 10 grain on day one under manual planning with a woodcutter and 8 with Marta, in both modes on seed 9.
- ProofMac `restore-village` passed at 390×844, 844×390 and 1280×720. Under `Builds/Hour-{width}-restore-village`, VillageChoice shows the entry cue, Mayor and Restorations keep controls inside the panel, AfterBridge disables the used option and Restored shows the bottom Village toolbar. No personal joystick in Village view. Closing the panel spent nothing. Reopening after recovery preserved costs. Simulated button submits, not physical touch or mouse input.

### 3 details
- [x] Follow the five model states and ordinary deliveries to a furnished home.
- [x] Fit and verify the saw and hammer under ordinary, paused and reduced motion.
- [x] Verify the completed riverside workshop, including its operating wheel.

### 3 evidence · 27 December 2026
- [2 merged](https://github.com/mortenbroesby/beyond-the-hills/pull/326) at f4c8c95f. Verified remote tree. Reused the construction system and added a braced hand-saw stroke to the frame stage.
- Unity ProofMac `cottage-stages` passed at 390×844, 844×390 and 1280×720. Stakes, Foundation, TimberFrame, Enclosure and FinishedCottage under `Builds/Hour-{width}-cottage-stages` follow real labour to two occupants, beds and storage. The toolbar remains on the bottom edge. No joystick in Village view.
- Desktop `worker-motion` passed load, trestle, saw contact, hammer, pause and reduced-motion checks. `river-workshop` passed current recovery and foreign-build rejection, four bearings and the wheel under work, suspension and reduced motion. The old inland placement at (0,7) returned no river bank. The fixture now uses (4,10). Checked the barn's gate-centred geometry including the bound straw at −0.89 and the lower stake and foundation stages.

### 4 details
- [x] Verify paired arrival, capacity, temporary stays, refusal, expiry, housing, training, both planners and recovery.
- [x] Show the cart, luggage, two people and their choices in the square. Check role controls and all viewport classes.
- [x] Recheck growth, food security and solo independence.

### 4 evidence · 27 December 2026
- [3 merged](https://github.com/mortenbroesby/beyond-the-hills/pull/327) at 7bc8005e. Verified the remote tree. The broad Mac run passed the workshop sequence and reached a separate public chest exchange assertion at frame 395. Investigate with personal storage.
- The full Release suite and extended scenarios passed. Four-day cadence restores the existing growth check. Seven eight-day Normal runs under Marta reached 10–11 residents without accepting a pair automatically. All diners ate and checkpoints passed. Tested shortages, suspended housing, duplicate faces, decline, departure, shelter, training and shared accommodation under both planners and difficulties.
- ProofMac `travelling-family` passed at 390×844, 844×390 and 1280×720 using the square in Village view. Local captures under `Builds/Hour-{width}-travelling-family` show FamilyCart, FamilyOffer, FamilyShelter and NewNeighbours. Decisions and close stay inside the square panel. The Village toolbar remains docked and no joystick appears in Village. Runa’s in-person visit and physical touch remain to check in combined acceptance.

### 5 details
- [x] 5.1 Offer a portable tent at a fire, retain direct pitching, verify cooking, sleep, medical recovery, packing, personal storage and public chest transfers.
- [x] 5.2 Build an enterable cabin with a bed, fireplace, chest, cooking, crafting, decoration and a weapon rack.
- [x] 5.3 Add homestead garden and animals. Check independence and subsequent village founding.

### 5.1 evidence · 27 December 2026
- [4 merged](https://github.com/mortenbroesby/beyond-the-hills/pull/328) at 7c74b670. Verified the remote tree. Decisions 01 and 27. The full Release simulation passed including pitching, interruption guards, mid-build recovery, repacking and retrieving the same item after moving.
- ProofMac `portable-home` passed at 390×844, 844×390 and 1280×720. Under `Builds/Hour-{width}-portable-home`, PitchTent and Tent keep actions inside the lower-right panel, TentChest keeps belongings and controls inside one window and Road shows the restored lower-left stick on mobile layouts opposite the quick bar. The proof grants two test logs after lighting the fire. The separate portrait meadow run covers natural gathering, cooking and sleep.
- Desktop `chest-transfer` passed the starting quantity, reserve refusal and round trip. The wider Mac run now passes that exchange and the cottage visit. It later stops at the independent warehouse placement at frame 436. Combined acceptance remains open.

### 5.2 details
- [x] Verify explicit cabin construction, cost, recovery and protection when founding nearby.
- [x] Reuse the room, bed, cooking and chest interactions. Add a fireplace, optional furnishings, craft and a colour choice.
- [x] Follow the cabin from the tent to the interior and back on three packaged layouts.

### 5.2 evidence · 27 December 2026
- [Tent and storage](https://github.com/mortenbroesby/beyond-the-hills/pull/329) merged at 704678e3. Remote tree matched the checked head.
- Decisions 27 and the River Meadow opening. Release JourneyChecks cover Easy and Normal costs, private storage moving exactly once, cooking, sleep, decoration, planing and recovery through a separate hall site with an invitation underway and settlers present.
- ProofMac `cabin-life` passed at 390×844, 844×390 and 1280×720. Under Builds/Hour-{width}-cabin-life, Tent → Decision → Timber → Hearth → Furnished → Returned → Home show the bottom action group, permanent cost, workshop, direct re-entry and doorstep. Rechecked the joystick above the portrait work rows and at the landscape lower-left edge. Repeated portable-home in portrait. Synthetic input in the packaged Mac player leaves physical touch and device rotation open.

### 5.2 exterior
- [x] Distinguish the personal cabin from public cottages and verify the opening, reload, invitation and comparison from four bearings.
- Rebuilt ProofMac and reran `cabin-life` at all three sizes. Home shows blue boards and a honey door after reload. Neighbours0–3 show the cabin surviving invitation and recovery next to a comparison cottage added for this proof. Verified blue and red from four bearings. The planner covers part of the near wall at some angles. Neighbours3 shows both front doors.

### 5.3 details
- [x] Verify optional two-board cost, daily production, recovery, proximity, shelter and village handoff in Easy and Normal.
- [x] Inspect the garden, pair of hens, workbench, harvest and clear doorway on all three packaged layouts.

### 5.3 evidence · 27 December 2026
- [Blue cabin](https://github.com/mortenbroesby/beyond-the-hills/pull/330) merged at 4245cd3f with matching remote tree. Decision 27 remains deliberate. The hens belong to the garden and do not restore ambient wildlife.
- Full Release simulation passed. JourneyChecks exercise both difficulties, the two-board cost, an unavailable and full harvest, remote refusal, one bake per day, invalid future dates, shelter and founding.
- ProofMac homestead passed at 390×844, 844×390 and 1280×720. Inspected Builds/Hour-{width}-homestead Offer, Garden, Harvest and Breakfast. The joystick sits above the portrait work rows or against the lower-left landscape edge. Moved the brown hen away from foreground firs. Checked both hens and the entrance after rebuilding. Desktop cabin-life passed again. Desktop-generated touch layouts leave actual devices open.

### 6 details
- [x] 6.1 Commission and collect five equipment lines. Verify costs, overnight custody, effect, maximum level, recovery and both openings.
- [x] 6.2 Render tier changes on Runa and her tools. Compare all tiers and check switching roles and reloading.

### 6.1 evidence · 27 December 2026
- [Homestead](https://github.com/mortenbroesby/beyond-the-hills/pull/331) merged at fd06cb32. Remote tree matched the reviewed head.
- Decisions 16 and 27. Release tests passed both difficulties and planner choices. JourneyChecks exercise all ten improvements, exact payments, submitted axe and full pack, overnight collection and save validation. TrollCaveChecks verify upgraded counter damage and reduced impacts. Unattended fishers use their existing catch route.
- ProofMac smith-order passed at 390×844, 844×390 and 1280×720. Under Builds/Hour-{width}-smith-order, Pack, Rod, Waiting, Ready, Iron and Forged exercise two nights and reload. VillagePack, VillageOrder, VillageReturn and VillageRoad cover a bag commission at the hall. Inspected the centred book, lower action group and joystick at the lower-left safe edge. Proof fixtures supply materials and position village Runa. Physical touch and in-world equipment art remain open.

### 6.2 details
- [x] Check the three field outfits and held tools with a close view, then verify ordinary play, cave and cabin journeys.

### 6.2 evidence · 27 December 2026
- [Smith orders](https://github.com/mortenbroesby/beyond-the-hills/pull/332) merged at 9e4de39f with matching remote tree. Verified specification parent 543aa50b in the PR history.
- ProofMac field-kit passed at 390×844, 844×390 and 1280×720. The fixture supplies each tier before restoring Runa, chopping, casting and entering a mapped cave. Compared Builds/Hour-{width}-field-kit Front, Back, Axe, Rod and Spear 0–2. Rechecked the scaled-down bag against her braid and shoulders. Foliage partly obscures axe heads during a strike. Fine spear details are small at cave distance. Portrait cabin-life passed with the updated traveller. Real hardware and owner art acceptance remain open.

### Chest scale
- [x] Compare closed and opened caches with Runa, verify the vault and check room selection and private and shared transfers at three viewport sizes.
- [x] Correct the detached joystick seen beside the shared chest in short landscape and verify both layouts.

### Chest evidence · 27 December 2026
- [Personal kit](https://github.com/mortenbroesby/beyond-the-hills/pull/334) merged at 4dc00156 after incorporating packaging changes. Remote tree matched the reviewed head.
- Decisions 16 and 27. Compared the existing 1.35 trail, 1.43 vault and 0.76 room scales with 0.84 in both outdoor models and 0.63 in rooms. The private and public colours and previous room selection envelope remain. No simulation or capacity changes.
- Rebuilt ProofMac with the updated packaging code. Both chest-scale and chest-transfer passed at 390×844, 844×390 and 1280×720. Under Builds/Hour-{width}-chest-scale, Cache, EmptyCache, Vault, OpenVault, CabinChest and SharedChest show size relative to Runa, open lid fittings and the red and blue models. Private and public goods made the round trip. Vault proof positions Runa for the comparison. Checked SharedChest → RoomDrag → RoomRelease with a fixed base at bottom left on short landscape and above the prompt on portrait. Mac input simulation leaves physical devices open.

### 7 details
- [x] 7.1 Make the existing four rumours reachable in solo play and verify the journal, travel, saving and defeat paths including no camp.
- [x] 7.2 Add the lumber camp, orchard, lookout and waterfall with persistent rewards. Expand the hunter’s cabin and stone circle.
- [x] 7.3 Verify the full set in both openings with multiple seeds and packaged journeys.

### 7.1 evidence · 27 December 2026
- [Chest improvements](https://github.com/mortenbroesby/beyond-the-hills/pull/335) merged at 79c5f2bb. Remote tree matched the reviewed head.
- Decisions 08 and 27. Release tests passed both difficulties across four seeds. The longest of 32 solo approaches was 14.4 seconds at 1×. Verified an untouched pack after defeat before a camp, with a fire, with a tent and with a cabin.
- ProofMac solo-trails passed at 390×844, 844×390 and 1280×720. Inspected Builds/Hour-{width}-solo-trails Trails → BrokenArch → AtArch → Invitation → Descent → Restored → MeadowReturn → LostCabin. The lower journal opens the centred rumour card. Runa stops at the arch. Restoring pauses the cave, defeat returns to the meadow and the next trail leads to a room. Touch layouts are simulated.
- [x] Verify the garden bonus, tool pickup with a full pack, fishing benefit, lookout, hunter and surveyor priority. Inspect all seven locations.

### 7.2 and 7.3 evidence · 27 December 2026
- [Solo wilderness routes](https://github.com/mortenbroesby/beyond-the-hills/pull/336) merged at e52284c4. Remote tree matched the reviewed head.
- Decisions 08, 16 and 27. After incorporating #337, dotnet run --project Tests -c Release passed, including 168 legs across four seeds, both difficulties and solo and both planners. Longest leg 9.4 seconds. Checked full pack, no duplicate pickup, surveyor priority, two oatcakes with apples, stronger fishing margin, fog and checkpoint recovery. Rare trout remains with item 9.
- ProofMac seven-places passed at 390×844, 844×390 and 1280×720. Inspected Builds/Hour-{width}-seven-places/Visit* for the seven destinations, Liv, Seedling, Fly, TrailReturn and TrailOrchard. Fixed a portrait overlap above the room actions and made the journey exit the cabin through Outside. Tested the orchard in all four bearings. Replayed solo-trails and chest-scale at 390×844. Mobile input simulated on Mac.

### 8 details
- [x] 8.1 Implement rotating personal barter, persistence, cabin kits and refusal checks.
- [x] 8.2 Show the cart, ring the bell, add journal navigation and inspect the packaged journey in both openings and three viewports.

### 8 evidence · 27 December 2026
- [Seven places](https://github.com/mortenbroesby/beyond-the-hills/pull/338) merged at c91d0b10. Remote tree matched the reviewed head.
- Decisions 16 and 27. Release suite passed. Checked days 3, 6 and 9, time boundaries, personal log prices, stale and duplicate purchases, pack capacity, kit redemption, saved stock and invalid stock. Both difficulties and both planning choices plus solo.
- Rebuilt ProofMac and passed cart-day at 390×844, 844×390 and 1280×720. Inspected Builds/Hour-{width}-cart-day/Arrival, Stock, Cart, Sale and Gone with Road and Square suffixes. Moved Yrsa into view on the near side and turned the shafts away from the visitor. The solo run uses the journal key and both runs pick the cart. Village proof opens the journal page directly. Replayed seven-places portrait and homestead short landscape. Bell trigger checked, physical speaker volume and real touch devices untested.

### 9 details
- [x] 9.1 Verify accurate casts, species, struggles, escape, skill, records, same-build recovery and automatic trips.
- [x] 9.2 Show ripples, fish, line controls, catch and journal. Inspect three viewports and replay ordinary fishing.

### 9 evidence · 27 December 2026
- [Market mornings](https://github.com/mortenbroesby/beyond-the-hills/pull/340) merged at 780ed71b. Review on 1b48b852 was clean. The only changes through 9183236b came from #339. Verified unchanged implementation, green head checks and matching remote tree.
- Decisions 07, 16 and 27. Release suite passed. Verified four species, Silver Falls fly in rain, accurate and short casts, snapped and slack lines, cancellation, invalid tension, skill, single delivery, records, restored fights, automatic fishing and joining a trip.
- Rebuilt ProofMac. Passed long-cast and reeling across 390×844, 844×390 and 1280×720. Inspected Builds/Hour-{width}-long-cast/Cast, Fight, Run, Landed, Journal, Records, VillageLine and Lost. Perch recorded at 22 cm, then a separate Easy village run lost its fish. Kept the fish within a narrow channel and checked the line card against the pack and fixed stick. Phone dimensions simulated on Mac.

### 10 details
- [x] 10.1 Check evening home routines, the square meal, lights and chimney smoke.
- [x] 10.2 Check the Lantern table, timely advice, meal, music settings and departure across both openings and three viewports.
- [x] 10.3 Keep the waiting guest available in an inhabited meadow and replay the inn.

### 10 evidence · 27 December 2026
- [Long casting](https://github.com/mortenbroesby/beyond-the-hills/pull/341) merged at 5038e791. Remote tree matched the reviewed head.
- Decisions 08, 16, 18 and 27. The first inhabited wait sent Runa away to work. Added a waiting scenario before fixing the occupied tick. Release suite passed including both difficulties and both planning choices. The night shift and existing automatic home walks remain.
- ProofMac after-work passed at 390×844, 844×390 and 1280×720 plus lantern at 390×844. Inspected Builds/Hour-{width}-after-work/Supper, Home, Table, Join, News, Meal and Leave. The latter five have Road and Village suffixes. Checked porch fiddle and supper, fire table, lit windows, smoke, button spacing, joystick, one bowl for two coins and a retained coin. Proof uses a kitchen shift and invitation setup then the table controls. Checked loading the existing Loom track, mute and departure, not subjective audio, physical touch or WebGL.

### 11 details
- [x] 11.1 Exercise both requests, alternatives, refusal, expiry, reserved stock, recovery and solo independence.
- [x] 11.2 Inspect the notice, route, choices and replies on three packaged viewports.

### 11 evidence · 27 December 2026
- [Evening life](https://github.com/mortenbroesby/beyond-the-hills/pull/342) merged at 0d61c35b. Remote tree matched the reviewed head.
- Decisions 08, 16 and 27. Release tests passed both difficulties and planning settings, including missing supplies, preserving the last portion, all four gifts, decline, replay, independent travel and expiry. The board path checks SparePlanks before withdrawal.
- ProofMac neighbour-help passed at 390×844, 844×390 and 1280×720. Inspected Builds/Hour-{width}-neighbour-help/Arrival, Mayor, Choice and Reply with Roof and Fall suffixes. A village morning ticks into each notice, then More → Mayor → Requests. Seed and medicine are supplied by the proof for the choice and restore tests. Physical touch untested.

### 12 details
- [x] 12.1 Verify the threshold, real visits, voluntary direction, rewards, reload and refusal to repeat.
- [x] 12.2 Inspect both views, attendance, music, movement, departure and the four options on packaged screens.
- [x] 12.3 Exercise the combined hour, checkpoints and both difficulty and planning choices. Track any remaining owner acceptance.

### 12 and first-hour evidence · 27 December 2026
- [Village requests](https://github.com/mortenbroesby/beyond-the-hills/pull/343) merged at 6bb093b9. Remote tree matched the reviewed head.
- Decisions 08, 16, 18 and 27. Release suite passed. Seed 9 at 1× (3,600 wall seconds simulated as 3,000 game seconds) reached day 13 in all six runs. Both solo runs remained independent. Both manual villages had their six residents fed without input. Under a mayor, Normal gathered on day 8 after 2,031 wall seconds and finished with 14 fed. Easy gathered on day 7 after 1,700 seconds and finished with 15 fed. Two real residents danced. Checked all four outcomes, repeated trade gift, no second gathering and recovery at half and full time.
- ProofMac first-gathering passed at 390×844, 844×390 and 1280×720. Six opening configurations restored and rejected foreign builds on each. Inspected Builds/Hour-{width}-first-gathering/GatheringMenu, Directions, Dance, Turn, Attend, After and Chosen. Tested More → Mayor → Gathering, watching, switching to Runa, walking to the square, letting a day pass and choosing trade. The personal return to Mayor uses a proof shortcut. Music resource checked. Mac with simulated mobile layouts, no physical touch, WebGL or owner playtest.
- Acceptance still to record after integration. The broad historical proof stopped at case 436 during earlier work on the chests. Targeted coverage for both kinds of chest passed.

### Combined replay
- [x] Align the guide with the playable routes, check its title entry and replay the warehouse and hall storage segment.

### Combined replay · 27 December 2026
- [First gathering](https://github.com/mortenbroesby/beyond-the-hills/pull/345) merged at 580fe47f with green simulation, coverage and replay. Verified the remote main tree matched. All twelve gameplay entries above are now integrated.
- Decisions 16 and 27. In the Easy seed 0 settlement the warehouse placement query returns false at (4,0) and true at (4,4). The isolated ProofMac warehouse-chests run now passes frames 427–436 at 390×844, 844×390 and 1280×720, including hall and warehouse lids and shared access. The rest of the unrelated historical sequence after 436 was not replayed.
- ProofMac recovery passed at the same three sizes. Checked Builds/Hour-{width}-recovery/Roadmap and Today from the retained title screen. Contents, chapter navigation, return to title, same-build restore and foreign-build rejection passed. Technical checks here cover a packaged Mac player using simulated touch sizes and desktop input. Owner experience review, physical devices and web remain separate. Keep the change active for owner feedback.
