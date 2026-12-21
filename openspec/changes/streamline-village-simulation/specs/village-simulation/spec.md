## ADDED Requirements

### Requirement: Food delivery ownership
The simulation SHALL transfer a load at most once and keep its location recoverable when a worker changes task.

#### Scenario: An interrupted delivery
- **WHEN** a receiver is suspended before pickup or after loading
- **THEN** the unloaded unit stays at the source or the loaded unit returns with the worker, and the receiver is released

#### Scenario: Completed delivery
- **WHEN** a porter reaches a valid receiver
- **THEN** one unit transfers, a carried grain seed is credited once and the worker returns empty

#### Scenario: Restore and replay
- **WHEN** a pickup or loaded trip is restored within the same build
- **THEN** the same actions preserve the same claims and outcomes and the existing settlement trace remains byte-identical

### Requirement: Reproducible simulation properties
The independent .NET checks SHALL generate bounded cases and make a failure reproducible without a Unity installation.

#### Scenario: Broken invariant
- **WHEN** an operation sequence violates a property
- **THEN** the runner fails with the property name, seed and a reduced example where shrinking is possible

#### Scenario: Ordinary verification
- **WHEN** pull request checks run
- **THEN** generated properties run alongside the original simulation checks without a player dependency
