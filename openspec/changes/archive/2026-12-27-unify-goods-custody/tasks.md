## Village goods

- [x] 1. Pin ownership and transfer examples against the original simulation.
- [x] 2. Share inventory and transfer queries, consume the report in Goods and check reconciliation.
- [x] 3. Verify replay, focused player Goods views, simulation, coverage, strict specs and review.

## Focused evidence

On f8afe843 with the characterization cases, `dotnet run --project Tests -c Release -- --flows` passed. The mixed example has 14 public planks, five free, one travelling and eight held. Five of the eight are staged, queued or in the factory, with three protected for timber production. Private chests and personal packs remain separate. After extraction, FlowChecks.Run passed independently against the simulation, comparing both reporting periods for all catalog goods across camp, mixed custody, private supplies and a restored seven-day history. Reading the reports preserved serialized state.

See [combined verification](../2026-12-27-isolate-construction-work/tasks.md#integrated-verification-for-294298) for replay, recovery, player and performance evidence.
