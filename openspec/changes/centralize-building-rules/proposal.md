## Why

Adding a building currently requires checking separate switches for the yard, room, storeys, housing and outdoor access. BuildingCost reads stone through the planner even though both materials are already defined together.

## What Changes

Group existing spatial and housing facts by building kind. Read both prices from the existing generated production catalog. Preserve decisions 11, 12, 13, 17 and 27.

## Capabilities

### New Capabilities
- building-rules: shared layout and material queries for existing buildings.

## Impact

Simulation and parity tests. Leave production data, authoring, generator, artwork, research and balance unchanged. This is separate from the proposed data-authoring trial in consolidate-valley.
