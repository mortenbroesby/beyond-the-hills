# site-work Specification

## Purpose
Assign workers and lend hammers in a predictable order. When work stops, recall the affected workers and account for each load of cargo exactly once.

## Requirements

### Requirement: Deterministic work assignment
The simulation SHALL preserve the existing eligibility, ordering and load of work at a site.

#### Scenario: Competing work
- **WHEN** a demolition and a chest order can both start
- **THEN** demolition claims the first eligible unappointed worker and fitting uses a remaining eligible worker
- **AND** only the appropriate job borrows a hammer and only the chest takes a plank

#### Scenario: No spare worker
- **WHEN** every eligible worker is busy
- **THEN** work waits without taking a plank or hammer

### Requirement: End work without losing cargo
The settlement SHALL recall related workers and preserve the identities of unrelated jobs.

#### Scenario: Suspension
- **WHEN** a building with workers and pickups is suspended
- **THEN** associated workers return with their loads and unrelated site indices do not change

#### Scenario: Removal
- **WHEN** the same building is removed
- **THEN** workers return their loads exactly once and later destinations shift by one to retain the original building
