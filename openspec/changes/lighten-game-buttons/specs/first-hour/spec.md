## ADDED Requirements

### Requirement: Light action surfaces across the journey
The game SHALL use flat secondary and prominent button faces without decorative bevels while preserving visible interaction states.

#### Scenario: Common commands
- **WHEN** a player moves between the opening, field, inventory, village inspector and journal
- **THEN** related actions share quiet blue surfaces and prominent actions use honey with dark text, with distinct feedback and warnings

#### Scenario: Underground
- **WHEN** the player approaches a vein, opens the mine book, pauses or returns home
- **THEN** the mine action and header use the lighter treatment, the joystick remains anchored and the actions remain directly reachable

#### Scenario: Room actions with multiple participants
- **WHEN** a player opens school or tavern room controls while several residents are present
- **THEN** the activity label describes the group and updates as attendance changes
