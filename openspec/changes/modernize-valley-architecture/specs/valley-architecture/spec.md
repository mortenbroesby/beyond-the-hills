## ADDED Requirements

### Requirement: Explicit frame outcomes
The simulation SHALL report transient outcomes independently of Unity. The game SHALL preserve notice priority, controls and presentation.

#### Scenario: Advance and pause
- **WHEN** a study, meal or recipe unlock occurs during an advance
- **THEN** the relevant transition is reported once, and pausing or restoring does not replay it

#### Scenario: Time and presentation
- **WHEN** a frame consumes steering or crosses a save deadline
- **THEN** input is consumed once, saving follows valley time, and camera and room updates preserve their respective time scales

### Requirement: Modular player verification
The packaged proof SHALL separate named scenarios and retain the complete player journey.

#### Scenario: Full run
- **WHEN** the ordinary proof runs at desktop and portrait sizes
- **THEN** the same checks, captures, jumps and failure conditions run through the final success marker

### Requirement: Independent simulation policies
Clock and worker decisions SHALL be testable outside Unity without changing settlement state ordering.

#### Scenario: Matched play
- **WHEN** the same settlement traces run before and after extraction
- **THEN** serialized results match across maps, difficulties, pauses and restores, including assignment ties

### Requirement: Evidence before adopting tools
Each later trial SHALL preserve the current player baseline until its decision is recorded.

#### Scenario: Candidate comparison
- **WHEN** an interface, input, localization, content or rendering trial is proposed for adoption
- **THEN** compare an equivalent player or author task, record platform and dependency constraints and retain an explicit rollback path

### Requirement: Focused proof runs
Mac proof mode SHALL allow isolated checks without certifying a partial journey as complete.

#### Scenario: Focused selection
- **WHEN** a supported scenario is selected in proof mode
- **THEN** it starts from its own setup and reports a distinct scenario result without the full pass marker

#### Scenario: Unknown scenario
- **WHEN** an unsupported scenario is requested in proof mode
- **THEN** the player exits with a failure and no pass marker
