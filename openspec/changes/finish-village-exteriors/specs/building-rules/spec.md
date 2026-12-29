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
