## ADDED Requirements

### Requirement: Advance exactly one worker state per simulation step

The worker loop SHALL retain the task, load, movement and timing effects of one original step for every supported job.

#### Scenario: Arrive and start work
- **WHEN** a worker reaches a construction or production site
- **THEN** the input is delivered once, the correct timer starts and processing waits until the next tick

#### Scenario: Carry goods back
- **WHEN** a worker reaches a valid delivery point
- **THEN** the destination receives the load once and only freshly harvested goods return their seed
- **AND** a blocked plank carrier retains the load and trip until there is capacity

#### Scenario: Change drive while processing
- **WHEN** motor supply changes during a batch
- **THEN** the stored fractional progress and frozen speed ratio are preserved and completion consumes inputs once

#### Scenario: Advance a mixed settlement
- **WHEN** the same settlements run with Runa occupied or released through a workday or winter
- **THEN** daily worker samples, checkpoint states, food, production and construction agree with the baseline
