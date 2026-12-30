## ADDED Requirements

### Requirement: Playable merchant interior
The opt-in visit SHALL combine a painted room and moving 3D Runa without changing ordinary play.

#### Scenario: Explore
- **WHEN** a player moves with keys or a phone stick or chooses a destination
- **THEN** Runa walks on the visible floor and can reach the counter, door, shelves and stove
- **AND** reaching any of them spends nothing

#### Scenario: Barter
- **WHEN** the player examines an offer and cancels
- **THEN** all loaves remain and the player can resume walking
- **WHEN** the player confirms an affordable exchange
- **THEN** the visit records its cost once and the chosen keepsake changes a subsequent interaction

#### Scenario: Leave
- **WHEN** the visitor leaves and returns to the main game
- **THEN** normal title controls and checkpoint availability are preserved, with no transfer of demonstration goods
