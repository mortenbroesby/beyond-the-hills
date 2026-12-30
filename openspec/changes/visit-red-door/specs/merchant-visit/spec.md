## ADDED Requirements

### Requirement: Playable merchant interior
The opt-in visit SHALL present a fully painted interactive room without changing ordinary play.

#### Scenario: Explore
- **WHEN** a player taps painted objects or pans the narrow view
- **THEN** Liv, door, shelves and stove are accessible without a character model or joystick
- **AND** dragging or examining spends nothing

#### Scenario: Discovery
- **WHEN** the player follows the clues across the painted room
- **THEN** a hidden reward is revealed with a visible result and can be examined again

#### Scenario: Barter
- **WHEN** the player examines an offer and cancels
- **THEN** all loaves remain and the player can resume exploring
- **WHEN** the player confirms an affordable exchange
- **THEN** the visit records its cost once and the chosen keepsake changes a subsequent interaction

#### Scenario: Leave
- **WHEN** the visitor leaves and returns to the main game
- **THEN** normal title controls and checkpoint availability are preserved, with no transfer of demonstration goods
