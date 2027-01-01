## ADDED Requirements
### Requirement: Hall timber and hearth
The hall SHALL represent shared timber with outdoor-sized logs in open four-post stacks and keep the hearth and logs clear of furniture and feet.
#### Scenario: Loading shared logs
- **WHEN** a resident stores or takes logs
- **THEN** up to sixteen appear at outdoor length with the cut ends facing into the room and four upright posts around each stack
- **AND** the door, inspection and shared inventory rules still work
#### Scenario: Walking by the fire
- **WHEN** Runa walks past the hall hearth
- **THEN** flames rise behind burning timber over coals within stonework and the hearth and stack footprints stay blocked
- **AND** the central aisle remains open

### Requirement: Closed thresholds
Runa SHALL cross the closed doorway under a fade through black on Enter and Exit.
#### Scenario: Explicit return
- **WHEN** Runa enters from nearby
- **THEN** the scene fades out, switches to the indoor threshold at black and fades back in
- **WHEN** Runa exits from anywhere inside
- **THEN** the same transition returns her to the matching outdoor gate
- **AND** the hall shows closed leaves and reduced motion skips the transition
#### Scenario: Reverse view
- **WHEN** a resident turns the camera to reveal the entrance wall of a home, windmill or hall
- **THEN** a closed timber leaf fills the doorway behind the resident, leaving the cutaway view unobstructed when facing away

### Requirement: Warm hall floor
The village hall SHALL retain warm, distinct wood tones throughout the day.
#### Scenario: Inspecting at different times
- **WHEN** a player enters the hall at night or inspects it during the day
- **THEN** the boards read as warm chestnut with visible grain up close, darker at night and distinct from the red runner
- **AND** other room floors and placement feedback remain unchanged

### Requirement: Dimensional fire and open rack bases
The hall SHALL show animated three-dimensional fire and separate thin wooden sheets under both racks.
#### Scenario: Approaching the hearth
- **WHEN** Runa walks near the fireplace and turns the camera
- **THEN** flame shapes move independently between charred logs, remain rooted in the hearth and disappear with the cutaway wall
- **AND** reduced motion holds the effect still
#### Scenario: Loading racks
- **WHEN** the hall has zero, one or sixteen shared logs
- **THEN** each stack has its own continuous thin wooden base under the four posts and first row of logs
- **AND** the passage stays clear and stored logs keep their outdoor size
