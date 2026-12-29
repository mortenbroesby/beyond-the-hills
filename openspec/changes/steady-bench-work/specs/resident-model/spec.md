## ADDED Requirements

### Requirement: Bench work follows the tool
Builders SHALL brace the workpiece and use distinct hammer and saw strokes without changing labour or materials.

#### Scenario: Set a peg
- **WHEN** a builder strikes a peg at ordinary speed
- **THEN** the hammer face seats visibly before the rebound and the off hand stays clear

#### Scenario: Saw a board
- **WHEN** a builder pushes and returns the saw
- **THEN** the teeth track the same cut with the handle clear of the board and a steady stance

#### Scenario: Pause the work
- **WHEN** work pauses or motion is reduced
- **THEN** the pose holds or rests on the workpiece without losing the underlying stroke phase

#### Scenario: Worker replay reaches the roof
- **WHEN** the worker replay passes frame 349
- **THEN** it continues through construction without running road input from the full journey
- **AND** the full journey still rejects a second route to the workshop

#### Scenario: Carry a log to work
- **WHEN** a resident walks with a solid log at any of the eight sampled bearings
- **THEN** both palms follow the rotating supports on the visible load

#### Scenario: Reach the workshop fixture from setup
- **WHEN** the full replay backs out of setup
- **THEN** it checks landscape selection and then the title before starting the Easy village
