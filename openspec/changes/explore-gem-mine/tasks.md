## 1. Safe mine
- [x] 1.1 Replace combat with walkable galleries, ore and gem collection, sales, save validation and simulation tests.
- [x] 1.2 Rebuild the mine presentation and remove combat assets and cues.
- [x] 1.3 Integrate controls, map, illustrated journal and trading post and update decisions and guidance.
- [x] 1.4 Exercise entry, collection, sales, completion, safe return and recovery. Inspect phone and desktop captures, validate coverage and strict specs.
- [x] 1.5 Owner reviews the mine before adoption.
- [x] 1.6 Verify varied persistent levels, depth rarity, reachable ladders and hidden covers.
- [x] 1.7 Check solo Runa can collect before founding and cannot bypass metal requirements.
- [x] 1.8 Retire combat-only smith purchases and guidance. Verify remaining commissions, clothing and ore sources.

## Trial evidence

- Run `dotnet run --project Tests -c Release` and the focused `-- --gem-mine` check. The Release suite passed on the mine. The focused run exercises 64 seeds × 6 levels, deposit and shaft access, cancellation, rock clearing, both specimens of each variety, sale through zero, purse limits, invalid saves and metal extraction.
- Build with `ValleyBuild.ProofMac`. Use `-valleyScenario gem-mine` at 390×844, 844×390 and 1280×720. The runs passed. The script walks to the arch, positions Runa beside each seam and shaft, and activates the player controls for extraction, clearing, descent, return and sale. It checks paused restoration underground and all six journal entries after selling the last quartz and reloading.
- Inspected Entrance, Seam2, Pick0, Ladder0, Ladder1, CrystalChamber, Collection, Sales and Remembered across the player runs. The first run exposed a solo shop storage access before founding. The solo route now opens just gemstone sales. Later captures show clear ladder rungs and crystals beside Runa. The actual generated path is tested in simulation. The scripted captures do not establish human navigation or touch comfort.
- Mac scenarios map-dungeon, copper, solo-trails, nordic and recovery passed. The smith-order proof passed after removing the obsolete spear commission. Rod and VillageOrder show the four remaining orders.
- Validate with `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. Keep this change active for owner review. The trial uses six persistent levels with two specimens per level and prices from one to six coins. Review how easily the player recognises a covered shaft, returns to the surface and finds the trading route.

## Stone and rail
- [x] 2.1 Verify CC0 source and reproduce reduced rock geometry without shipping scans or textures.
- [x] 2.2 Model original connected track, siding and end stop, preserve routes and inspect matching Mac phone and desktop captures.

Poly Haven Boulder 01 and Rock Face 02 reduced to 64 faces each. Re-running `uv run Tools/mine_stone.py` reproduced the same file. The first player run showed a hidden cart and post beside the branch. Lowered the edge, moved the post and joined the siding at the actual curve midpoint. This comparison is retained in Git.

## Original kit
- [x] 3.1 Replace the comparison with ten original reusable silhouettes and matching fittings.
- [x] 3.2 Inspect and compare player captures at gameplay scale, verify routes, CI and review.
- [x] 3.3 Owner selects the visual direction before merge.
- [x] 3.4 Document the reusable fidelity rule, preserve references outside Assets and compare close and gameplay views.

The CC0 comparison at 5e3c0ccb and the original kit passed ProofMac gem-mine at 390×844, 844×390 and 1280×720, map-dungeon at 390×844 and copper at 1280×720. Compared the same entrance across all three versions. The proof samples four inherited bearings and an intermediate angle on successive levels. Inspect Arrival2, Pick2 and LooseRock for close views. The proof camera changes framing for these shots only. The iron-bound cart is visible after lowering the loading edge. Some foreground geometry still visibly dithers near Runa. The [fidelity rule and concept sheets](../../../art-direction.md#model-fidelity) guide review. No physical phone check. The initial mine built for WebGL before the new kit. The custom visual comparison uses the Mac player.

Head 0c144c69 passed coverage, replay and simulation. Codex review reported no major issues. The owner requested more detailed rocks before adoption.

## Higher resolution rock comparison
- [x] 4.1 Refine stone profiles, edge breaks and surface relief while keeping paths and props fixed.
- [x] 4.2 Compare the same entrance, seam, close-up and ladder cover with the previous kit. Verify the player builds and request owner review.
- [x] 4.3 Compare the three study shapes in front and right-side views, verify mapped colour and bump relief on the fitted forms.

## Mine doors and return
- [x] 5.1 Replace ascent and arch exit with direct return from all levels, including pause and mid-strike. Verify starting spot, camp, village and recovery.
- [ ] 5.2 Model the outdoor and indoor thresholds and recessed shaft, verify and inspect the same player views.
- [x] 4.4 Compare the second material pass with the first in the same profile rig and beside Runa. Hold for the owner.

The second mapped pass passed the eight Mac journeys including three sizes of gem-mine. Rendered all three shapes from the front and right. Inspected LooseRock, Pick2, Entrance and Ladder1, checked the public studies against those frames. The full Release suite passed direct return and cancellation. The first MeadowReturn capture still showed the arch on the transition frame. Correct the camera before acceptance.
- [ ] 5.3 Inspect the shaped ladder in close and gameplay views and verify detailed stone geometry across seeds and both phone layouts.
- [x] 5.4 Check the first rendered frame of returning home shows Runa at the correct destination.

- [x] 5.5 Inspect matched player shots of the authored and scanned cover. Record the owner decision before adopting a replacement throughout the mine.

The owner rejected Fractured Slate. The next Mac comparison removed repeated bright bands and increased sampling on large stones. The same fourth-floor shaft was also captured with [Poly Haven Boulder 01](https://polyhaven.com/a/boulder_01) ([CC0](https://polyhaven.com/license)), 66,122 triangles with its 2K diffuse and GL normal maps. The temporary Mac probe replaced only the cover in the LooseRock shot. Its narrower base exposes part of the opening. Neither the probe nor the scan ships. Hold both directions for owner selection.

The Mac proof passed gem-mine at all three sizes, map-dungeon, copper, solo-trails, nordic and recovery. Inspected both ReturnHome and MeadowReturn. The first frame now shows Runa in the meadow. Reviewed Ladder0 close up and Ladder1 at ordinary distance, Entrance and Arrival1–5. The back of the portal still looks freestanding on reverse bearings. The second probe run passed gem-mine at 844×390 and 1280×720. The resulting comparison covers the same camera and actor, separate from the 64-seed simulation check. Human acceptance remains open.

Before integrating the Hillside proof list, WebGL built successfully on 003e964e. Verified the temporary public build through Start as Runa → Map → Walk to gem mine → Map → Enter gem mine in touch-emulated Chrome at 390×844, then inspected the same mine at 844×390. This verifies entry and orientation, not physical touch or a full Web descent. The Mac capture comparison stays separate from the playable build.

Cancelled 5.6 · Fit owner-selected B over the entire opening. Inspect from multiple bearings before and after clearing. Verify Mac and Web builds and retain the merge hold.

- [x] 6.1 Restore the connected tunnels without monsters. Check former cart and entrance positions, routes, safe extraction, clearing and return. Verify gameplay views. The scan was rejected and task 5.6 is cancelled.
- [x] 6.2 Check a new Web trial and obtain owner visual acceptance.

## Connected tunnels · supersedes the earlier visual trials

The owner selected the [original connected galleries](https://github.com/mortenbroesby/beyond-the-hills/blob/c0eb2408/captures/CaveFork.png) without monsters. The side paths use cyan and gold waystones. Reviewed the dark wall boundaries in [Core Keeper](https://store.steampowered.com/app/1621690/Core_Keeper/) and contrasting lit junctions in [Tunic](https://store.steampowered.com/app/553420/TUNIC/). The implementation reuses this game’s own #132 geometry and colours. No borrowed assets ship. The blocked cart and standalone portal positions are now open. The arch sits at the far wall. The timber ladder remains the way down, and Return home works from any level.

The focused Release gem-mine check passed 64 seeds at six depths with both former cart positions open. ProofMac gem-mine passed at 390×844, 844×390 and 1280×720. Map-dungeon passed at 390×844. Compared Entrance, Fork2, Fork4, Seam1, LooseRock and Ladder1. Moved the timber shader channel out of the range used for shaded floor tiles after seeing wood grain on paving. The first portrait frame shows only part of the arch at the edge, with the path ahead visible. The eight public captures loaded in touch-emulated Chrome at 390px. No physical phone acceptance.

- [x] 6.3 Cover cleared gem and metal footprints, movement and same-build recovery on a former seam.

Review on f6ce430a identified invisible seam collisions. The focused Release gem-mine test now walks onto a spent gem at each depth and spent copper, restores the checkpoint while on the tile, then exits to an open neighbour. Unworked seams remain blocked. Copper has a wall to its west, so its test walks out to the north.

- [x] 7.1 Restore C with its visible cart collision and open arrival, keeping cleared seams traversable.
- [x] 7.2 Verify textured stone, recessed ladder, absence of upward ladders, and compare the same shots in player builds. Hold for owner review.

C15 restores the MineStone.cs blob 42623846 from b6648640. 64 seeds × 6 levels passed, with arrival clear, cart blocking only its side and mined seams traversable. ProofMac passed gem-mine at all three sizes and map-dungeon, copper, solo-trails and recovery. Inspected Entrance, Arrival1–5, Pick2, LooseRock, Ladder0 and Ladder1. The first pass left the former ladder lamp unsupported. Moved its bracket to the rear wall. The updated 12-frame comparison loaded at 390px.

- [x] 7.3 Inspect the lamp, ceiling support and narrower ladder in close and normal views. Verify movement, clearing and descent in both orientations.

- [x] 7.4 Inspect the lever-free turnout in the player with the loaded cart still present.

C18 passed all seven Mac journeys. Inspected Entrance and Arrival2 without the lever, TimberSet and Lantern close-up, both phone layouts, the slimmer ladder at Ladder0 and Ladder1, hidden rock, and pickup. The shared lantern and roof supports replace the first pass’s exposed crosspieces.

- [x] 8.1 Model and inspect the stream, mineral colour, harmless retreat and consistent kit detail.
- [ ] 8.2 Verify the original soundtrack, mute and return transitions, reduced motion and player builds. Keep owner approval open.

- [x] 8.3 Compare near-black water and visible moving highlights against the turquoise crossing on both phone layouts.

- [x] 9.1 Verify the proximity mix, ripple, rare stillness reveal, reduced motion and tally stone after extraction in the player.

C22 ProofMac gem-mine passed at 390×844, 844×390 and 1280×720. Compared Stream against C20 and inspected AfterRetreat, Seam1, Seam4 and Spring. The water reads near black with silver streaks. The fifth bay has a marked stone and hanging glowworms above the reflected mineral colours. The top HUD crops some of the overhang in the close landscape proof. The proof checks the distance curve, Nature mute, reduced motion, resting glow, spider retreat, music play/mute/resume and return. It positions Runa for deep shots, so listening through an ordinary approach still needs human review. Verified the one-minute audio loop separately.

First-level mesh samples in triangles: supports 11,550, railway 13,765, water with banks 2,351, lantern 3,024, spider 1,632, shaft 1,900, cover 566, gem seam 854. Counts reflect the silhouette and footprint, with shared mesh instances for lanterns and spiders. Owner approval remains open.

- [x] 10.1 Verify small dark climbers, surface contact, independent motion, proximity retreat and reduced motion in the player.

C23 ProofMac passed gem-mine at 390×844, 844×390 and 1280×720. Inspected Climbers, Stream, Entrance and AfterRetreat against C22. Four spiders use the shared mesh at 16–23.8% of its former width. Each uses its own cap triangle, phase, speed and normal. The player checks movement and the reduced-motion setting and passes a nearby position to the retreat routine. This is a staged close-up, not a physical phone test. The stream and bank mesh now totals 2,414 triangles.

C23 WebGL built and the public preview reached Copper drift via touch emulation at 390×844, then 844×390. Reviewed the entrance captures. Automated play did not follow individual spiders on Web. Moved the focused mine command below the feeder check to avoid #454’s insertion point. Both --quarry and --gem-mine passed in Release on a temporary combined tree with 582766bc. No gameplay changes after C23.

- [x] 11.1 Inspect the dry approach, climbers and retained pools in both orientations. Verify the player and focused mine journey.

C24 supersedes the stream in 8.1 and 8.3. ProofMac gem-mine passed at 390×844, 844×390 and 1280×720. Inspected DryTrack, Entrance, Arrival3 and Arrival5 over dry ground. Climbers, Seam1 and Spring show the retained rock, pools and glowworms. The first-level detail mesh fell from 2,414 to 63 triangles. No change to movement, simulation, music or Nature settings.

Owner approved integration on 29 December 2026. Connected tunnels and the C24 dry approach supersede the threshold and stone experiments in 5.2–5.3. The Web trial above covers connected tunnels. Approval does not establish physical phone audio testing for 8.2. The mine keeps direct movement from #446 and has no pointer travel to empty ground.

## Expedition header
- [x] Share Runa’s header, exercise underground actions and Back, and inspect packaged layouts and controls.

ProofMac mine-header originally failed with Missing Map. It now passes at 390×844, 844×390 and 1280×720 with simulated phone insets. Inspected arrival, held stick at the shop, gallery, pack, gemstones, settings, clock, pause and return. ProofMac red-door (390×844), gem-mine (1280×720) and dotnet run --project Tests -c Release -- --gem-mine passed. WebGL and physical devices remain untested for this pass.

## Journal pack
- [x] Verify Journal → pack → Back → gemstones → Back without moving Runa.

ProofMac mine-header passed the journal pack round trip, settings, clock, pause and return home at 390×844, 844×390 and 1280×720. The surface and underground checks now share the same target assertions.

## Expedition Field kit
- [x] Share the personal dock, preserve contextual actions and check Pack, Actions and Back.
- [x] Inspect portrait, landscape and desktop player views, mining and shop entry.

ProofMac mine-header, gem-mine and dock passed at 390×844, 844×390 and 1280×720 with simulated phone insets. Exercised direct Pack, the nested Actions route, Back, current floor, six seams, loose rock and ladder. Inspected rest, stick, progress and threshold states. ProofMac red-door also passed in portrait. No WebGL or physical-device checks for this change.
