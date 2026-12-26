## ADDED Requirements
### Requirement: Visible operation
Staffed workplaces SHALL show work from the outside.
#### Scenario: Cutting
- **WHEN** a worker is processing logs at a completed sawmill
- **THEN** the operator handles a moving feed mechanism at the mill and the motion stops when processing stops
#### Scenario: Covered oven
- **WHEN** a bakery is processing flour
- **THEN** a lit oven and chimney smoke indicate the shift and go out when idle, respecting reduced motion
### Requirement: Separation from the village hall
A sawmill SHALL leave at least three tiles between its yard and the hall yard.
#### Scenario: Too close
- **WHEN** a proposed sawmill in any orientation overlaps the hall yard expanded by three tiles
- **THEN** the planner and player cannot order it and the preview explains the required clearance
#### Scenario: At the boundary
- **WHEN** the closest yard edges have three clear tiles between them on a valid site
- **THEN** placement succeeds and roads may occupy the gap
