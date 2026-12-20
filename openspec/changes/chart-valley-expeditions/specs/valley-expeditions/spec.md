## ADDED Requirements

### Requirement: Explore from the village
The game SHALL expose a village adventure view on the live map with named heroes, rumours, costs and discoverable landmarks.
#### Scenario: Scout first
- **WHEN** a player opens the hall before building and chooses a free scout
- **THEN** a named available villager walks to the ridge while others can work
- **AND** only actual exploration reveals the terrain
#### Scenario: Inspect before spending
- **WHEN** the player previews, turns the map, or lacks a provision or eligible hero
- **THEN** no stock is charged and the player can see what the journey needs

### Requirement: Round trip custody
The simulation SHALL keep a single travelling hero, their provisions and their find on the shared clock.
#### Scenario: Recall
- **WHEN** a paid trip is recalled before arrival or control is requested
- **THEN** the hero returns with the original provision and the hall receives it once
#### Scenario: Restore a journey
- **WHEN** time pauses or a same-build checkpoint is restored on either leg
- **THEN** the hero and load remain consistent and delivery happens once after resuming
- **AND** foreign builds and impossible loads are rejected

### Requirement: Discovery helps the settlement
The game SHALL distinguish discovery from delivery and connect finite supplies and folklore to existing workshops.
#### Scenario: Return with stone or ore
- **WHEN** the hero reaches a deposit
- **THEN** one seam is spent and only returning adds stone or a pair of ore to hall supplies
- **AND** an exhausted deposit refuses another order
#### Scenario: Deliver the grove blessing
- **WHEN** the hero brings the grove blessing home
- **THEN** the next three completed sawmill loads each yield one extra plank
- **AND** a second blessing cannot overwrite unused charges
