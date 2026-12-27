## Context

Public stored stock includes protected timber supplies. Materials already at a site, salvage and machine buffers stay owned but unavailable. Worker cargo stays separate until delivery. Personal packs and private chests are outside the public balance.

## Goals / Non-Goals

Compute the existing Goods columns once per row. Share the counting and transfer rules with the simulation. Keep noncatalog resources and special iron ore handling separate. No mutable ledger or new persisted data.

## Decisions

Use a read-only value snapshot of stored, carried and reserved quantities. Derive free stock from that stored amount and the same timber reserve policy used for transfers. Derive held by subtracting free and carried from total. Reuse the total to calculate today's change. Yesterday changes only the comparison interval, not the current stock.

## Risks / Trade-offs

Avoid running timber forecasts on ordinary inventory reads. Keep queued recovery, in-transit cargo, protected warehouse stock and machine buffers distinct. Preserve all existing special cases including unopened halls.
