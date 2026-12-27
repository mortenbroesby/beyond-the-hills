## ADDED Requirements

### Requirement: One menu after the animated opening
The Web player SHALL show the night loading scene until the game can present the Satin menu.
#### Scenario: Loading
- **WHEN** game data is delayed
- **THEN** the visitor sees the title, real progress, version and music access without a temporary navigation menu
- **AND** decorative motion stops under reduced motion
#### Scenario: Game ready
- **WHEN** loading succeeds
- **THEN** the night scene yields promptly to the game menu with Play or Continue and the same music preference
- **AND** new games and replacements go through the ordinary game controls
#### Scenario: Interrupted download
- **WHEN** loading stalls or fails
- **THEN** retry remains available without discarding the save or looping
