## ADDED Requirements

### Requirement: Deliberate shore fishing
The game SHALL offer a shore cast only through explicit selection or a player-opened command.

#### Scenario: Arrive by water
- **WHEN** Runa enters play or stops beside an otherwise empty bank
- **THEN** Gather remains available without a fishing prompt or ground square

#### Scenario: Select a bank
- **WHEN** the player taps a valid bank or nearby water
- **THEN** the dock shows the fish icon and Fish label without a ground square
- **AND** only confirmation starts the cast at the previewed bank
