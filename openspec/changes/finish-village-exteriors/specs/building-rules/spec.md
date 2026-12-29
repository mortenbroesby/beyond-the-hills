## ADDED Requirements

### Requirement: Finished village exteriors
The game SHALL present all permanent village buildings as solid Nordic structures with shaped details appropriate to their use.

#### Scenario: Compare neighbours
- **WHEN** looking at completed homes or workshops from different bearings and zooms
- **THEN** the same solid roof, framing and trade details stay attached to each structure and leave entrances and working equipment clear

#### Scenario: Build and return
- **WHEN** a resident builds a structure and the player later restores the same build
- **THEN** its finished fittings follow the correct phase and the original plot, access and equipment remain usable

#### Scenario: Exercise the finished village
- **WHEN** running the architecture proof on the current Meadow terrain
- **THEN** the six projects finish through normal construction and the restored site, home, machinery and access checks run

### Requirement: Open-air sawmill structure
The sawmill SHALL expose the working floor and moving saw from the map, with no long canopy or enclosing wall.

#### Scenario: Watch and select a mill
- **WHEN** following a log through an operating sawmill and turning the view
- **THEN** the feed and saw are visible from either side, the drive remains supported, and tapping the structure opens its inspector

#### Scenario: Check building taps
- **WHEN** Runa taps the cabin or ruins on foot before the workshop survey
- **THEN** the tapped structure identifies the correct rumour without starting a walk

### Requirement: Working quarry lift
A working quarry SHALL pair its crew with the winch and only carry stone on the return.

#### Scenario: Watch one batch
- **WHEN** a resident works the quarry
- **THEN** the operator turns the crank from clear footing, the empty skip descends once, stone appears at the pit floor, and the loaded skip rises before collection

#### Scenario: Stop the winch
- **WHEN** work stops or motion is reduced
- **THEN** the parked basket is empty and the worker does not swing a pick at empty air

#### Scenario: Load at contact
- **WHEN** the empty skip reaches the stone surface
- **THEN** the working section drops as the skip fills and stays down on ascent and collection, without awarding an extra cut
- **AND** an interrupted batch leaves no permanent cut

### Requirement: Longhouse roof shading
The timber longhouse SHALL shade the area beneath its own eaves.

#### Scenario: Inspect either slope
- **WHEN** viewing the longhouse from each of the four map bearings
- **THEN** no diagonal band of wall shade cuts across either shingled slope

### Requirement: Receive a quarry load
The quarry SHALL bring its loaded basket within reach of the operator before collection.

#### Scenario: Collect from the basket
- **WHEN** a resident finishes winding up a quarry load
- **THEN** the jib and suspended load swing together above the lip, the resident reaches into the lowered basket with both hands, and collection leaves an empty basket returning over the pit

#### Scenario: Quiet derrick
- **WHEN** reduced motion is enabled or production is interrupted
- **THEN** the basket parks empty without an extra delivery or an abandoned load
