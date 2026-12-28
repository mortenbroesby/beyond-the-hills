# Engineering roadmap

## Unity priorities

The [full research report](research/unity-audit.md) preserves the options, sources, costs to measure and stop conditions from 28 December 2026. Its [48 Village Lab runs](research/village-lab.md) support later work on the mayor and stories. **Start with character animation, then UI Toolkit.** The performance comparison runs independently. This is a research plan. Before changing code, tests, packages or assets, commit strict OpenSpec coverage for the selected trial. Keep the existing visual identity and obtain owner review before substantial rendering changes.

### Character animation

Decisions 08, 24 and 27. The player should see a villager look towards the task, grasp the actual load, move with weight and let go at delivery. Preserve the current [fitted villagers](../art/village-cast/README.md), [Runa](../Tools/Runa/README.md), portrait choices, tool dimensions, work timing and inventory transfers. The retired studies [#322](https://github.com/mortenbroesby/beyond-the-hills/pull/322) and [#348](https://github.com/mortenbroesby/beyond-the-hills/pull/348) provide historical comparisons only.

- [ ] A1. Record a current worker carrying timber through approach, pickup, turn, walk, handoff and release. Repeat a work swing and one interrupted delivery. Reuse [worker motion](changes/animate-village-work/tasks.md), [hand checks](changes/fit-runa-hands/tasks.md) and [skinning evidence](changes/skin-village-workers/tasks.md). Mark visible defects by frame before choosing corrections.
- [ ] A2. Compare the unchanged pose, a targeted correction using the current rig, and [Unity Animation Rigging](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.animation.rigging.html) on the same worker. Test two-bone inverse kinematics (IK) on each arm with elbow hints and a palm offset in load space. Test constrained head aim separately. Ease in before contact and release on cancellation, loss of target or handoff. Inspect knee direction and planted boot drift before trying foot IK.
- [ ] A3. Inspect palm gaps, wrist twist, finger penetration, tool scale relative to hands and height, working-end contact, head turns and boot sliding through the whole sequence. Check a second body shape and Runa's free hand, held tool and cape on her own path. Compare all four bearings at normal and close zoom, including pause and reduced motion. Show matched captures for owner review.
- [ ] A4. Measure setup, active solve, inactive cost, allocations, total frame time and p95 on Mac and Web for one person and a busy village. Record unsupported cases, cold import and build size. Adopt a correction only where visible improvement survives normal zoom without changing gameplay. Keep the existing path if it wins. Consider clip blending tools only for a demonstrated blending issue.

[ResidentRig](../Assets/World/ResidentRig.cs) already builds hand and elbow targets. [VillageMotion](../Assets/World/VillageMotion.cs) uses shared clips, fitted bind lengths and grip correction. [ResidentSkin](../Assets/World/ResidentSkin.cs) can submit bones, while [TravellingGear](../Assets/World/TravellingGear.cs) deforms Runa's sampled vertices. Establish who writes the final pose before attaching a constraint. Do not solve an arm twice or assume that adding an Animator to a renderer will move a sampled mesh. Check independent contact points on the rendered surface, even when the target transforms agree.

### UI Toolkit

Decision 27. “I can find the last person in a busy village, check Free time, return to the same place and follow the person I chose.” Use **People** for the [first comparison](changes/adopt-grouped-interface/tasks.md#following-unity-ui-toolkit-batches). [Goods](../Assets/Play/EconomyPanel.cs) is a grouped table and remains a later information-density review. [Build](../Assets/Play/BuilderBook.cs) has its own book.

[PeopleRows and PeopleInput](../Assets/Play/Dialogs.cs) currently render visible rows and select by offset. [ScreenLists](../Assets/Play/ScreenLists.cs) captures the pointer. The [packaged proof](../Assets/Play/Proof/OpeningAndRecoveryProof.cs) calls the custom handler directly. Preserve its assertions and also exercise real pointer dispatch through the candidate. A passing test that bypasses the proposed control cannot verify it.

| Open work | Single place to track completion |
|---|---|
| Compare native scrolling and row recycling against the existing control, audit residual drawing and compare costs | [Grouped interface 7](changes/adopt-grouped-interface/tasks.md#following-unity-ui-toolkit-batches) |
| Screen density, anchoring, new surfaces, phone and owner acceptance | [Hybrid Fjord 6–8](changes/adopt-hybrid-fjord-ui/tasks.md) and [issue 214](https://github.com/mortenbroesby/beyond-the-hills/issues/214) |
| Unity-specific test runner comparison | [Architecture 4](changes/modernize-valley-architecture/tasks.md#follow-up-choices) |
| Input System and Danish localization, both conditional | [Consolidation 8–9](changes/consolidate-valley/tasks.md#p2--future-decisions) |

### Performance comparison

The **Compare 2D and 3D Isometric** session owns [ECS, Jobs and Burst evaluation](changes/streamline-village-simulation/tasks.md#future-work-outside-this-implementation). Use one quiet, paired baseline for the 32-resident settlement, a terrain crossing and restarts. Reuse [packaged profiling](changes/measure-valley-runtime/baseline.md) and keep the [route allocation measurement](changes/measure-valley-capacity/tasks.md#follow-up-evidence) separate if its counter cannot be calibrated. Coordinate machine time with the animation trial.

Compare the current path, a simpler data layout in C#, Jobs and the incremental effect of Burst where supported. Assess the additional value and migration cost of Entities (ECS) separately. Report unsupported Web paths explicitly. Include full frames, tail latency, memory, allocations, build cost, identical camera paths, replay and visual checks. Preserve the engine-free simulation. No migration is selected.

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
