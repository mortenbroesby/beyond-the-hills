## ADDED Requirements

### Requirement: Unattended village evidence
The development benchmark SHALL measure ordinary founded River Meadow starts without player assistance.

#### Scenario: Two hours without orders
- **WHEN** the developer runs the benchmark
- **THEN** each supported difficulty and seed reports milestones through minute 120 including food, work, growth, Runa and operational warnings
- **AND** measurements distinguish observed failures from possible causes

#### Scenario: Watching a village
- **WHEN** the developer runs the growth capture
- **THEN** the same village is visible from its opening through one simulated hour without manual orders

#### Scenario: Return to the community
- **WHEN** Runa delegates and returns to a growing village
- **THEN** the mayor keeps working independently and the player can resume control without losing progress
