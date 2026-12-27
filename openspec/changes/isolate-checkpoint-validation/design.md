## Context

ValleySave.Parse mixes Unity JSON and publication metadata with validation of mutable Town data. Keep the two-slot behavior described in [protect-valley-checkpoints](../protect-valley-checkpoints/tasks.md).

## Goals / Non-Goals

Provide a single simulation acceptance path usable by player and headless tests. Keep the existing data and rule order. No migration, automatic repair, new persisted state or changes to storage.

## Decisions

Retain build identity, slot selection, sequence and JSON handling in Play. Pass the settlement and overview flag to a stateless simulation validator. Group prerequisites, world and sites, workers and dependent domain checks into named methods. Keep short-circuit evaluation and reject malformed nested references safely.

## Risks / Trade-offs

Moving checks can change evaluation order or hide malformed input. Compare a deterministic sample against the pre-extraction predicate and exercise valid and damaged saves, including an in-flight job. Verify the actual packaged recovery path separately.

## Delivery sequence

After this change, scope worker assignment and cancellation, existing building rules, stock reservations and further Town extractions separately. Each requires its own validated spec, replay and regression evidence. Navigation and populated profiling stay with consolidate-valley.

### Recovery fixture amendment

The original packaged recovery scenario stopped at Pick Sawmill before any save in all three layouts. Probe its prescribed plots against the original simulation. Adjust only stale proof setup to exercise the same ordinary controls, buildings and recovery assertions. No relaxation of placement or recovery checks.
