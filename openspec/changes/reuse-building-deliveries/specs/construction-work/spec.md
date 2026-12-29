## ADDED Requirements

### Requirement: Incremental material display
An unchanged construction site SHALL reflect delivered materials without replacing its structural view or triggering a woodland rescan solely for stock changes.

#### Scenario: Another load arrives
- **WHEN** boards or stones change at an unchanged foundation
- **THEN** the same building root shows the current stock at its original positions without a delivery-only grove scan

#### Scenario: A site changes
- **WHEN** construction advances, clears, completes or a different site takes its place
- **THEN** the scene shows the correct structure, remaining materials and assembly motion without stale stock references
