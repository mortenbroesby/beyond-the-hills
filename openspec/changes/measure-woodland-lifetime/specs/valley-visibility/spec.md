## ADDED Requirements

### Requirement: Woodland lifetime measurement
The profiling player SHALL distinguish synchronous eviction from population on repeat visits.

#### Scenario: Leave and return
- **WHEN** a fixed settlement leaves the window and returns repeatedly
- **THEN** the report separates removal and return work and includes object counts and memory observations

### Requirement: Bounded decoration reuse
Any reused decoration SHALL preserve its seeded appearance and current coverage without unbounded retention.

#### Scenario: Revisit explored ground
- **WHEN** a window leaves and returns
- **THEN** inactive objects are hidden and bounded, and returned scenery has the original positions, ownership and current visibility

#### Scenario: Replace the world
- **WHEN** play restarts or restores
- **THEN** no previous world supplies decorations to the new one
