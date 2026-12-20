## ADDED Requirements

### Requirement: Shared valley definitions
The game SHALL build geography and starting conditions from the same immutable definitions for simulation, preview and play.

#### Scenario: Existing maps
- **WHEN** River Meadow, Pine Steps or Stone Crown is loaded
- **THEN** every cell retains its height, river position, width and shoreline and starting stock is unchanged

#### Scenario: New preset
- **WHEN** a valid coastal plain is added and the catalog regenerated
- **THEN** both roles can start there without map-specific gameplay logic and the hall, crossing, fishing, landmarks and bread economy work

#### Scenario: Invalid catalog
- **WHEN** identifiers repeat, geography parameters are invalid or generated output is stale
- **THEN** authoring checks fail with a diagnostic

### Requirement: Browse and restore
Players SHALL be able to browse all entries and return to their chosen valley.

#### Scenario: Additional page
- **WHEN** the player advances past the original three, selects a valley and returns from roles
- **THEN** the selected page remains available and browsing has not overwritten a checkpoint

#### Scenario: Restore
- **WHEN** a same-build checkpoint is loaded
- **THEN** geography and remaining supplies are preserved without repeating bonuses
- **AND** invalid identifiers and foreign builds are rejected
