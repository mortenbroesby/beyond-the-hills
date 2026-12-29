## ADDED Requirements

### Requirement: Outdoor blacksmith
A completed blacksmith SHALL operate entirely on the village map.

#### Scenario: Approach the smithy
- **WHEN** Runa walks to the smithy or the village selects it
- **THEN** neither Enter nor Inside opens a room and no furniture order is possible
- **AND** other nearby rooms remain available

#### Scenario: Make iron
- **WHEN** the village orders iron or changes the drive
- **THEN** the existing work and power controls remain usable outside and the assigned smith is visible at the anvil
