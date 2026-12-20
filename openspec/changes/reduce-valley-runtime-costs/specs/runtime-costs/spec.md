## ADDED Requirements

### Requirement: Equivalent terrain sampling
The player SHALL retain identical world-space positions, habitat colors and river and coast coordinates.

#### Scenario: Cross a boundary
- **WHEN** a player moves horizontally, vertically, diagonally, reverses direction or jumps beyond the retained window
- **THEN** all mesh samples agree with direct evaluation and the same normals, visibility and four camera bearings remain available

### Requirement: Independent validated saves
The player SHALL retain an independent current-build checkpoint after a successful write.

#### Scenario: Restore after mutation
- **WHEN** a player saves and continues working
- **THEN** the returned checkpoint stays unchanged and can restore the saved state without reparsing immediately after the write

#### Scenario: Damaged slot
- **WHEN** an active slot becomes unreadable or belongs to a different build
- **THEN** only a valid same-build alternate is usable and a failed replacement preserves the previous checkpoint

### Requirement: Current HUD with bounded reuse
The HUD SHALL display current state while avoiding repeated preparation of unchanged content.

#### Scenario: Time and layout change
- **WHEN** the day, phase, speed, selected resident, inventory or layout changes
- **THEN** affected labels update on the next draw and normal controls and notices still work

### Requirement: Comparable evidence
The change SHALL use reproducible player checks.

#### Scenario: Compare a busy valley
- **WHEN** the optimization is evaluated
- **THEN** report before and after crossing and save times and HUD allocations on a matched native workload, check Web behavior and disclose contention or regressions
