## ADDED Requirements

### Requirement: Optional guidance
The player SHALL control hints separately from tutorials and the game SHALL remember the choice locally.

#### Scenario: Quiet start
- **WHEN** a player starts without a saved preference
- **THEN** hints are off and no hint control appears on the map

#### Scenario: Reversible help
- **WHEN** a player turns hints on and later off in Settings
- **THEN** the eligible Village map shows guidance only while enabled and no tutorial starts

### Requirement: First welcome
Village hints SHALL explain the first invitation without taking action for the player.

#### Scenario: Preparation
- **WHEN** an opted-in founder checks progress
- **THEN** the guide distinguishes completed and missing requirements for the hall, square, spare bed and public food and leads to the relevant view without spending

#### Scenario: A guest arrives
- **WHEN** the player reviews a visitor at dawn
- **THEN** joining still requires explicit welcome and the guide retires after success even after same-build restore
