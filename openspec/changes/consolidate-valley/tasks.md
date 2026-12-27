# Valley consolidation roadmap

## P0 · The playable opening
- [x] 1. Align Village Lab with the two public starts, activity patterns, matched daily records and deterministic replay. Next measure independent survival.
- [x] 2. Improve food supply while Runa is occupied. Compare seeds, growth, meals, housing and player control. Next isolate simulation decisions.

## P1 · Architecture and performance
- [x] 3. Extract cohesive settlement policies from shared mutable Town state. Verify decision boundaries, replay, checkpoints and existing scenarios. Next separate automation.
- [x] 4. Separate packaged proof drivers from ordinary player code. Keep named scenarios, prove build selection and verify a production startup. Next unify navigation.
- [x] 5. Consolidate UI Toolkit components and navigation across related screens. Check Back, input isolation, layout anchors and saved state in three layouts. Next benchmark players.
- [x] 6. Profile populated packaged Mac and Web. Record frame and memory results, workload, limits and follow-up priorities. Next review P2 evidence with the owner.

## P2 · Future decisions
- [ ] 7. Prioritise the [research-only trial](../trial-research-catalog/proposal.md). Build on the existing [catalog](../../../Economy/README.md) for goods, building costs and recipes. Trial research costs and prerequisites first. Reject cycles and unknown studies, then compare generated output and runtime parity before considering professions.
- [ ] 8. Deferred until a specific controls problem or controller support requires investigation. Trial Unity Input System on walking, dragging, UI focus, shortcuts and cancellation. Compare mouse and phone against the current path before adopting.
- [ ] 9. Deferred until Danish is a planned release feature. Trial Unity Localization on English and Danish prompts, quantities, names and the journal. Check expansion, wrapping and fallback behaviour before rollout.

Keep Addressables, ECS, Jobs, Burst and navigation replacement contingent on measured bottlenecks. Only the research comparison is authorised. Deployment and adoption are separate decisions.


## Opening baseline

At 880931a simulation sources, `python3 -B Tools/VillageLab/test_lab.py` passed six checks including replay. Run `python3 -B Tools/VillageLab/lab.py run Tools/VillageLab/opening.json -o /tmp/watch.json` and repeat with busy.json and a fresh path. Across seeds 1–12, both difficulties, five days, overview served 264/264, occupied served 96/240, no help samples and no baking. The two founders cannot leave, so zero departures alone hides starvation. Next test earlier berry production.

## Independent food

The two founders were waiting for a third adult to gather berries, while growth required food. Earlier planting alone left the sole other worker reserved for hauling. Let the automatic carrier cover construction and timber between deliveries while keeping named slots, private food and manual planning intact. Gather for the next arrival as well as today's residents. Decisions 17–20 and 27.

After integrating #289, repeat the baseline commands. Occupied served 264/264 with zero assistance samples, 72 residents and 144 beds across 24 villages. Overview served 318/318. For the longer comparison, change busy.json to seeds 9, 7 and 17 and 30 days. All six served 2,238/2,238 in aggregate, baked 128 loaves, finished with 20–28 villagers each and had no departures. Easy 7 grew slowest. These samples do not establish winter balance or unlimited growth.

`dotnet run --project Tests -c Release -- --village-help` includes the journey, inn, occupied play, recovery and handoff. The occupied inn comparison rose from 4/16 to 26/26, equal to released control, with six residents and ten sites after 30 minutes. Next separate the decisions and compare traces.

## Settlement decisions

SettlementPolicy takes scalar facts and returns orders, targets and review timing. Town retains the clock, route checks and custody. Against 84db5cd, `cmp` on --settlement-trace and equality of all 240 daily records in opening.json and busy.json (including serialized state hashes) passed. --village-help exercised the policy boundaries and restore. The #289 --living-village dashboard on the pre-extraction build showed all meals served and 28–30 residents in each released village after 120 minutes. High idle time remains a separate scheduling question. Next isolate player automation.

## Build separation

Unity 6000.3.31f1, OSXUniversal. Built ValleyBuild.Mac and ValleyBuild.ProofMac with Tools/unity-batch.sh. The ordinary Assembly-CSharp.dll contained ValleyGame and none of RunProofFrame, CheckVillageOpening or SelectScenario. All three occurred in the dedicated assembly. The ordinary player started with -valleyProof and -valleyScenario scenarios, created no proof folder and stayed running until stopped after eight seconds. Dedicated village-help 1280×800 and scenarios 390×844 reported VALLEY SCENARIO PASS. The scenario command line is unchanged. See README for the dedicated build path. Next verify shared Toolkit navigation.

## Toolkit navigation

“I want to look at scenarios or cancel a restart without losing my place.” Settings and Scenarios have distinct panel identities. Back, Close and confirmation cancellation use the same return handling. Opening the restart confirmation from Settings used to drop the player on the map. The added crowd check failed before the change and passed afterwards, including ordinary checkpoint recovery.

ValleyBuild.ProofMac with -valleyScenario scenarios and dock passed at 390×844, 844×390 and 1280×800. Reviewed Settings.png and Scenarios.png at each size, including the version, grouped rows, close and footer. Scenarios → Back to settings or Close → Back returned to the title without replacing the original checkpoint. Reviewed Solo and Founded Rest, Drag and Release. The phone joystick base stayed at the lower-left safe edge opposite the dock, with the thumb moving right then returning. Desktop retained its mouse controls. CrowdCheckpoint.png showed the saved test in Settings after cancellation at 1280×800. These are packaged Mac captures with Toolkit submits and simulated touch, not physical phone tests. Next measure the populated players.

## Building rush measurement protocol

Use the [packaged baseline commands](../measure-valley-runtime/baseline.md#reproduce) on the same host, running each player alone. The regular profiler now starts the public Building rush scenario (32 residents plus Runa, 38 sites, 12 active projects). Run the live simulation for 300 seconds with a fixed camera and 60 seconds in motion. Initial setup measures scenario creation through the first synchronous world refresh, excluding player launch, download and first frame presentation. Only the dedicated woodland trial uses its previous fixture.

The parser enforces matching settlement counts at each phase, 20 terrain crossings, 20 saves and 11 measured restarts after the initial sample. It accepted a matching synthetic pair and rejected ten invalid variants including a wrong roster, different site totals, missing restart and incomplete saves. Synthetic logs are excluded from results.

## Winter follow-up

With the extracted policy, repeat busy.json using `"activity":"walk"`, seed 7 only and 56 days on both difficulties. Both ended with 32 neighbours and 32 beds. They served 2,252/2,252 portions overall, including 896/896 in winter, with zero departures and no sampled Runa assistance. Alternating steering can meet obstacles. This tests continued player input on one seed, not every route or layout.

Both packaged runs passed `python3 Tools/profile-report.py`. [Measured frames, memory, caveats, records and next experiments](players.md) show that village world refresh deserves investigation first. The three P2 options remain unimplemented.
