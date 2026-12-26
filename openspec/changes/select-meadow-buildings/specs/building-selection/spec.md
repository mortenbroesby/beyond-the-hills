## ADDED Requirements

### Requirement: Inspect visible buildings
The map SHALL allow inspection of known structures in normal selection mode.

#### Scenario: Before founding
- **WHEN** Runa taps the visible mill, trading post, inn, discovered cabin, ruins or her own completed stop
- **THEN** she sees the appropriate place or visit choices without travelling, spending supplies or committing to a task

#### Scenario: Village and resident views
- **WHEN** the player selects a visible village building or worksite from any bearing
- **THEN** its inspector opens even on a roof away from the door
- **AND** independent buildings keep their owners and respect the current role

#### Scenario: Deliberate targeting
- **WHEN** the player aims at open ground, a resident or a resource or previews a building
- **THEN** the matching interaction remains available and hidden buildings are not revealed by tapping

### Requirement: The miller's home
The journey SHALL leave a larger gap between arrival and Nils's small home on the bank.

#### Scenario: Repair and return
- **WHEN** Runa visits Nils before and after repair
- **THEN** the same closed cottage stands farther from arrival with a reachable door and a wheel that appears on repair
- **AND** founding and restoring keep the mill, hub and story consistent without reserving them in ordinary valleys
