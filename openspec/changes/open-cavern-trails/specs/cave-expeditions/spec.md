## ADDED Requirements
### Requirement: Familiar indoor steering
Residents SHALL use camera-relative outdoor controls indoors and in the cave.
#### Scenario: Change direction
- **WHEN** a player steers with stick, WASD or arrows after tapping a destination
- **THEN** steering takes over without activating furniture or attacking, respects obstacles and stops on release

### Requirement: Open cave
The cave SHALL be a single explorable map.
#### Scenario: Explore
- **WHEN** Runa walks from the entrance through winding passages to the spring and vault
- **THEN** the camera follows without room changes and both routes allow backtracking

### Requirement: Timed combat
Runa SHALL have explicit defensive and offensive actions.
#### Scenario: Respond to a blow
- **WHEN** a troll signals a strike
- **THEN** Runa can step outside the marked area or guard and counter for extra damage
#### Scenario: Recover a visit
- **WHEN** a fight is restored or a defeated guard is revisited
- **THEN** pause protects the restore and earned drops and treasure cannot duplicate

### Requirement: Continuous stride
The presenter SHALL preserve stride between simulation updates.
#### Scenario: Render faster than simulation
- **WHEN** a resident walks through rooms or the cave at a higher frame rate than the simulation
- **THEN** intermediate frames advance smoothly, without alternating idle and walking poses, and pause holds position
