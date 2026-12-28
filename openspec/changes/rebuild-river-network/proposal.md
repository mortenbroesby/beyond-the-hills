## Why

The owner rejected the river implementation after the confluence study. The meadow still reads as a cut strip. A profile per map row forces water to follow a single axis.

## What Changes

Retire the row generator for both ordinary starts and replace the bed, water shading and flow simulation with a planar river network. Keep the two rivers, changing widths, existing building costs, bridge gameplay and other scenarios' authored map constraints. Decisions 05, 06, 11, 12, 20 and 27 apply.

## Capabilities

### Modified Capabilities
- building-rules: Water geometry determines usable land and access.

## Impact

Terrain, rendering, movement, fishing, placement, tests and proof captures. No save migration.

## Owner amendment · boundary flow

Both rivers enter from outside the playable map. Their shared course exits beyond the opposite edge. Keep the main village channel broad, with no one-tile crossing constraint. Defer bridge redesign.
