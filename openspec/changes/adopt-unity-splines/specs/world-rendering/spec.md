## ADDED Requirements

### Requirement: Spline geometry follows the playable grid
The shipped world SHALL use Unity Splines for banks, confirmed footpaths and farm boundaries without altering where residents can walk or build.

#### Scenario: A river bends near a crossing
- **WHEN** a river is rendered
- **THEN** water and bank tile centres remain on their respective sides and a completed crossing meets its dry approaches

#### Scenario: A paved route turns or branches
- **WHEN** a player confirms a route
- **THEN** paving follows its connected walkable cells, stays clear of neighbouring unconnected tiles and joins only confirmed exits

#### Scenario: Tilled soil expands
- **WHEN** the farm boundary is rebuilt
- **THEN** rails follow exposed edges without closing the gate of an accessible patch or cutting across adjacent yards
