## ADDED Requirements

### Requirement: Only modeled interiors open
The game SHALL keep the valley visible for building services unless the player visits the modeled hall or windmill.

#### Scenario: Outside services
- **WHEN** a resident at an unconverted building or a village manager selects its services
- **THEN** the world camera remains active and no generic room, movement controls or floor picking appear
- **AND** closing the controls restores the map without automatic resource use

#### Scenario: Furniture
- **WHEN** the player chooses a floor and a bed or chest
- **THEN** valid existing pieces remain usable and changes retain the same inventory, ownership, housing and payment checks
- **AND** new pieces use validated free spaces and village orders still require actual delivery

#### Scenario: Other destinations
- **WHEN** the player accesses supplies, the personal cabin, the discovery cabin, the tavern or the trading post
- **THEN** existing actions stay available from outside with their original prerequisites
- **AND** stock changes only on a confirmed valid transfer

#### Scenario: Converted buildings
- **WHEN** a visitor approaches the hall or windmill
- **THEN** entry, walking through the doorway, rotating and leaving remain available
