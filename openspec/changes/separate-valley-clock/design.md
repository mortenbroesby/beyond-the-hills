## Design

Preserve SimulationClock conversion and Town fields. Give start-to-end notifications a transient snapshot, keep the fixed-step phase order explicit and separate dawn, waking and supper from the schedule. Keep the existing meal planner, sharing its child priority comparator with the forecast and deriving hunger from actual plates. Retain the same sorted adult copy, child order and adventurer exclusion. No new persisted state or changes to pacing.

## Risks

Cave steering belongs to the whole frame. A return must not route leftover input to the surface. Supper takes place before incoming deliveries and dawn rolls the ledger before reviews. Notifications compare endpoints, even for steps crossing both events. Test partial ticks, batches, receipts, capacity, shift boundaries and same-build recovery.
