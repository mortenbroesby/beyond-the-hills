## ADDED Requirements

### Requirement: Directed study
The village SHALL reserve one available villager for a selected study, retain progress on pause and release the worker on completion.

#### Scenario: Study and resume
- **WHEN** the player starts Workshop practice, pauses and restores a same-build checkpoint
- **THEN** completed work remains and only staffed simulation time advances it

#### Scenario: Follow a branch
- **WHEN** Workshop practice finishes
- **THEN** the village can study either Improved milling or Efficient sawing and each completed branch increases its own workshop output

### Requirement: Illustrated knowledge map
Village More SHALL show a knowledge entry with an illustrated map and readable study controls.

#### Scenario: Inspect before committing
- **WHEN** a player inspects a locked branch in portrait or landscape
- **THEN** the panel explains its benefit and prerequisite without assigning a worker

### Requirement: Occupied research site
Study SHALL require a completed operational House of Learning and an assigned villager present there.

#### Scenario: Construct and occupy
- **WHEN** the school is absent, under construction, suspended or the scholar is on the way
- **THEN** no research accrues and the player can see the missing condition

#### Scenario: Close or remove
- **WHEN** an occupied school is paused or demolished
- **THEN** the scholar leaves and progress is retained until an operational school is staffed again

### Requirement: Research opens new buildings
Build and simulation orders SHALL require Workshop practice for the fisher hut and Efficient sawing for the warehouse.

#### Scenario: Reach a locked project
- **WHEN** a player selects a locked project
- **THEN** its required study is shown and placement is blocked until learned

#### Scenario: Opening economy
- **WHEN** a fresh settlement completes the hall
- **THEN** the school and basic supply buildings can be ordered without research
