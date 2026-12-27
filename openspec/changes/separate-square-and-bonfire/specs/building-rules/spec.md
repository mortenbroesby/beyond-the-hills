## ADDED Requirements

### Requirement: Civic clearance
A square SHALL preserve one clear tile to buildings and farmland except for the founding hall centred behind the square.

#### Scenario: Approach the gate
- **WHEN** a square touches the hall
- **THEN** only the centred extension beyond its front gate is valid in each bearing

#### Scenario: Keep a freestanding square
- **WHEN** a farm, yard or square would close the gap in either placement order
- **THEN** the plan fails without spending materials and a spaced site remains possible

### Requirement: Community bonfire
The village SHALL support a separately placed entertainment bonfire.

#### Scenario: Build independently
- **WHEN** the player chooses a bonfire in Village construction and confirms a valid preview
- **THEN** one spare plank creates a seated fire circle independent of the rounded civic square

#### Scenario: Evening in River Meadow
- **WHEN** residents have a shared free evening with time before supper
- **THEN** neighbours can meet at the separate fire while the square retains civil functions and the two locations survive same-build restore

### Requirement: Room to start building
The opening Village SHALL present buildable land alongside the inhabited core.

#### Scenario: Choose a first project
- **WHEN** a new village opens and the player selects a cottage or woodcutter
- **THEN** the overview includes free land and a valid site can be previewed, moved or cancelled before spending anything

#### Scenario: Keep individual journeys
- **WHEN** Runa starts independently or a saved camera is restored
- **THEN** the opening village framing does not override that view

### Requirement: Clear village centre
Decorative bushes SHALL leave the inhabited centre and civic sites clear.

#### Scenario: Look across the clearing
- **WHEN** a player views a village from any bearing after arrival or reload
- **THEN** decorative shrubs stay out of the hall clearing and away from the square, fire circle and building edges while real berry patches and the outer landscape remain
