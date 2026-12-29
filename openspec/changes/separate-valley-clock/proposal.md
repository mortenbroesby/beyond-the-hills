## Why

Town.Tick mixes fraction accounting, per-step steering, simulation phase ordering and end-of-frame notifications. DailyLife combines the day boundary with household and inventory distribution. Decisions 18 and 28 depend on predictable order when time accelerates or pauses.

## What Changes

Pin clock, supper and recovery boundaries before separating the batch, fixed step and day schedule.

## Impact

village-simulation simulation rules and Release checks. Preserve gameplay, serialized fields and Unity independence.
