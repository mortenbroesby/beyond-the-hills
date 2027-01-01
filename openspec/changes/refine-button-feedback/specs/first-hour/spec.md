## ADDED Requirements

### Requirement: Feedback belongs to the active control
The game SHALL separate transient pressure, disabled availability and persistent selection without moving the hit region or waiting for animation.

#### Scenario: Hold and release
- **WHEN** a player holds Cook
- **THEN** the press is visible within its existing bounds and release opens recipes once without starting production

#### Scenario: Inspect and choose in the pack
- **WHEN** a player opens Pack and selects a slot
- **THEN** the selection remains visible after a brief acknowledgement, disabled actions have no active target and scrolling does not select

#### Scenario: Reduce motion
- **WHEN** Reduce motion is enabled
- **THEN** the press cue and selected state remain legible without animated settling or panel travel
