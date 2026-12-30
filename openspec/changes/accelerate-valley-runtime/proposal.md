## Why

Building Rush still misses the 30 fps target in packaged profiles. Starting a map, advancing work and presenting the world are separate costs. Measure each before spending memory or changing how often work runs.

## What Changes

Remove repeated calculations or allocations in map creation, resident simulation and world refresh where paired profiles show a benefit. Players should see the same river crossings, residents, deliveries, camera motion and controls (decisions 05, 06, 11, 12, 19, 20, 27).

## Impact

Assets/Simulation, Assets/World, related profiling and Tests. No economy, save format, art, input or release changes.

Include the Chrome checkpoint runner in the verification scope. It must allow the Unity frame reporting success to finish before starting its persistence delay.
