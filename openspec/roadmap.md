# A three-dimensional valley

For the public roadmap shown in **About & roadmap**, edit [the player roadmap](../Assets/Resources/Roadmap.txt). This page tracks 3D implementation and review.

[Finding a home with Runa · proposed alpha](changes/found-a-home-with-runa/proposal.md) · [Engineering roadmap](engineering.md) · [Capacity checks](changes/measure-valley-capacity/tasks.md)

**M2 in review.** The owner expanded the trial to [all eight residents, warm hall and lush firs](changes/restore-painted-valley/tasks.md) and [four bearings with a solid bridge](changes/rotate-village/tasks.md). Compare the gate and reverse view before M3. M1 cargo approval and the [menu and interface review](changes/refresh-3d-identity/tasks.md) remain open. [Implementation rules](../AGENTS.md#mandatory-openspec-workflow) · [Gameplay epic](../valley-epic.md)

Follow one log from Marta’s hands across the bridge, through a working sawmill and out as a plank delivered to a building site. Let the player take over, zoom out and back in without losing the worker or the load. This is the first acceptance journey for the new world.

Keep Unity, the independent simulation and orthographic camera with four isometric bearings. Preserve the Nordic setting and weathered materials. Simplify the ground and foliage. Review residents, menu and interface separately before replacing the current designs. Use one original art set across scales. Free tilt, stacked cities, fluid simulation, combat and new economic rules need separate design decisions.

## Progress

[A day in River Meadow](changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#story-evidence) is complete across eight milestones and 17 stories. The [integrated replay](changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#integrated-replay) follows eight residents from their first building lesson through supper, winter and succession. The owner chose [mossy banks and weather-responsive yards](../captures/MeadowPlaces/Selected/README.md). The fitted street retained the slow frame intervals seen on the Intel Mac.

[First 30 minutes on a phone](changes/redesign-first-thirty-minutes/study.md) · Selected [targeting policy](changes/redesign-first-thirty-minutes/design.md#selected-interaction) and [playtest gates](changes/redesign-first-thirty-minutes/tasks.md) for both starts. The first playable pass covers the personal action dock, Today and village project previews. Physical phone and newcomer acceptance remain open.

[Resting villagers](changes/archive/2026-12-29-animate-neighbour-greetings/tasks.md) breathe and shift their weight independently while waiting or meeting at a cottage or the square. Reduced motion keeps their stance quiet.

[Village electricity](changes/electrify-village-workshops/tasks.md) · [Quarry and hall bench](../README.md#village-copper-and-parts) supply wire and gears. [Reversible poles](../README.md#power-poles) connect finished sawmills. [Wind generation](../README.md#wind-power) assists staffed saws. [Powered equipment](../README.md#powered-equipment) adds staffed engineering, battery storage, fuel deliveries and an automated plank factory.

[Exploration roadmap](adventure-roadmap.md) · [Three resident discoveries](changes/discover-valley-secrets/tasks.md) use the live valley, ordinary walking and private pack. The [cabin lantern](changes/carry-scouting-lantern/tasks.md) tests personal scouting. The [troll cave](changes/explore-troll-cave/tasks.md) adds an optional five-room expedition beneath the ruins.

[Usable rooms](changes/furnish-building-interiors/tasks.md) · [Visit five buildings](../README.md#go-inside), place private chests and use beds in cottages. The original stool trial is historical.

[Woodcutter deliveries](changes/stack-woodcutter-logs/tasks.md) · The rack shows actual timber from the first deposit through sawmill pickup. Review [the two roles](../README.md#follow-a-log) on a phone.

**[Enter a cottage](changes/enter-cottages/tasks.md)** · Check the black surround, four cutaway views, walking and furniture placement. Verify the same gate on exit and the existing beds in Village.

[Resident implementation roadmap](resident-roadmap.md) · Personal storage, crafting and the first week. Next up are [permanent shops and mines](changes/sustain-valley-resources/design.md) on every map, with blank building interiors in parallel.

**[Resident backpacks](changes/equip-resident-backpacks/tasks.md)** · Try the six quick slots, split a stack and switch tools on a phone. Check density and balance before acceptance.

**[Starting difficulty](changes/choose-starting-difficulty/tasks.md)** · Compare the equipped Easy start with a manual hall order on Normal and the first supper on Hard. Confirm both roles can feed the crew.

**[Long valleys](changes/sculpt-fjord-valleys/tasks.md) and [shore fishing](changes/fish-from-shore/tasks.md)** · Review three isometric starts and one distant journey. Compare a resident cast with a staffed [fisher hut](changes/model-fisher-hut/tasks.md) and a bread-only village. [Harbours](changes/sculpt-fjord-valleys/design.md#later-harbour-trial) stay on the transport roadmap.

**[Resident proportions and close detail](changes/refine-village-detail/tasks.md)** · Check the adult silhouettes in a line and walking with a load. Use the same camera for the timber buildings and check the new roof heights against the workers.

**[Nordic buildings](changes/model-nordic-buildings/tasks.md)** · Review both sawmill drives and the [21 village exteriors](changes/finish-village-exteriors/tasks.md). Model coverage includes placement previews, three phases of construction, workshop machinery and yard stock. Artwork approval, performance comparisons and the remaining non-building world still have separate checks.

**[Village roads](changes/plan-deliberate-roads/tasks.md)** · Compare travel times from the hall, flip the bend and follow a delivery. After version 36 feedback, verify that walking leaves clear grass and that a second route between gates is blocked.

**Two ways to play · M2 interface trial.** [Choose a role](changes/distinguish-play-modes/tasks.md), plan a workshop, then return to Marta. Check whether the player can tell who builds next, find another personal tool and switch back without losing an order. Layout review remains open.

**[Paths beyond the bridge](changes/chart-valley-expeditions/tasks.md)** · Send a hero from the hall, follow a discovery home and spend bakery supplies on longer journeys.

**[Settlement fields](changes/tend-village-fields/tasks.md)** · Try harvest and sowing priorities from the farm. Follow grain back to the hall and check seed return.

**Resident garden · M2 playtest.** [Grow two beds](changes/grow-resident-garden/tasks.md) with the lesson closed. Turn while watching the green shoots ripen. Pack one harvest and give it to the hall, then send the other straight home. Review whether the next action feels rewarding and whether the controls stay within thumb reach. The visual identity and control layout remain open.

**Combined playtest · 20 December 2026.** The [direct first harvest](changes/try-resident-harvest/tasks.md) now shares the map with [quarter turns](changes/rotate-village/tasks.md). With tips closed, turn the camera, find seeds and cancel the preview. Check that the seed count stays unchanged. Confirm planting, then turn again and follow the ripe crop back to the hall. The packaged player checks the harvest at each bearing. Player review of the shortcuts and visual direction remains open.

Check a milestone only after its exit test passes. Link the active OpenSpec tasks when starting each slice, then link archived evidence when it closes. Each row depends on the preceding one. The owner requested an early hall and fir trial to judge the character in context. This leaves M3 and M4 open. Plans below are sequencing guidance, never implementation authority on their own.

- [x] **M0 · Establish the baseline.** At `ad79927`, compare the [settlement](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Settlement.png), [residents](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Folk.png) and [crossing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Crossing.png) with [historical Nordic references 02 and 03](../art-direction.md#reference-order). Terrain and camera already use 3D. Building baselines are measured in pixels. Workers combine painted bodies with modelled legs. Cargo is painted. Keep the baseline in Git.
- [ ] **M1 · Carry solid timber** (20, 24, 26). [First change](changes/start-3d-timber/proposal.md). Compare round bark and pale board edges on a turn, at pickup, after restore and at handoff. Review the grip and silhouette at three scales. **Owner review before expanding the visual conversion.**
- [ ] **M2 · Prove two reusable residents** (08, 24, 27). See the [shared cast trial](changes/shape-cozy-cast/tasks.md). Review [Marta’s first 3D model](changes/archive/2026-12-21-model-marta/tasks.md) against the candidate study. Review the shared rig and grips across all eight residents. Check eight directions, loaded and empty walks, planted feet, chopping and reduced motion. Record time and manual adjustments for each resident. Reject a pipeline that requires repainting each pose. The [fitted roster and player checks](changes/archive/2026-12-28-renew-village-cast/tasks.md) cover all eighteen non-hero models and Runa’s trail packs. See [portrait generation and arrival checks](changes/archive/2026-12-28-match-cast-portraits/tasks.md). [Illustrated speakers](changes/archive/2026-12-28-illustrate-cast-dialogue/tasks.md) share paintings across clothing variants in letters and dialogue.
- [ ] **M3 · Build one operating sawmill** (11, 12, 20). Coordinate with physical construction work before touching sites. Align the gate, foundations, frame and finished mill. Drive wheel, blade and visible stock from existing state. Pause, suspend, cancel and resume without duplicating goods.
- [ ] **M4 · Complete the crossing** (02, 05, 21, 26, 27). Fit actual bridge decking, banks, one tree and a roof around the live route. Check foot contact, emergence, picking, mist and personal follow. Retain existing traversal costs. Run the entire acceptance journey and the first harvest with hints off on mouse and phone. Obtain owner approval before converting the catalogue.
- [ ] **M5 · Prove reuse and performance** (08, 11, 20, 26). Build a second workshop and compare effort with the mill. Replay the same busy village on baseline and candidate at matched resolution, zoom and population. Record frame times, simulation cost, memory and download size on Mac and WebGL including a phone. Agree budgets with the owner before scaling.
- [ ] **M6 · Convert the remaining world** (06–08, 12, 20, 22, 24). Track separate changes for residents and tools, buildings and construction, goods and vehicles in use, woodland and crops, and folklore. [Wildlife is deferred](changes/remove-ambient-animals/tasks.md) pending a dedicated design. Inventory remaining painted world objects in each change. Remove replaced code, assets and tests. Retain illustrated UI and lightweight foliage effects.
- [ ] **M7 · Accept the playable migration** (26–30). Recheck [release conditions](../README.md#build-and-check), controls, same-build recovery, foreign-build rejection, loading and Settings versions, portrait and landscape. Record Mac, Windows and WebGL results separately. Archive only accepted work.

## Valley terrain and next map experiments

[Three selectable valleys](changes/choose-valley-terrain/tasks.md) establish the baseline for decision 21. River Meadow, Pine Steps and Stone Crown now have distinct rivers and support level yards, uphill travel and same-build recovery. The sawmill drive changes with its site. Both drives have the same production rules.

The [crossing trial](changes/build-river-crossings/tasks.md) connects the highlands to a fishable sea and lets players order more than one bridge. Wheel clearance comes from the local bank. Check cursor picking, feet and delivery times after camera rotation and on a phone. Keep a working inland mill available.

Further biome ideas include a freshwater lake or a dry desert landscape. Neither is scheduled. A seeded generator remains a proposal. Require replayable terrain, crossings and opening resources. Test access to timber and the first planks and keep failing seeds as regression cases.

## Later terrain decisions

Decision 21 calls for real travel consequences. After the crossing, specify a separate simulation experiment comparing the cost of a long road with a cutting. Test changed routes headlessly before adding terracing, tunnels or waterworks. Visual slopes alone cannot close decision 21.

## Evidence standard

Use [the camera checks](../art-direction.md#projection) and [player proof](../README.md#captures). Record build, device, resolution, zoom, commands, captures, unresolved mismatches and owner decision in each change. A successful build does not establish art approval. If a slice fails, keep the previous playable build and narrow the change before expanding.
