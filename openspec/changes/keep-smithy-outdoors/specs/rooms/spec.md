## ADDED Requirements

### Requirement: Outdoor blacksmith
A completed blacksmith SHALL operate entirely on the village map.

#### Scenario: Approach the smithy
- **WHEN** Runa walks to the smithy or the village selects it
- **THEN** neither Enter nor Inside opens a room and no furniture order is possible
- **AND** other nearby rooms remain available

#### Scenario: Make iron
- **WHEN** the village orders iron or changes the drive
- **THEN** the existing work and power controls remain usable outside and the assigned smith is visible at the anvil

### Requirement: Forge chests
The outdoor blacksmith SHALL provide distinct input and output chests usable by Runa from the yard.

#### Scenario: An order for Runa
- **WHEN** Runa explicitly submits two pack ore within reach with charcoal available
- **THEN** the input reserves that ore and one charcoal for an actual smith
- **AND** one iron waits in the output for Runa after the work completes

#### Scenario: Safe collection
- **WHEN** Runa walks past, lacks pack space, suspends work or restores the same build
- **THEN** uncollected materials remain accounted for and a failed pickup consumes nothing
- **WHEN** she takes the bar and gives it at the hall
- **THEN** the village receives it once and ordinary village orders continue to return directly
