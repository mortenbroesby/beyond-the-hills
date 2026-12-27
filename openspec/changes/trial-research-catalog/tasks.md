## Research only
- [x] 1. Validate research definitions and prove invalid inputs fail.
- [x] 2. Generate the trial rules and compare both simulations including a balance mutation.
- [x] 3. Record parity, trade-offs and limits. Leave runtime adoption for review.

## Results on 1bf40838

Run `python3 -B Tools/trial_research.py` from the repository root with .NET 8 on PATH. The [fixture](../../../Tools/ResearchTrial/studies.json) is a snapshot for this experiment. Keep editing the live rules in [StudyRules.cs](../../../Assets/Simulation/StudyRules.cs).

- All ten costs and direct prerequisites matched. Each of 1,024 completion masks was checked with zero or one tick on incomplete studies, before and after river discovery. Some combinations deliberately bypass the normal learning order.
- Across 4,096 states, all 45,066 output lines matched, including building unlocks, river guidance, remaining work, learning status, eligibility and every current/queued pair. Changing Practice to 401 ticks blocked Milling and the Fishery at 400 as expected.
- Reversing the JSON keys produced identical C#. Seven invalid fixtures failed before compilation, including a missing study, unknown IDs, cycles and invalid costs. The production generator check and four production tests passed.

## Decision for review

Keep the hand-written rules for now. The catalog makes dependencies explicit and catches cycles, but maintaining a second copy for ten topics and two costs would invite drift. If research tuning becomes frequent, generate the live rules from a single source and retire the trial fixture. The temporary method substitution assumes the current C# layout. This comparison checks headless decisions, not a full playthrough, player UI or save recovery.
