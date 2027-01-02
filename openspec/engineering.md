# Engineering roadmap

## Unity priorities

The [full research report](research/unity-audit.md) preserves the options, sources, costs to measure and stop conditions from 28 December 2026. Its [48 Village Lab runs](research/village-lab.md) support later work on the mayor and stories. All three comparisons have run. The owner will decide separately what to retain from each trial. Before changing code, tests, packages or assets, commit strict OpenSpec coverage for the selected trial. Keep the existing visual identity and obtain owner review before substantial rendering changes.

### Character animation

Decisions 08, 24 and 27. The player should see a villager look towards the task, grasp the actual load, move with weight and let go at delivery. Preserve the current [fitted villagers](../art/village-cast/README.md), [Runa](../Tools/Runa/README.md), portrait choices, tool dimensions, work timing and inventory transfers. The retired studies [#322](https://github.com/mortenbroesby/beyond-the-hills/pull/322) and [#348](https://github.com/mortenbroesby/beyond-the-hills/pull/348) provide historical comparisons only.

[Worker contact trial #427](https://github.com/mortenbroesby/beyond-the-hills/pull/427) compared the original delivery, a correction on the fitted rig and Unity Animation Rigging. Marta’s revised hammer draw closed the measured hand gap on both body shapes at frame 84. The delivery still took 437 frames. Two tool swaps remained abrupt and the plank moved directly to the stack.

The fitted solver took 3.65 ms versus 7.60 ms for the graph on Mac and 1 ms versus 3 ms on Web for 32 carriers. These are pose timings. The Mac runs shared the machine and preceded the last handoff revision. Keep the fitted solver as the baseline.

- [ ] Review the latest draw and handoff at normal zoom across bearings and body shapes. Inspect wrist, finger and boot contact, cancellation, pause and reduced motion. Check Runa’s tools and cape separately. See [worker motion](changes/animate-village-work/tasks.md), [hand checks](changes/fit-runa-hands/tasks.md) and [skinning evidence](changes/skin-village-workers/tasks.md).
- [ ] Resolve the trout delivery and sawmill bounds proof failures before claiming full replay coverage. Decide whether to carry any correction into gameplay. If considering a package, compare setup, idle cost, allocations, build size and full frame times on both platforms.

[ResidentRig](../Assets/World/ResidentRig.cs) already builds hand and elbow targets. [VillageMotion](../Assets/World/VillageMotion.cs) uses shared clips, fitted bind lengths and grip correction. [ResidentSkin](../Assets/World/ResidentSkin.cs) can submit bones, while [TravellingGear](../Assets/World/TravellingGear.cs) deforms Runa's sampled vertices. Establish who writes the final pose before attaching a constraint. Do not solve an arm twice or assume that adding an Animator to a renderer will move a sampled mesh. Check independent contact points on the rendered surface, even when the target transforms agree.

### UI Toolkit

Decision 27. “I can find the last person in a busy village, check Free time, return to the same place and follow the person I chose.” The [People comparison](changes/adopt-grouped-interface/tasks.md#following-unity-ui-toolkit-batches) exercised that journey. [Goods](../Assets/Play/EconomyPanel.cs) is a grouped table and remains a later information-density review. [Build](../Assets/Play/BuilderBook.cs) has its own book.

[ListView trial #432](https://github.com/mortenbroesby/beyond-the-hills/pull/432) reached the last of 33 people and preserved the return from Free time. Recycled rows reduced allocations, but median scrolling time barely changed. On desktop a 120-unit content drag moved the existing list 120 units and ListView zero. Both scrollbar thumbs worked. Web used scripted offsets. Physical phone acceptance remains open.

[Shipped change #437](https://github.com/mortenbroesby/beyond-the-hills/pull/437) reuses the illustrated rows in [VillageBook](../Assets/Play/VillageBook.cs) while retaining [pointer capture](../Assets/Play/ScreenLists.cs). On the second Mac scroll pass, p95 allocations fell from 22,918 to 684 bytes per frame. First-pass spikes remain. The [player checks](../Assets/Play/Proof/OpeningAndRecoveryProof.cs) cover reuse, cancellation and reaching the last resident. Keep this control as the baseline for any further comparison.

| Open work | Single place to track completion |
|---|---|
| Review the ListView result, investigate first-pass spikes and audit residual drawing | [Grouped interface 7](changes/adopt-grouped-interface/tasks.md#following-unity-ui-toolkit-batches) |
| Screen density, anchoring, new surfaces, phone and owner acceptance | [Hybrid Fjord 6–8](changes/adopt-hybrid-fjord-ui/tasks.md) and [issue 214](https://github.com/mortenbroesby/beyond-the-hills/issues/214) |
| Unity-specific test runner comparison | [Architecture 4](changes/modernize-valley-architecture/tasks.md#follow-up-choices) |
| Input System and Danish localization, both conditional | [Consolidation 8–9](changes/consolidate-valley/tasks.md#p2--future-decisions) |

### Performance comparison

[Visibility trial #428](https://github.com/mortenbroesby/beyond-the-hills/pull/428) compared six scan paths on Mac and Web. All produced matching output. Burst improved the isolated Mac scan. Job scheduling gave no consistent additional gain. Web ran without job workers or compiled Burst. The isolated Web baseline exceeded the entire live fog step, so it cannot predict frame savings. The trial did not establish a case for migrating to Entities.

The village now [reuses visit routes](https://github.com/mortenbroesby/beyond-the-hills/pull/435), [shares placement searches across doors](https://github.com/mortenbroesby/beyond-the-hills/pull/436) and [reuses wall clearances within each movement pass](https://github.com/mortenbroesby/beyond-the-hills/pull/438). Use this version for future comparisons. Keep the simulation independent of Unity.

[Simulation task 8](changes/streamline-village-simulation/tasks.md#future-work-outside-this-implementation) tracks the remaining decision. Measure direct row access during actual crossings before considering packages. Use the [packaged baseline](changes/measure-valley-runtime/baseline.md) with 32 residents, matched camera paths and restarts. Include frame tails, memory, build costs, replay and visual checks. Keep [route allocations](changes/measure-valley-capacity/tasks.md#follow-up-evidence) separate until the counter is calibrated.

## Mayor and housing

The [January housing checks](changes/archive/2027-01-02-improve-mayor-home-frontage/tasks.md#opening-matrix) cover the inhabited start with the larger hall and current clock. All 12 extended River Meadow runs filled 32 beds by the end of day 36. The [simulation requirements](specs/village-simulation/spec.md#requirement-usable-residential-frontage) cover street access, delegated growth and food for new arrivals.

## Earlier engineering work

[Current P0–P2 consolidation roadmap](changes/consolidate-valley/tasks.md) covers the playable River Meadow openings, autonomy, code boundaries and packaged measurements.

[Architecture work in delivery order](changes/modernize-valley-architecture/tasks.md) starts with the game loop, packaged scenarios and simulation policies. The table below records earlier priorities and evidence.
Keep the same playable settlement and independent C# simulation. Each row ends with a decision. The [first Editor baseline](changes/measure-valley-capacity/tasks.md) and subsequent trials have separate scenarios, ordered tasks and review.

| Order | Player outcome | Trial and decision |
| --- | --- | --- |
| P0 · Checkpoint recovery | Return to a busy settlement after closing the browser | Keep two bounded local slots. [Capacity and restart trial](changes/protect-valley-checkpoints/tasks.md) covers inventory, buildings, explored roads, recovery and foreign-build rejection. [Repeated save timings](changes/trim-checkpoint-work/tasks.md) show remaining Mac pauses. Recheck browser storage after major settlement growth. |
| P0 · Frame and memory baseline | Cross the valley without pauses | [Populated Mac and Web measurements](changes/consolidate-valley/players.md). [Resident refresh and memory](changes/trim-village-refresh/tasks.md). [Earlier baseline and rerun instructions](changes/measure-valley-runtime/baseline.md). [Terrain, save and HUD results](changes/reduce-valley-runtime-costs/tasks.md). [Fog and woodland results](changes/trim-discovery-work/tasks.md). [Woodland reuse trial](changes/measure-woodland-lifetime/tasks.md). Recheck slow departure frames on quiet hardware and Web. |
| P1 · Simulation boundaries | Preserve the order of work and notices at all speeds | [Settlement replay and packaged proof](changes/separate-settlement-policies/tasks.md) cover shared terrain, supply, steward decisions and construction notices. Town owns settlement state, the saved time fraction and commands. [Frame and simulation boundaries](changes/modernize-valley-architecture/tasks.md) separate clock calculations, staffing decisions and Unity notices. [Worker scheduling and settlement load](changes/separate-navigation-dispatch/tasks.md#dispatch) cover skill ties, crew limits and reservations. Next stress more job sites alongside a larger workforce (12, 27, 28). |
| P1 · Balancing | Test changes to meals and production before tuning | [Village Lab](../Tools/VillageLab/README.md) runs matched scenarios. [Evidence](changes/streamline-village-simulation/tasks.md#headless-balancing-results) distinguishes bakeries limited by demand from food that arrives after supper. |
| P1 · Production authoring | Tune the existing economy consistently | [Catalog guide](../Economy/README.md) and [changed-recipe trial](changes/author-production-catalog/tasks.md). Extend the supported supply chains alongside the [village economy milestones](changes/develop-village-economy/tasks.md). |
| P1 · Valley authoring | Create a fourth playable valley without editing gameplay logic | [Willow Inlet trial](changes/author-valley-maps/tasks.md) · [Authoring guide](../Maps/README.md). Use portable presets for procedural terrain. Revisit painted layers when an author needs to place features by hand. Keep the owner review gate for rendering changes (05, 09, 11). |
| P1 · Routing | Keep road previews accurate as traffic grows | Keep the [reusable heap](changes/speed-up-valley-routes/tasks.md). The [BlueRaja comparison](changes/separate-navigation-dispatch/tasks.md#queue-comparison) favors the current queue. Revisit caching when repeated requests dominate busy settlement costs (02, 03). |
| P2 · Presentation | Keep travel and interaction smooth | Only pursue terrain chunks, pooling or Jobs if captures implicate mesh refresh or object churn. Compare four bearings, phone and mouse with owner-approved targets. Keep menus and HUD flows on [UI Toolkit](changes/adopt-grouped-interface/tasks.md). Evaluate Input System separately. |

Keep ECS adoption, wholesale NavMesh replacement and additional streaming packages conditional on measured benefit. [Addressables already loads resident detail](changes/address-resident-art/tasks.md). Check licence, version pinning, Web support, reproducible imports and removal cost before accepting dependencies.
