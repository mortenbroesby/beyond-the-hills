## Why

Decisions 08 and 27 require residents to keep their identity, pace and visible position through work, passing and takeover. Today the spacing pass mixes several ordering rules and converts the same footprint to world coordinates inside nested loops.

## What Changes

Separate the simulation’s movement bookkeeping, lane placement, pair steering, wall corrections and arrival steps. Compute each wall’s clearances once per pass.

## Capabilities

### Modified Capabilities

- `village-simulation` preserves existing behaviour under the new implementation.

## Impact

Characterize individual movements and crowded and opening days before the refactor.
