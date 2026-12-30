## ADDED Requirements

### Requirement: Continuous town hall footing
The hall SHALL retain one foundation design across personal entry, inspection and exit.

#### Scenario: Opening the roof
- **WHEN** a resident enters the town hall
- **THEN** the two stone courses and three oak steps remain in the same world positions and the boards meet the top of the foundation

#### Scenario: Crossing the stairs
- **WHEN** a resident moves from the lane onto the floor and back
- **THEN** the walker follows the stair height without changing zoom or moving the foundation

#### Scenario: Inspecting the mill
- **WHEN** the windmill opens
- **THEN** it retains its own sill and steps

#### Scenario: Room behind the hall
- **WHEN** a player places a hall at any bearing or starts with one
- **THEN** it occupies three by four tiles with the additional row at the rear, rejects overlapping use, preserves the front lane and exposes a 13 by 12 room with working chests and racks
- **AND** ordinary parcels keep their previous extent
