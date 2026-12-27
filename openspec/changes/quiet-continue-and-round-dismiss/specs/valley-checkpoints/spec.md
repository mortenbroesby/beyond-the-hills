## ADDED Requirements

### Requirement: Quiet continuation and Settings
Successful recovery SHALL return the player to the saved game without a restore announcement.

#### Scenario: Either role continues
- **WHEN** a player resumes a saved outdoor valley as Runa or in Village view
- **THEN** the saved view returns without a success notice on the map or in Settings
- **AND** failed saves still report the problem

#### Scenario: Dismiss Settings
- **WHEN** the player opens Settings from the title or during play or opens its Scenarios page
- **THEN** the top right close action has a round outline and centred cross with at least 44 logical units of touch area
- **AND** closing returns to the previous screen
