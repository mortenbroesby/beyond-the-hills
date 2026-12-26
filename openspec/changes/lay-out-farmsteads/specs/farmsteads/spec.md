## ADDED Requirements
### Requirement: Plan barn and field together
The village SHALL reserve a long barn and a separately selectable adjoining field before work begins.
#### Scenario: Default
- **WHEN** a player accepts the default farm
- **THEN** the rotated reservation covers five by four tiles including five rear plots
#### Scenario: Custom field
- **WHEN** a player draws a rectangle of one to six clear tiles adjoining the rear or side
- **THEN** confirmation reserves those tiles instead and rejects detached, blocked or oversized plans without building
### Requirement: Recognisable farm
The farm SHALL have a long red barn, double doors, a hay loft and low field rails.
#### Scenario: Recovery
- **WHEN** the farm is restored or its crop harvested
- **THEN** reserved land retains its perimeter and worker access until released
