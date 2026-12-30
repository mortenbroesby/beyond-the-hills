## ADDED Requirements

### Requirement: Equivalent valley workloads
The engine SHALL avoid redundant generation, simulation and presentation work while preserving observable results at the same inputs.

#### Scenario: Start or restart
- **WHEN** a seeded valley is generated again after another map
- **THEN** terrain, crossings and starting state match fresh generation without stale data

#### Scenario: Advance a village
- **WHEN** opening, crowded and construction scenarios advance one day with identical inputs
- **THEN** sampled state digests, work and outcomes match the baseline

#### Scenario: Refresh a changing scene
- **WHEN** a player moves the camera or residents and sites change after a steady frame
- **THEN** the world reflects the current state on the same frame with unchanged detail

#### Scenario: Cross a streaming boundary
- **WHEN** the camera moves between regions, including at the map edge
- **THEN** the visibility window agrees with Known for every cell, including unknown margins, and preserves the exact explored bounds

#### Scenario: Revisit a river bank
- **WHEN** a camera crosses a terrain window and returns or jumps beyond the old window
- **THEN** positions, tint, shore, surface and flow attributes and triangle order match a fresh build of each window, without retaining distant windows

#### Scenario: Check player profile inputs
- **WHEN** comparing elapsed and fixed frame profiles
- **THEN** both require the same current Building Rush settlement and reject a different initial site count
