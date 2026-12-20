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
