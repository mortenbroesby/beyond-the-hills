## ADDED Requirements

### Requirement: Continuous outdoor and building rotation

The player SHALL be able to stop at any yaw using held Q/E or a two-finger twist while retaining tilt and screen-relative control.

#### Scenario: Release between shortcuts

- **WHEN** a player turns past a full revolution and releases both keys
- **THEN** the view holds its intermediate angle and preserves centre, zoom and ground picking

#### Scenario: Twist and pinch

- **WHEN** the same two fingers turn and spread on the map
- **THEN** yaw and zoom follow the gesture without repeated motion at rest
- **AND** replacing a finger or lifting the last one cannot jump the view or issue a tap

#### Scenario: Inspect a room

- **WHEN** the player rotates inside a building and returns outside
- **THEN** the far walls frame the rotating view, floor selection remains accurate, no furniture is placed by turning and the outside angle is unchanged
