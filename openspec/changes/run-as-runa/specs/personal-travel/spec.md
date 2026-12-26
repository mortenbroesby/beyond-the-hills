## ADDED Requirements

### Requirement: Runa runs outdoors by default
Runa SHALL run when steered at full strength or following a personal outdoor destination while villagers retain their walking speeds.

#### Scenario: Phone and desktop
- **WHEN** the player pushes the touch stick fully, uses WASD or arrows, or selects a clear destination by tap or click
- **THEN** Runa covers a flat tile in five simulation ticks and her stride quickens without changing world time
- **AND** moving diagonally does not grant an extra axis of speed

#### Scenario: Precision and safety
- **WHEN** a player tilts the stick gently, holds Shift with movement keys, releases steering or meets a wall
- **THEN** the player can walk slowly, stop promptly and stay on legal ground without authorising work

#### Scenario: Handoff and restore
- **WHEN** a player restores a route or hands control to the village
- **THEN** the saved destination remains reachable and unattended travel, jobs, room movement and combat retain their existing timing
