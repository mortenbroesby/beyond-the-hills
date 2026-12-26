## ADDED Requirements

### Requirement: The player decides when to raise the hall

An invited party SHALL start village construction only on an explicit order at the completed shelter after arrival and unloading.

#### Scenario: Permission to start

- **WHEN** Runa visits a temporary fire, waits for the cart, walks away from home or backs out of the hall preview
- **THEN** no hall is ordered, no stores are spent and nobody starts work

#### Scenario: An actual work crew

- **WHEN** the player confirms the cost and chooses who plans construction
- **THEN** Marta and Erik become the two village workers at the chosen gate and use real stock and working time to raise the hall
- **AND** Runa retains personal control and her pack, and the same valley, day, discoveries and meal history continue

### Requirement: The chosen home anchors the economy

Village activity SHALL use the player's hall position for trips and planning. The two remaining starting planks SHALL support a woodcutter and sawmill.

#### Scenario: A distant settlement

- **WHEN** the player starts on the west bank far from the original clearing, builds the hall and opens timber production
- **THEN** workers return to the chosen gate and deliver a plank there without needing a road to the original clearing
- **AND** home commands and road previews point to that same gate

#### Scenario: Entrust and reclaim

- **WHEN** the player entrusts planning to Marta, walks away and later reclaims planning
- **THEN** work can progress in Runa's absence and existing construction survives the change in responsibility

### Requirement: Preserve the journey

Checkpoints SHALL preserve the one-time transfer in the same build and reject incompatible builds.

#### Scenario: Reload and return

- **WHEN** a player restores during hall work or following a completed delivery
- **THEN** the same gate, terrain, roster, stock and order survive with no replayed arrival or repeated grant

#### Scenario: Ordinary play

- **WHEN** the player follows the existing village flow on any preset
- **THEN** the established origin, opening stock and roster are unchanged
