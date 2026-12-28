## ADDED Requirements

### Requirement: River Meadow includes hills
The two public starts SHALL share the sculpted highlands, save their terrain and retain the original start choices.

#### Scenario: Begin or found a village
- **WHEN** a player begins from the village or explores with Runa and then founds one
- **THEN** the same grassy highlands, fitted cottage placement and village Land controls are available without loading a temporary village

#### Scenario: Resume a landscape
- **WHEN** the player levels clear ground and continues a normal checkpoint
- **THEN** the edits persist, occupied plots remain protected and the player cannot select another regular map or a separate Hillside village

#### Scenario: Only Meadow remains
- **WHEN** map data is regenerated or a checkpoint is read
- **THEN** only River Meadow is defined, retired identifiers are rejected and other test scenarios remain available
