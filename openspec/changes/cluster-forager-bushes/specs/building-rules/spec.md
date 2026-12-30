## ADDED Requirements
### Requirement: Automatic berry clusters
The village SHALL group automatic berry plantings near the forager without displacing player orders.

#### Scenario: Room around the hut
- **WHEN** a forager and mayor have ample reachable grass
- **THEN** the three starters and up to six additional orders form separate staggered groups with clear approaches and space beside buildings

#### Scenario: Crowded and manual placement
- **WHEN** automatic placement has only isolated gaps
- **THEN** it leaves them open and respects occupied ground and roads
- **AND** a player can still paint an individual legal square
