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
- **THEN** it occupies five by six tiles extending behind the door, rejects overlapping use, preserves the front lane and exposes a 17 by 16 room with working chests and racks
- **AND** ordinary parcels keep their previous extent

#### Scenario: Approaching the landmark
- **WHEN** a resident walks through the enlarged hall and returns outside
- **THEN** the shell and its cutaway share the same dimensions, the steps meet the same floor and the door remains reachable
- **AND** recovery preserves furniture on the extended floor without increasing stock or housing capacity

#### Scenario: Supplies around the longer walls
- **WHEN** a mayor lays out the first timber yard beside the enlarged hall
- **THEN** the approach from the door influences site choice and the established opening checks still provide shelter by dawn and bread for the second supper

#### Scenario: Leaving the busy front lane
- **WHEN** a harvester passes waiting neighbours outside the enlarged hall in the first week
- **THEN** feet remain at least 0.30 tiles apart without displacing waiting villagers or changing route speed

### Requirement: Proportionate hall and indoor walking
The hall SHALL fit the same visitor inside and out and indoor travel SHALL use normal walking speed.

#### Scenario: Approaching from the lane
- **WHEN** Runa enters the hall
- **THEN** the shell is about ten percent smaller than the landmark trial and encloses a matching 17 by 16 floor with six storage chests
- **AND** the door clears her head, the chests stay within reach and the steps meet the same landing

#### Scenario: Walking indoors
- **WHEN** Runa crosses a clear floor in the hall or another building with running selected outside
- **THEN** she walks at the outdoor walking rate relative to her height, with a distance-based gait and no indoor run
- **AND** occupied cells remain blocked and exiting restores outdoor controls

#### Scenario: Consistent scale across cutaways
- **WHEN** a resident visits another cutaway building
- **THEN** the chest lid is as high relative to the visitor as in the hall and selection follows the raised model
- **AND** the inner and outer hall doors match in height and clear the visitor
