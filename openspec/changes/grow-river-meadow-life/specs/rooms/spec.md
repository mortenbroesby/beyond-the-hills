## ADDED Requirements

### Requirement: Initialise the cutaway safely
The world SHALL initialise its door transition rendering state after Unity has constructed the component.

#### Scenario: Measure Building rush
- **WHEN** the development performance player starts Building rush with a fixed camera
- **THEN** the world opens without a constructor exception and completes the requested sample with 32 residents

#### Scenario: Walk through the hall and mill
- **WHEN** Runa enters and exits after world initialisation
- **THEN** the threshold still opens and closes with the step and honours reduced motion

#### Scenario: Return to the doorway proof after measuring
- **WHEN** a Mac Proof build follows the Mac Performance run in the same project
- **THEN** Unity does not serialize the proof-only voice count and both the threshold and sound checks remain runnable
