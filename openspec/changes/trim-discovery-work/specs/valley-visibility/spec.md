## ADDED Requirements

### Requirement: Equivalent fog
The game SHALL keep the full visibility texture identical to the existing signed distance calculation.

#### Scenario: Move or reveal
- **WHEN** a window shifts in any direction, returns, jumps to unknown ground or receives new exploration
- **THEN** every pixel including the padded border agrees with a full scan and a camera move alone never reveals land

### Requirement: Stable woodland
Each visible explored tile SHALL be populated once while resident in the window.

#### Scenario: Cross and restore
- **WHEN** a camera crosses boundaries, leaves and returns or a distant checkpoint is restored
- **THEN** planted tiles match the explored ground inside the mesh, old decorations leave the window and returning ground keeps its seeded appearance

### Requirement: Measured work
Profiling builds SHALL separate woodland from the rest of visibility processing.

#### Scenario: Compare travel
- **WHEN** a profile completes both return trips
- **THEN** it reports woodland, remaining discovery, total discovery and whole-frame times for all 20 crossings without instrumenting the simulation
