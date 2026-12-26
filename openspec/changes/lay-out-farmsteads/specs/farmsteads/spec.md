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
- **THEN** only painted squares are reserved and fenced, retain their planting choices on restore, and leave the missing corner free
#### Scenario: Conflict
- **WHEN** another use blocks a proposed square
- **THEN** confirmation rejects the conflicting plan without spending seeds

### Requirement: Neighbours help
Active nearby farmhouses SHALL be able to lend available workers for painted crops.
#### Scenario: Shared harvest
- **WHEN** the assigned harvester is busy and a nearby farm can supply labour
- **THEN** a helper can harvest and physically deliver the grain once without changing appointments
