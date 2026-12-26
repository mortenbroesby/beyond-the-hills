## ADDED Requirements

### Requirement: Responsive personal running
Runa SHALL run 10% faster outdoors and stay framed after steering.

#### Scenario: Release
- **WHEN** the player releases the stick on open ground
- **THEN** Runa stops without a trailing glide and the camera finishes following her
- **AND** deliberate panning remains possible

#### Scenario: Pace
- **WHEN** Runa runs at full input or follows a flat route
- **THEN** she covers 1.1 tiles in five ticks at full input and routes use the increased pace rounded to simulation ticks
- **AND** a run has a distinct stride while precision walking and villager pace are preserved

#### Scenario: Energy
- **WHEN** guiding Runa before or after founding
- **THEN** a horizontal upper-left gauge shows energy from left to right with a level word and access to care
- **AND** health remains available in danger without obscuring steering
