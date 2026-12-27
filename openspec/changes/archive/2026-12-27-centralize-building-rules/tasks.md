## Building rules

- [x] 1. Pin existing layout and costs for all kinds and verify the original queries.
- [x] 2. Group immutable rules and remove planner indirection. Compare results and orientation checks.
- [x] 3. Verify integrated simulation, recovery and placement, coverage and current-head review.

## Focused evidence

Before and after extraction on f8afe843, `dotnet run --project Tests -c Release -- --building-rules` passed. Checked all 21 kinds, 84 rotated plot sizes, complete and unfinished entry, beds, dimensions and both prices. OrientationChecks and ConstructionBudgetChecks also passed, covering entrance placement, construction, removal, cost projections, protected timber and recovery.

Repeated construction of the immutable layout increased median tick batch time by about 3% in the integrated .NET crowd profile. Reuse one layout per kind, retaining the switch fallback for unknown values. With this change all 21 layout checks and the combined settlement trace passed. See #298 for the integrated measurements.

See [combined verification](../2026-12-27-isolate-construction-work/tasks.md#integrated-verification-for-294298) for replay, recovery, player and performance evidence.
