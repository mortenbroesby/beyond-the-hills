## ADDED Requirements
### Requirement: Compact farm
The village SHALL build a rotating 3×2 red timber barn with broad doors, a steep roof and hayloft.
#### Scenario: Confirm a site
- **WHEN** a player orders the barn
- **THEN** no extra land is automatically reserved and the door remains accessible

### Requirement: Choose crops and paint farmland
A player SHALL choose wheat or barley at the farm before painting individual squares.
#### Scenario: Irregular field
- **WHEN** the player paints an L and confirms
- **THEN** only painted squares are reserved and later fenced as they are tilled, retain their planting choices on restore, and leave the missing corner free
#### Scenario: Conflict
- **WHEN** another use blocks a proposed square
- **THEN** confirmation rejects the conflicting plan without spending seeds

### Requirement: Neighbours help
Active nearby farmhouses SHALL be able to lend available workers for painted crops.
#### Scenario: Shared harvest
- **WHEN** the assigned harvester is busy and a nearby farm can supply labour
- **THEN** a helper can harvest and physically deliver the grain once without changing appointments

### Requirement: Designation precedes field work
A new farmhouse SHALL begin with no starter crops and show its twelve-tile reach while painting, with no separate plot quota.
#### Scenario: Large meadow
- **WHEN** more than eight suitable squares are confirmed
- **THEN** grass and markers remain until workers till the individual squares, and unreachable or out-of-range land remains excluded
#### Scenario: Field labour
- **WHEN** two workers prepare different plots
- **THEN** each becomes furrowed and fenced through work without spending seed, only planting spends seed, and harvest leaves prepared soil ready to replant
#### Scenario: Crew and recovery
- **WHEN** the player changes the two-worker default or resumes interrupted jobs
- **THEN** new work respects staffing, prepared soil persists and no plot, harvest or seed is duplicated
#### Scenario: Circular boundary
- **WHEN** painting around a rotated door or checking a neighbouring crew
- **THEN** a square eight tiles along both axes is within reach, nine along both is outside, and exactly twelve straight is included
- **AND** the guide shows a circular boundary in world space with grid cells selected by their centres
