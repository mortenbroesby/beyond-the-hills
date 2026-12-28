## Context

PlanVisit ranks destinations, then rest options, then completed outings. Only gate and pause escape. A visit already at a gate needs no outward search. Roads and slopes require an independent return cost.

## Decisions

Keep the existing gate exclusions, preferences and strict supper deadline. Characterize ties and measure duplicate work first. Evaluate each feasible gate with one return price. Prefer a full rest when feasible and charge 40 for a short one. Preserve the old stable queue order on ties. Bound expensive searches by the best known cost. No route survives a decision, including across map edits.

## Risks and verification

An exhaustive scan could regress paired walks. Count route calls in a disposable instrumented fixture and compare Release runs separately. Test budgets, unreachable routes, occupied and shared gates and deterministic ties. Compare opening and crowded state digests, settlement trace and simulation suite. Revert the candidate if behaviour differs. No claim about rendering.
