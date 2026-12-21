## ADDED Requirements
### Requirement: Reproducible crowded simulation comparison
The headless suite SHALL exercise the playable 32-resident settlement and report its cost and deterministic outcome.
#### Scenario: Compare a refactor
- **WHEN** a developer replays the same seeded day before and after a loop optimization
- **THEN** the report shows timing and allocations separately and equivalent simulation state at every sampled boundary
#### Scenario: Other villages
- **WHEN** a normal valley uses the optimized loop
- **THEN** work order, supply, movement and household behavior stay unchanged
