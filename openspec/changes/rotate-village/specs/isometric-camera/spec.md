## ADDED Requirements

### Requirement: Four isometric bearings

The player SHALL be able to rotate in quarter turns while retaining centre, scale, tilt, current resident and work.

#### Scenario: Four turns

- **WHEN** the player turns four times
- **THEN** the starting projection returns and every turn preserves equal projected ground axes, vertical up and ground picking

#### Scenario: View from behind

- **WHEN** the player views the far side of the hall and bridge
- **THEN** the hall has finished walls, corners, rear gable and roof edges, bridge ends stay fixed, and scenery stays anchored

#### Scenario: Personal play

- **WHEN** a resident is controlled during a turn
- **THEN** screen-relative steering follows the new direction, the camera reveals no land and no command is issued

#### Scenario: Reverse view in personal play

- **WHEN** the hall or a solid fir blocks the controlled resident
- **THEN** the player can still follow the resident through the foreground without a selection marker, and village management shows normal occlusion

#### Scenario: Ground contact at the hall

- **WHEN** a resident at the gate is viewed across the roof in personal play
- **THEN** the cutaway reveals the boots and surrounding ground together so a roof edge cannot read as a platform under the feet
- **AND** turning back to the unobstructed entrance or leaving personal play restores the intact building
