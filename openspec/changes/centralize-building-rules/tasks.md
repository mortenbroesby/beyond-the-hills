## Building rules

- [x] 1. Pin existing layout and costs for all kinds and verify the original queries.
- [x] 2. Group immutable rules and remove planner indirection. Compare results and orientation checks.
- [ ] 3. Verify integrated simulation, recovery and placement, coverage and current-head review.

## Focused evidence

Before and after extraction on f8afe843, `dotnet run --project Tests -c Release -- --building-rules` passed. Checked all 21 kinds, 84 rotated plot sizes, complete and unfinished entry, beds, dimensions and both prices. OrientationChecks and ConstructionBudgetChecks also passed, covering entrance placement, construction, removal, cost projections, protected timber and recovery.
