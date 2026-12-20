## ADDED Requirements

### Requirement: Explore a seeded ruin
The valley SHALL contain one reachable hidden ruin with a voluntary, single-use choice for Runa.

#### Scenario: Discovery
- **WHEN** a resident follows the fourth rumour on any map
- **THEN** normal movement reveals a protected ruin with a walkable approach and no automatic reward

#### Scenario: Investigate and leave
- **WHEN** Runa inspects the entrance and withdraws or changes roles
- **THEN** the choice stays available to Runa at the ruin and no other villager can claim it

#### Scenario: Safe supplies
- **WHEN** Runa chooses two bread
- **THEN** add both to her pack exactly once or leave the encounter untouched if they do not fit

#### Scenario: Risk the supplies
- **WHEN** Runa goes deeper
- **THEN** forfeit the ruin bread and resolve a seeded 50% chance of a compass once with no penalty to carried goods

#### Scenario: Keep the compass
- **WHEN** Runa wins and is directly guided
- **THEN** movement reveals twelve tiles of sight without stacking lantern effects or affecting other residents

#### Scenario: Restore the ruin
- **WHEN** the game restores a same-build checkpoint
- **THEN** preserve location, odds outcome and claim status and reject impossible outcomes

#### Scenario: Steer onto the entrance
- **WHEN** Runa stops anywhere on the ruin approach tile after free steering
- **THEN** allow inspection and the same explicit reward choices as a tapped route while rejecting adjacent tiles
