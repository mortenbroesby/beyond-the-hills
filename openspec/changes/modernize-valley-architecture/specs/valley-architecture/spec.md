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

### Requirement: Retained HUD and explicit player commands
The player SHALL keep stable HUD controls and apply map commands separately from their presentation.

#### Scenario: An isolated stock change
- **WHEN** a single counter changes without a layout or mode change
- **THEN** its value updates while the toolbar and unrelated labels keep their identities

#### Scenario: A single input
- **WHEN** a player uses a toolbar command or matching shortcut, or clicks a common inspector action
- **THEN** the command runs once before simulation and a stale target cannot affect its replacement

#### Scenario: Paused or obscured player
- **WHEN** the player pauses, resizes, changes roles or opens a modal
- **THEN** hidden controls do not intercept input and simulation and presentation follow their existing clocks

### Requirement: Independent settlement decisions
Settlement decisions SHALL be testable with plain C# without changing recorded behavior.

#### Scenario: Replay after separation
- **WHEN** the same seeded settlement is advanced through production, deliveries, worker decisions, meals and research
- **THEN** step order and recorded outcomes are identical and policy boundary cases pass independently
