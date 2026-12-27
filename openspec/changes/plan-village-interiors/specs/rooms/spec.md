## ADDED Requirements

### Requirement: Inspect from Village
Village view SHALL allow inspecting any eligible completed building independently of Runa.

#### Scenario: Look inside
- **WHEN** a player chooses Inside, rotates, changes floors and leaves
- **THEN** the map remains in Village with its previous zoom, Runa stays unselected and no personal actions are available inside

#### Scenario: Ineligible sites
- **WHEN** a player selects construction or an outdoor workplace
- **THEN** no room entry is offered

### Requirement: Villager furniture orders
Players SHALL be able to choose a legal bed or public chest position and have a free villager build it.

#### Scenario: Place and build
- **WHEN** a player confirms a preview on a chosen floor
- **THEN** an available villager travels to the building and works before furniture appears at that position, with a single spare plank consumed for a chest and none for a bed
- **AND** housing capacity, floor limits, aisles, doors, equipment and worker reservations remain respected

#### Scenario: Wait and recover
- **WHEN** nobody is available or a same-build checkpoint is restored during delivery
- **THEN** the order persists without duplicate work, goods or charges and its status is visible

#### Scenario: Change plans
- **WHEN** the player cancels, removes the site or interrupts a delivery
- **THEN** no partial furniture appears and the carried material returns once

#### Scenario: Rearrange
- **WHEN** a player removes a bed and orders its replacement
- **THEN** the original bed limit and household capacity remain and personal inventory is untouched
