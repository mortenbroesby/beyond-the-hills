## Why

Building rush costs 24.9 ms per world refresh on Mac and 23 ms in Chrome at the median. [The previous run](../consolidate-valley/players.md) cannot identify which visual update to improve.

## What Changes

Measure residents, buildings, gardens and the remainder of world refresh separately. Remove avoidable work from the largest measured contributor. Keep the current art, timing and controls.

## Impact

Decisions 05, 09, 11 and 27. The player should see the same settlement and movement at all bearings and zoom levels with less time spent on each frame. Keep the simulation, saves, UI layout and camera unchanged.
