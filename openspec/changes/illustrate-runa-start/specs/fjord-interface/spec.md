## ADDED Requirements

### Requirement: Painted solo start
The start menu SHALL identify Runa using her story illustration.

#### Scenario: Choosing a start
- **WHEN** the player chooses either landscape
- **THEN** Start as Runa shows her illustrated face beside the unchanged description
- **AND** the two start rows remain separately tappable up to their shared divider

#### Scenario: Choosing a village
- **WHEN** the player sees Start with a village
- **THEN** the row shows an isometric timber longhouse, family cottage and turf cottage in the existing brass circle
- **AND** the row label, divider and village start behaviour stay unchanged

#### Scenario: Solo start first
- **WHEN** a player opens Choose your start in either landscape
- **THEN** the top row shows Start as Runa and starts the solo journey
- **AND** the bottom row shows Start with a village and opens the village planner
