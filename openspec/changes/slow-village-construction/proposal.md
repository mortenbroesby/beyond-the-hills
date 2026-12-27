## Why

A one-plank turf cottage can be built in 7.2 seconds at normal speed with a shared hammer. Give labour a meaningful cost and let players trade other village work for faster housing.

## What Changes

- Trial longer building work after materials arrive, especially for small homes.
- Keep existing crew controls, building bills, opening hall, personal camps and production timing.

## Capabilities

### Modified Capabilities
- `construction-work`: Tune the labour curve and preserve progress, crew contributions and recovery.

## Impact

Decisions 12 and 19. Simulation, checkpoint validation, regression checks and player guidance. No new UI or save migration.

Opening checks revealed a missed first cottage deadline. Let the planner request helpers for its early projects to preserve shelter and food deadlines.
