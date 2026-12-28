# A more responsive valley

**Beyond the Hills · Unity and open-source audit · 28 December 2026**

[Remote main at 4902147f](https://github.com/mortenbroesby/beyond-the-hills/tree/4902147f) · Unity 6000.3.31f1 · Recommendations for owner review

> **Priority update after the audit.** Start with [targeted animation on the fitted cast](../engineering.md#character-animation), then [UI Toolkit in People](../engineering.md#ui-toolkit). [ECS, Jobs and Burst](../engineering.md#performance-comparison) have a separate investigation. The ranking and sequence below preserve the original research for later consideration. They do not authorize a rollout.
>
> The experiment used 4902147f. [PR 422](https://github.com/mortenbroesby/beyond-the-hills/pull/422) subsequently introduced painted dialogue, letter and quest portraits. Keep those and the current 3D models. See the [48 individual runs](village-lab.md).

## 1. Original investment options

Start with the mayor's reasons for acting and the small things people do around Runa. In parallel, put numbers on the cost of the new resident artwork in an actual browser. The simulation already solves several hard planning problems. Unity is most underused where we inspect decisions, author content, sound the world, and verify what reaches the player.

| Priority | Candidate | First proof | Scope and stop condition |
|---|---|---|---|
| 1 | Mayor decision history | Explain the chosen goal, blocked alternatives and next review in Village Lab | Small. Stop if collecting a trace changes a single replay. |
| 2 | Purposeful variation | Compare three optional social encounters and two viable village strategies | Medium. Reject if variation costs meals, takes control from the player or makes people late. |
| 3 | Web memory and stalls | Measure entry to the valley, a 32-person street, crossings, saving and ten restarts | Small measurement, medium fix. Keep current detail until the comparison is visible and measured. |
| 4 | Everyday sound | One journey from woodland to sawmill to store | Small. Reject loops that stack, mask speech cues or keep sounding indoors. |
| 5 | Editor and test tools | Inspect a family cottage and one plan using live game rules | Medium. Reject a second copy of prices, footprints, rules or art. |
| 6 | Content and interface | One authored conversation and one long scrolling screen | Medium. Preserve phone navigation, keyboard focus and exactly-once rewards. |
| 7 | Runtime restructuring | Split one complete feature from decision to presentation | Large. Expand only if it removes duplicated rules, lowers change cost or improves measured performance. |

Size describes integration risk. No package is approved for the game by this report. Decisions [08, 11–13, 19–24 and 26–28](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/game-design.md#contents) guide the recommendations. Preserve current art, player consent, ownership of goods, accessible gates, household continuity, the four bearings, same-build saves and the Unity-independent simulation.

## 2. What the current mayor actually does

[ConstructionPlanner](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/ConstructionPlanner.cs#L235) performs a small uniform-cost search. It tracks working suppliers and goals as bits, charges 100 per building plus a seeded 0–9 preference and returns the first action. It understands prerequisites and some scarcity, including stone. The action loop only covers the enum range from woodcutter to cottage. [NextOrder](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/ConstructionPlanner.cs#L58) overlays rules for forestry, school, homes and food. [GrowCommunity](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/VillageHelp.cs#L98) can act before construction, with its own learning priorities. [SettlementPolicy](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/SettlementPolicy.cs) varies the daytime review interval. A blocked review and a committed order have different counters.

The result is already a narrow form of goal-oriented action planning (GOAP). The biggest opportunity is **choosing the right goal when several goals are valid**. A long-term need for timber should sometimes lose to a nearby food shortage. A healthy village might instead invest in a better route, room for a household or renewable woodland. Those alternatives should come from real conditions and the player's delegation.

[VisitPlanner](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/VisitPlanner.cs#L26) separately searches travel, rest and return within the supper deadline. [NeighbourWalks](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/NeighbourWalks.cs#L99) filters eligible people by availability and preferred hour, then rotates turns. [MarketDay](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/MarketDay.cs#L11) fixes market dates and rotates lots. [TravellingHousehold](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/TravellingHousehold.cs) validates its own calendar. These are useful promises that people can learn. Vary what happens within them first.

## 3. Fresh experiment on main

I ran the existing [.NET Village Lab](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Tools/VillageLab/README.md) with its unmodified [watch](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Tools/VillageLab/opening.json) and [busy](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Tools/VillageLab/busy.json) scenarios on a temporary export of main. Both start with an inhabited Meadow village and mayor enabled. They pair seeds 1–12 on Easy and Normal over five days. Watch releases Runa and permits automatic help. Busy keeps her under control and occupied. Both full sets replayed successfully against the daily state digests.

| Measure | Watch | Busy |
|---|---:|---:|
| Five-day villages | 24 | 24 |
| Meals served / due | 863 / 863 | 862 / 862 |
| Departures | 0 | 0 |
| Loaves baked | 224 | 230 |
| Automatic help samples | 378 | 0 |
| Ending with nine villagers | 23 | 22 |
| Ending with fourteen beds | 21 | 20 |

The following counts group completed buildings by kind and quantity at the dawn following each day. Locations, construction order within the day and unfinished projects are excluded.

| After day | 1 | 2 | 3 | 4 | 5 |
|---|---:|---:|---:|---:|---:|
| Different building mixes among 48 runs | 2 | 3 | 3 | 6 | 2 |
| Pairs with a different mix when Runa was busy, out of 24 | 1 | 6 | 2 | 11 | 1 |

**47 of 48** finished the first day with the same mix. Across five days there were **15 distinct sequences** of daily mixes. By the end 41 villages included a longhouse and seven had an additional small cottage instead. All other completed building counts matched. Nine pairs matched at every daily sample. Day four is a particularly useful checkpoint to investigate why paths converge.

This is strong evidence for reliable feeding in the sampled opening and limited variety in the final mix. It cannot establish that the plans were identical, that variety is always desirable, or what players notice. There was no hardship, winter, founder opening, player-directed demolition or physical phone test here. Busy is a controlled flag, not a played adventure. A different number of meals reflects differences in population. Do not interpret it as a missed meal.

## 4. A mayor with understandable priorities

**First change, observation only.** At each real review, log day, time, steward, available goods net of commitments, goal, candidate actions, rejection reasons, selected action and whether it actually committed. Record manual overrides and failures. Capture the reason for a plan change. Read this in Village Lab first. The existing Mayor screen could later show one plain sentence on demand. No new alerts or floating controls.

**Second change, utility scoring.** Apply hard constraints first. Reject an order that uses reserved materials, a suspended site, a blocked gate, manual learning, an unavailable worker or land the player has claimed. Treat food safety and emergency recovery separately from discretionary expansion. Score feasible goals using forecast shortage, time until needed, people helped, walking cost, seasons, existing commitments and lost progress. Use fixed, testable integer bands. Keep a viable plan until a material fact changes or a challenger clears a switching margin. Recheck stock and access at commitment. Do not let a promising plan reserve a week's worth of supplies.

**Third change, bounded planning.** Compare current search with a small GOAP action set for one problem, such as a village needing another home while a forester and a timber delivery compete for planks. Include outstanding orders and delivery times. Explore only a bounded number of states per review, never a search per worker per frame. If the limit is reached, wait safely or use an already proven legal action. Let [WorkDispatch](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/WorkDispatch.cs) and [WorkerScheduler](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/WorkerScheduler.cs) retain control of the workers, goods, appointments, interruption and recovery. The planner proposes. The simulation validates and commits.

| Approach | Best job here | Evaluation |
|---|---|---|
| Utility scoring | Compare food, shelter, supply and social needs | First choice. Start with a few transparent C# functions. [Unity Utility AI](https://github.com/adammyhre/Unity-Utility-AI) is a design reference for considerations and curves. |
| GOAP | Find a sequence when an intermediate supplier is missing | Extend the existing search first. Compare [MountainGoap](https://github.com/caesuric/mountain-goap) in a standalone .NET test. Check tie order, allocations, AOT compatibility and single-thread operation. |
| Unity GOAP package | Visualize why a plan won or failed | [CrashKonijn](https://github.com/crashkonijn/GOAP) has a visualizer and Jobs-based design. Compare against identical recorded cases. Its Unity integration and job scheduling add risk to the headless boundary. |
| Hierarchical task networks | Break familiar goals into authored procedures with alternatives | [Fluid HTN](https://github.com/ptrefall/fluid-hierarchical-task-network) is a C# candidate for a winter or timber recovery routine. Prefer this if designers need strict control over sequences. |
| Behavior trees | Visible, interruptible sequences like arriving at the inn or preparing a shift | Compare [Unity Behavior](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.behavior.html) on a presentation sequence. A disabled or skipped graph must leave the same simulation result. |
| Direct state transitions | Pickup, handoff, rejection and cancellation | Keep the existing guarded C# paths. The [Stateless comparison and FsCheck work](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/openspec/changes/streamline-village-simulation/tasks.md) already cover this decision. |

One primary decision system is enough. Select the least complex approach that succeeds on the same fixtures. Do not stack four AI frameworks. Keep town decisions on the simulation clock. Unity's [Web threading constraints](https://docs.unity3d.com/6000.3/Documentation/Manual/webgl-technical-overview.html) make desktop throughput claims a poor basis for adoption.

## 5. Let the world surprise Runa for a reason

A storylet is a small authored moment with conditions and consequences. [Emily Short's overview](https://emshort.blog/2019/11/29/storylets-you-want-them/) is a useful introduction. Build the first set from the existing [interests and remarks](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/NeighbourStories.cs) and actual visits. Examples below are proposals.

* **Marta's path.** A resident has walked the same woodland route twice. If both people can spare the time, Marta invites them along and mentions a cairn. If Runa misses the walk she can hear about it later. The pair still have to get home for supper.
* **Erik's boat.** After a real sawmill delivery and the earlier offcut conversation, Erik might show his small boat at the river. No delivery means no claim that it happened. Any usable item must enter the economy through an explicit transaction.
* **Liv's last plank.** When two builds compete for one spare plank, the mayor can explain the chosen priority at the hall. If the player fixes the shortage first, retire the line. A different steward should speak in their own voice.

Filter by actual participants, geography, work, family ties, prior conversations, weather and time left. Then weight eligible opportunities by relevance, novelty, fairness and travel feasibility. Include a quiet outcome. Use cooldowns per person and event, a limit on simultaneous opportunities and a history of recent repetitions. Keep distant villagers active without constantly directing them to Runa.

Use independent deterministic choices for settlement strategy, social opportunities and ambient variation. Key choices by seed, stable person or household identity, event kind and occurrence. Avoid roster index, appearance alone, wall clock, frame number and enumeration order. Persist committed outcomes, cooldowns and living context. Previewing a panel, changing camera bearing or restoring a checkpoint cannot reroll events. Audio variation must not advance any simulation choice. Never surprise the player with an unapproved spend, forced encounter or missed deadline for a newly hidden event.

**Test for interest and fairness.** Track repeated pairings, participants never selected, interrupted journeys, causes that no longer hold, rate of quiet days and differences in decisions after matched supply shocks. Pair this with player questions about why Liv acted and what residents did on their own. Diversity alone is easy to inflate with bad decisions.

## 6. Unity and open-source opportunities

### A. Measure the live world and its artwork first

The [current build log](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/52257766462/job/161604377559) reported a 54,342,089-byte startup estimate against 80,000,000 bytes, 12 deferred images, 42,616,233 bytes of compressed Web.data and 9,692,534 of Web.wasm. The [Addressables trial](https://github.com/mortenbroesby/beyond-the-hills/pull/355) and [Workbox change](https://github.com/mortenbroesby/beyond-the-hills/pull/353) already landed. Do not propose installing either again.

[WebOpening](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Play/WebOpening.cs#L49) fetches two PNG payloads through Addressables and decodes them into textures. [ResidentMapImporter](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Editor/ResidentMapImporter.cs) preserves the raw PNG data. The two 2112 × 3696 RGBA sources total 26,228,826 encoded bytes before bundling. At four bytes per texel with a full mip chain the pair is approximately 79.4 MiB. This estimate excludes the preview maps, transient decoding, caches, mesh data and browser overhead. It is neither the network payload nor an observed memory peak. Releasing bundle handles does not remove the two active textures bound to the shader.

1. Add [ProfilerMarker](https://docs.unity3d.com/6000.3/Documentation/Manual/profiler-add-markers-code.html) spans around map decode, material assignment, visibility changes, building rebuilds, resident pose, UI refresh, save encoding and storage. Keep [ValleyProfile](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Play/ValleyProfile.cs) for comparable player workloads. Use [Memory Profiler](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.memoryprofiler.html) on supported native targets and browser tools separately. Inspect actual draw calls and synchronization in the Frame Debugger.
2. Compare the same art at current resolution, reduced relief resolution only, and imported GPU-compressed textures in targeted bundles. Preserve linear sampling, padded UVs, close-up fabric and skin. Compare a [KTX tooling](https://github.com/KhronosGroup/KTX-Software) path only if Unity import cannot meet the target. [Unity Web texture support](https://docs.unity3d.com/6000.3/Documentation/Manual/webgl-texture-compression.html) varies with the browser and GPU. Measure fallback, transcode cost, quality, first use and peak memory.
3. Exercise an interrupted first request followed by a good connection in the same session. WebOpening sets requestedResidentMaps before starting the coroutine. A terminal failure may leave only previews until reload. Check the actual provider retry before deciding on a bounded retry. Keep previews immediately playable.
4. Hold camera path, seed, resolution, quality and hardware constant. Run paired Mac and Web captures without competing builds. Include physical iPhone Safari under memory pressure. Record cold and warm starts, first controllable frame, detail arrival, p50/p95/p99 frame times, worst crossings and restart retention. No new player timing was collected in this audit.

The [previous skinning trial](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/openspec/changes/skin-village-workers/tasks.md) changed median Web resident time from 19 to 1 ms while median village frames went from 38 to 37 ms. The [later fitted cast](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/openspec/changes/archive/2026-12-28-renew-village-cast/tasks.md) recorded Mac staged-walk p95 changing from 26.29 to 29.32 ms at 1280 × 800. These are separate historical workloads. Current phone bottlenecks remain unknown.

### B. Use the Editor as a design instrument

Build a [UI Toolkit Editor window](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-HowTo-CreateEditorWindow.html) over one real family cottage. Reuse [BuildingLayout](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/BuildingLayout.cs), [BuildingCost](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/ConstructionBudget.cs) and the existing [model](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/World/CottageModel.cs). Rotate entrances, view clearance, plot access, walk to beds, stage construction and compare all four bearings at phone scale. Show errors against production validators. Measure the time from changing a dimension to spotting a blocked door. Add [ProBuilder](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.probuilder.html) for a greybox only if artists need direct shape editing. Keep valid generated geometry authoritative.

A second view could explain one saved mayor decision with candidates, reservation deductions, routes and scores. Read the trace recorded by the simulation. Avoid a parallel planning implementation or a writeable economy editor. The owner previously deferred a visual catalog editor. [Unity CLI and Pipeline](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/README.md#live-editor-with-unity-cli) already cover access. Trial [Coplay MCP](https://github.com/CoplayDev/unity-mcp) or [Remote Hierarchy](https://github.com/needle-tools/remote-hierarchy) only for a named missing inspection task, with development-only connections and no runtime server in releases.

### C. Let Unity test the parts only Unity can see

[Unity Test Framework](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.test-framework.html) 1.6.0 is in the [lockfile](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Packages/packages-lock.json) at depth one. The repository has an engine-free simulation assembly and substantial packaged proofs. Pilot one Edit Mode test for changed resident-map import dependencies and one Play Mode test for closing a list mid-drag. Test a real failed import and an interrupted gesture. Compare feedback time and flakiness with the existing scenario. Confirm a direct package dependency and assembly references before relying on the transitive installation. Keep the .NET runner, FsCheck properties and packaged player proofs.

Use [performance tests](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/test-framework-introduction/overview/lost-crypt-introduction/performance-tests) for repeatable operations such as regenerating one cottage. Automate image comparisons in fixed lighting and flag mismatches for review. Freeze animation or use exact phases. Never silently replace the accepted reference. Separate new cold-import costs from incremental iteration.

### D. Make the village audible

[Music](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Play/Music.cs) handles the browser handoff and crossfades. [CaveView](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/World/CaveView.cs) has specific enemy and impact sounds. There is room for a similarly deliberate outdoor soundscape. Start with footfalls on turf and wood, first contact with a trunk, a running saw, the end of a cut and a plank being put away. Gate sounds on real work and movement. Limit simultaneous voices per source and distance. At village zoom, hear the district. Close to Runa, hear her steps.

Compare [Audio Random Container](https://docs.unity3d.com/6000.3/Documentation/Manual/AudioRandomContainer-UI.html) with a small deterministic clip selector and pooled AudioSources. Try a native Audio Mixer snapshot only after checking [Web support](https://docs.unity3d.com/6000.3/Documentation/Manual/webgl-audio.html). Keep cave-only fight music, existing mute choices and the first browser gesture. Test eight workers, fast-forward, pause, entering a room and switching tabs. Defer FMOD or Wwise until an authoring need justifies platform and licensing work.

### E. Make screens less expensive to maintain

There is real UI Toolkit adoption. [ScreenElements](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Play/ScreenElements.cs), [MapHud](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Play/MapHud.cs) and [ScreenLists](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Play/ScreenLists.cs) also implement pooling, hit areas and pointer capture in code. The source tree has one UXML and two USS files. A file count alone cannot show whether a screen works.

The original suggestion was to try a native [ListView](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/UIElements.ListView.html) for a long homogeneous goods list. Inspection found the current Goods report is tabular and grouped. Use the scrolling People roster for the first trial instead. Rebind by stable identity, keep the selected item visible as stock changes and check recycled rows for stale actions. Compare time to find an unavailable item, keyboard focus, touch scrolling and layout allocations. Inspect the whole screen with the [UI Toolkit Debugger](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-ui-debugger.html) and [Device Simulator](https://docs.unity3d.com/6000.3/Documentation/Manual/device-simulator-introduction.html), then verify the real browser and phone. Respect the project's anchored HUD and joystick. Start with USS transitions and reduced motion. Consider a tween dependency only if several world animations need reusable timing.

[ValleyGame](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Play/ValleyGame.cs#L517) still polls keys alongside UI Toolkit callbacks. Separate player commands from device gestures now when touching the relevant code. Trial [Input System actions](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/UISupport.html) only for a reproduced conflict, accessibility remapping or gamepad support. Test a pinch crossing a button, focus after closing a panel and a pointer ending over the joystick. No duplicate command or implied action from movement.

### F. Give narrative authors a safer workflow

[NeighbourStories](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/NeighbourStories.cs) combines interest, time, destinations and dialogue. Separate the stable story key and eligibility from displayed words. Start with one meeting, one interruption and one later acknowledgment. A simple validated table is the control. Compare [Ink](https://github.com/inkle/ink) for branching and [Yarn Spinner](https://github.com/YarnSpinnerTool/YarnSpinner-Unity) for character dialogue and commands. Both repositories publish MIT licenses. Choose at most one. Test whether a writer can edit and preview a branch without changing C#. Verify shuffled rosters, absent actors, full packs, saves before and after the reward, and re-entry. No narrative script can directly grant an item or advance the clock.

Keep stable message IDs and arguments for stock and shortage text. [Localization](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.localization.html) becomes a trial when a second language is planned. Until then use long strings and plurals as a layout check. Evaluate [Timeline](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.timeline.html) for one skippable arrival only if staged sequences become recurring work. Keep the present camera. A [Cinemachine](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.cinemachine.html) trial must return to the exact bearing, tilt, zoom, focus and input ownership even if skipped.

### G. Protect the current models and improve the pipeline

[PR 417](https://github.com/mortenbroesby/beyond-the-hills/pull/417) retired the provisional villagers. [PR 420](https://github.com/mortenbroesby/beyond-the-hills/pull/420) matched portraits to actual appearances. [Tools/Runa](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Tools/Runa/README.md) and [cast references](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/art/village-cast/README.md) are the current basis. Both earlier visual studies, [322](https://github.com/mortenbroesby/beyond-the-hills/pull/322) and [348](https://github.com/mortenbroesby/beyond-the-hills/pull/348), are closed and unmerged. Do not resurrect their character designs.

The current [resident skin](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/World/ResidentSkin.cs) can bind skinned renderers. [Traveller](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/World/TravellingGear.cs) still submits posed vertices and recalculates normals. Establish an appearance and cost comparison for the current cast before revisiting [Animation Rigging](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.animation.rigging.html). Compare the existing fitted solution with one directed two-handed interaction on one worker. Measure palm and finger contact, planted feet, gaze, cape, load attachment, submission, rendering and p95. The previous roughly 0.21–0.22 ms extra submission time was measured against the retired setup. It cannot settle the present decision.

Consider a [UnityGLTF](https://github.com/KhronosGroup/UnityGLTF) editor import comparison and automate [glTF validation](https://github.com/KhronosGroup/glTF-Validator) of the master files if the bake is the limiting step. Use [meshoptimizer](https://github.com/zeux/meshoptimizer) offline only if it preserves seams, hands and faces. Require portrait parity, grip and tool-scale comparisons before touching the shipped asset path. Animancer remains conditional on a demonstrated clip-blending problem.


## 7. Larger refactors worth considering

**A. Make simulation decisions inspectable. Recommended.** A scan excluding proof and Editor files found 77 partial Town declarations, 48 ValleyGame and 30 ValleyWorld. They share private state across many files. Start with one path that causes visible friction, such as a blocked cottage. Give proposal code a small read-only set of facts. Return a proposed action with a reason and required goods. Use one existing mutation point to validate, reserve and commit. Let UI, lab and animation read the result. Keep the [simulation assembly](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/Hills.Simulation.asmdef) free of Unity. A change to a view should not change the mayor's choice.

Replace enum-range eligibility with an explicit list of permitted actions and prerequisites, then deliberately widen it. The [generated economy catalog](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Economy/README.md) already supplies costs. [BuildingLayout](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/BuildingLayout.cs) supplies footprints and rooms. Cross-check these alongside the model and planner against every Kind. Generate only static facts. Keep placement, price availability, reservations, delivery, household and occupation rules live. Avoid a competing ScriptableObject catalog. Move one domain at a time behind [assembly boundaries](https://docs.unity3d.com/6000.3/Documentation/Manual/assembly-definitions-intro.html) only after references flow one way. Partial classes cannot simply be split across assemblies.

**B. Give the world a clearer update contract. Recommended after measurement.** [ValleyWorld.Refresh](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/World/ValleyWorld.cs#L140) coordinates terrain, roads, gardens, buildings, power, cargo and residents. Many operations already cache work. Count calls and actual rebuilds separately. A pilot could give building visuals a revision for geometry and inventory display while moving machinery stays on animation time. Use [TickChanges](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/TickChanges.cs) as an existing example of reporting outcomes. It combines several steps and does not preserve every event. Use a queue only for events that must individually be witnessed. Test many simulation steps per frame, switch views, restore, demolition and all bearings. Reject any optimization that makes completed work disappear or display stale inventory.

**C. Change save representation only for a demonstrated stall or size limit.** [CheckpointStore](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Play/CheckpointStore.cs) already compresses JSON, alternates slots and verifies the marker. [SettlementCheckpoint](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/SettlementCheckpoint.cs) validates the town. Measure serialized size, largest allocations, encode, compression, write, readback and browser persistence separately. Compare smaller explicit snapshot data against a generated [MessagePack-CSharp](https://github.com/Cysharp/MessagePack-CSharp) experiment only if encoding dominates. Test IL2CPP stripping, bounded corrupted input, missing slots, interrupted writes, foreign-build rejection and same-build recovery. No older-build migrations.

**D. Consider rendering and simulation rewrites separately.** Built-in rendering and 18 shader files make a pipeline switch material work. If lighting, water or shadows are limiting, test one river bend, cottage, worker and night view in a disposable URP scene. Compare with the same camera and current shaders. A second art identity, doubled builds or a phone regression would be a poor trade. Try a small authored vegetation or particle effect in the same scene before purchasing a world package. Keep splines for visual curves already in use.

An ECS rewrite would put the headless simulation, save checks and ordering at risk. Try a narrow Jobs/Burst comparison for isolated mesh work only after a marker identifies it. Test Mac and Web independently. Likewise, [AI Navigation](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.ai.navigation.html) would need to preserve [RouteSearch](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/Assets/Simulation/RouteSearch.cs) corner rules, road weighting, bridge access and previewed footprints. Test reusing passability results during one layout revision before maintaining a second routing system.

## 8. Outstanding research and delivery sequence

| Existing record | Finding and disposition |
|---|---|
| [Issue 301](https://github.com/mortenbroesby/beyond-the-hills/issues/301) | CLI and Splines were adopted. Add Addressables and Workbox to the baseline on the next issue refresh. Mark the old rig trial as measured and closed, with no adopted character replacement. Keep current-cast performance unresolved. |
| [Issue 214](https://github.com/mortenbroesby/beyond-the-hills/issues/214) | Open items 5–7 still call for planning, inventory, workshops, travel, interiors, journal and multi-device player review. Use these as acceptance paths rather than beginning another HUD redesign. |
| [Consolidation](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/openspec/changes/consolidate-valley/tasks.md) | Input System and Danish localization are conditional. The existing controls and language plans determine timing. |
| [Architecture](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/openspec/changes/modernize-valley-architecture/tasks.md) | Unity-specific tests, validated authoring, profiling and reducing shared mutable state remain relevant. Generated production and research data already exist. |
| [Simulation](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/openspec/changes/streamline-village-simulation/tasks.md) | Compare decisions and execution, Unity Behavior and scaling. Keep the separately deferred visual economy editor out of scope. |
| [Profiling](https://github.com/mortenbroesby/beyond-the-hills/blob/4902147f/openspec/changes/skin-village-workers/tasks.md) | Separate renderer and memory costs, repeat on current cast, verify actual phones. Do not compare uncontrolled profiles as if they were paired. |

### Original suggested sequence for later consideration

1. **Explain today's decisions.** Capture Village Lab decision reasons without changing game state. Confirm exact baseline replay with tracing both enabled and disabled. Show how often the same recommendation remains blocked, for how long and why.
2. **Challenge the planner.** Add paired cases for low wood, a bridge detour, one missing worker, a full store, existing manual orders, winter and a sudden arrival. Run on both an inhabited village and a village founded by Runa. Compare current policy, utility scoring, and bounded planning in observation mode. Record unmet needs, lateness, stranded goods, plan changes and CPU cost. Use one example per failure to decide whether richer search is worthwhile.
3. **Make one visible improvement.** Compare three optional social moments with quiet outcomes. Test that changing only cosmetic randomness leaves the entire economy unchanged. Keep choices stable through save, restore, a busy player and different frame batching. Check with the owner whether people appeared motivated. Avoid claiming a visible gain from a count of random events.
4. **In parallel, measure actual phones.** Pair entry through the first busy street, a crossing and a save. Test a targeted texture alternative only when the baseline is repeatable. Keep exact versions, test inputs, profiler captures and bundle deltas.
5. **Choose the next craft investment.** A village audio pass for immediate atmosphere, a workshop preview for faster art iteration, or a dialogue pilot for faster storytelling. Each has a separate success test and can stop independently.

Before any implementation, specify the observable change and commit validated OpenSpec. Keep approval of a trial, approval of an artistic direction and permission to merge separate. Preserve the current merge hold. For a dependency, record pinned release, license and seat terms, dependencies, cold import time, Mac and Web size and timing, maintenance status and how to remove it. Source links here are evaluation leads. The audit did not test or adopt any new game packages, assets or deployment changes.

## 9. Reproduction and limits

Audit date 2026-12-28. GitHub main and the sampled source both resolved to 4902147f21da017226e1c2af578396e3583edb48. Village Lab source fingerprint 5d29635acfbf67c05c24379e776d0c65ad4c602ab79236f904e14b9c85ed337c. .NET SDK 8.0.428. Run from that revision with a new output directory.

```sh
lab=Tools/VillageLab/lab.py
out=$(mktemp -d)
for name in opening busy; do
  python3 -B "$lab" run "Tools/VillageLab/$name.json" -o "$out/$name.json"
  python3 -B "$lab" replay "$out/$name.json"
done
python3 -B "$lab" compare "$out/opening.json" "$out/busy.json"
```

See [the per-run table](village-lab.md) for all 48 runs. Pair by difficulty and seed, sort completed buildings by name and count and compare each day. The commands regenerate the input scenarios and daily records in the output directory. Replays compare headless simulation state. They do not test rendered players or actual save files. Existing PRs and logs provide historical player evidence only. No live Editor, benchmark, package install in Unity, public release, GitHub issue edit or repository change was performed.
