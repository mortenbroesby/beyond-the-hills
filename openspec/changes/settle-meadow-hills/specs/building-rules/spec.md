## ADDED Requirements

### Requirement: Two landscapes for regular play
Both starts SHALL offer Grassy Highlands and River Meadow, save the selected landscape and retain the original start choices.

#### Scenario: Begin or found a village
- **WHEN** a player selects Grassy Highlands and begins from the village or explores with Runa and then founds one
- **THEN** the same grassy highlands, fitted cottage placement and village Land controls are available without loading a temporary village

#### Scenario: Resume a landscape
- **WHEN** the player levels clear ground and continues a normal checkpoint
- **THEN** the edits persist, occupied plots remain protected and the original landscape persists without a separate Hillside village scenario

#### Scenario: Two landscapes share the Meadow base
- **WHEN** map data is regenerated or a checkpoint is read
- **THEN** only the Meadow base is defined, retired identifiers are rejected and other test scenarios remain available

#### Scenario: Choose a flatter start
- **WHEN** a player chooses River Meadow instead of Grassy Highlands before starting alone or with a village
- **THEN** the western fields stay mostly flat, the original distant relief remains and continuing restores that choice without extra menus

#### Scenario: Bright crowns in the meadow
- **WHEN** sunlit trees appear by the hill and river in spring
- **THEN** the brightest foliage reads as softer green while shaded crowns, grass and pale bark keep their contrast
