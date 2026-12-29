## ADDED Requirements

### Requirement: Preserve ordered simulation time and supper receipts

An advance SHALL run fixed steps in the established phase order and publish one set of changes for the batch.

#### Scenario: Pause and resume
- **WHEN** a fraction of a tick is followed by a pause and enough time to finish one tick
- **THEN** the pause advances no work and the completed tick runs once

#### Scenario: Cross a day boundary
- **WHEN** one accelerated advance spans supper and dawn
- **THEN** the same village state and supper ledger result as individual ticks, with notifications determined by the original batch endpoints

#### Scenario: Share a scarce supper
- **WHEN** a limited meal is served to a mixed roster
- **THEN** children have priority followed by the hungriest adults, hunger matches each actual plate, Runa remains outside the meal and only the planned resources leave storage
