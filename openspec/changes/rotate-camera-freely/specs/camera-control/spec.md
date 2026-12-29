## ADDED Requirements

### Requirement: Continuous outdoor and building rotation

The player SHALL be able to stop at any yaw using held Q/E or a two-finger twist while retaining tilt and screen-relative control.

#### Scenario: Release between shortcuts

- **WHEN** a player turns past a full revolution and releases both keys
- **THEN** the view holds its intermediate angle and preserves centre, zoom and ground picking

#### Scenario: Pinch with incidental twist

- **WHEN** a player pinches or spreads on the map with small angle changes
- **THEN** only zoom changes, even if the fingers turn later in the same gesture

#### Scenario: Twist with incidental pinch

- **WHEN** a player twists with small span changes
- **THEN** only yaw changes, even if the fingers spread later in the same gesture

#### Scenario: Wait and reset

- **WHEN** fingers wobble below the intent threshold or hold still
- **THEN** neither zoom nor yaw changes
- **AND** replacing a finger, cancelling, or lifting the last one cannot jump the view or issue a tap
- **AND** the next pair can choose either gesture independently

#### Scenario: Pinch inside a building

- **WHEN** two fingers pinch in a room
- **THEN** the angle and automatic room framing stay fixed

#### Scenario: Inspect a room

- **WHEN** the player rotates inside a building and returns outside
- **THEN** the far walls frame the rotating view, floor selection remains accurate, no furniture is placed by turning and the outside angle is unchanged

### Requirement: Direct control over Runa

A tap or click on empty space SHALL NOT set a walking destination for Runa.

#### Scenario: Outside before and after founding

- **WHEN** a player taps or clicks ordinary empty ground while guiding Runa
- **THEN** no walk starts and joystick, keyboard and explicit resource choices remain available

#### Scenario: Indoor movement

- **WHEN** a player taps an unoccupied floor away from a door or object in a room or cave
- **THEN** Runa stays put and floor selection for an active furnishing plan still works

#### Scenario: Explicit chest approach and return

- **WHEN** a vault replay taps the chest and finishes the encounter
- **THEN** the replay verifies the warden pose and disappearance independently of resident renderers
