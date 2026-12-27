## Why

Overview currently adds protected materials to reserved stock itself and repeats inventory queries for the same row. The UI can drift from the transfer and daily accounting rules. Machine stock is counted separately from other reservations.

## What Changes

Provide one simulation query for a catalog goods row, retaining public ownership, free transfers, carried loads, held goods and daily change. Decisions 11, 12, 17 and 27. Preserve the existing Goods presentation and all economic rules.

## Capabilities

### New Capabilities
- village-goods: reconcile public totals with transferable, carried and held quantities.

## Impact

HallSupply, Town accounting, transfer queries, Goods and focused tests. No machine, production, balance, storage or UI layout changes.
