# Valley consolidation roadmap

## P0 · The playable opening
- [x] 1. Align Village Lab with the two public starts, activity patterns, matched daily records and deterministic replay. Next measure independent survival.
- [ ] 2. Improve food supply while Runa is occupied. Compare seeds, growth, meals, housing and player control. Next isolate simulation decisions.

## P1 · Architecture and performance
- [ ] 3. Extract cohesive settlement policies from shared mutable Town state. Verify decision boundaries, replay, checkpoints and existing scenarios. Next separate automation.
- [ ] 4. Separate packaged proof drivers from ordinary player code. Keep named scenarios, prove build selection and verify a production startup. Next unify navigation.
- [ ] 5. Consolidate UI Toolkit components and navigation across related screens. Check Back, input isolation, layout anchors and saved state in three layouts. Next benchmark players.
- [ ] 6. Profile populated packaged Mac and Web. Record frame and memory results, workload, limits and follow-up priorities. Next review P2 evidence with the owner.

## P2 · Future decisions
- [ ] 7. Extend validated data authoring from recipes and maps to building costs, research and professions. Compare rejected data, generated output and runtime parity on one domain first.
- [ ] 8. Trial Unity Input System on walking, dragging, UI focus, shortcuts and cancellation. Compare mouse and phone against the current path before adopting.
- [ ] 9. Trial Unity Localization on English and Danish prompts, quantities, names and the journal. Check expansion, wrapping and fallback behaviour before rollout.

Keep Addressables, ECS, Jobs, Burst and navigation replacement contingent on measured bottlenecks. P2 is planning only.


## Opening baseline

At 880931a simulation sources, `python3 -B Tools/VillageLab/test_lab.py` passed six checks including replay. Run `python3 -B Tools/VillageLab/lab.py run Tools/VillageLab/opening.json -o /tmp/watch.json` and repeat with busy.json and a fresh path. Across seeds 1–12, both difficulties, five days, overview served 264/264, occupied served 96/240, no help samples and no baking. The two founders cannot leave, so zero departures alone hides starvation. Next test earlier berry production.
