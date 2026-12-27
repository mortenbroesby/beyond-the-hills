## ADDED Requirements

### Requirement: Detailed adventure chart
The adventure map SHALL render sub-cell detail at a resolution of at least 632×366 without changing the map projection or scout targets.

#### Scenario: Inspect the map
- **WHEN** the player opens the adventure map
- **THEN** the gold frontier and river are distinct, north remains up and unexplored areas hide real terrain and paths

#### Scenario: Change the valley
- **WHEN** discovery, roads or bridges change
- **THEN** the chart updates at the same coordinates and only confirmed roads appear

#### Scenario: Follow a scout
- **WHEN** the scout moves across unchanged terrain
- **THEN** the marker moves over the cached chart and the previous travel controls remain available
