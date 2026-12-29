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

#### Scenario: A shared order
- **WHEN** Runa explicitly deposits two pack ore within reach
- **THEN** the shared input stores it for the smith
- **AND** one iron becomes available to Runa or a returning worker after a staffed smelt

#### Scenario: Safe collection
- **WHEN** Runa walks past, lacks pack space, suspends work or restores the same build
- **THEN** uncollected materials remain accounted for and a failed pickup consumes nothing
- **WHEN** she takes the bar and gives it at the hall
- **THEN** the village receives it once without also crediting a worker

#### Scenario: Villagers queue ore
- **WHEN** a village queues multiple smelts
- **THEN** villagers bring missing ore from available hall stock to the input chest and process the batches in turn
- **AND** iron left in the output chest returns to the hall without player intervention

#### Scenario: Read the two stores
- **WHEN** Runa stands between the open ore bin and the finished goods chest
- **THEN** both stay visible and the lid opens only for waiting iron
- **AND** recovered bars can be given at the hall without being stranded in shared storage
- **AND** demolition leaves stored materials recoverable
