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

### Requirement: Reproducible village experiments
The toolkit SHALL run the existing game simulation without Unity and produce comparable data from explicit inputs.

#### Scenario: Through the first winter
- **WHEN** a seeded run completes day 56
- **THEN** the report includes fourteen winter days, actual diners, shortfalls, departures, bakery activity and closing population without treating the population floor as success

#### Scenario: Compare a balancing intervention
- **WHEN** two variants cover identical map, difficulty, seed and day combinations
- **THEN** report paired outcome differences and expose changed inputs, rejecting missing or duplicate matches

#### Scenario: Repeat an investigation
- **WHEN** recorded inputs and observations are replayed
- **THEN** the same source reproduces the evidence or reports the first mismatch and fails

#### Scenario: Reject invalid inputs
- **WHEN** a scenario is malformed, out of bounds or cannot be applied
- **THEN** stop with an error without publishing a successful report

#### Scenario: Trial a faster bakery
- **WHEN** a scenario changes a recipe duration
- **THEN** validate it with the production catalog generator and run against an isolated copy without changing normal runs or tracked files

#### Scenario: Short first day
- **WHEN** a Village experiment starts at 09:00
- **THEN** sample only the remaining eighteen game hours, record the first supper once and use full days from day two

#### Scenario: Bread misses the serving deadline
- **WHEN** a bakery makes bread after supper
- **THEN** the report distinguishes production and public stock one tick before serving from the completed day totals

### Requirement: Deterministic pickup choice
The simulation SHALL choose a food carrier before assigning the existing physical trip and preserve player direction, rest, named appointments, reachability and unique reservations.

#### Scenario: An idle helper at the gate
- **WHEN** a reachable batch awaits general collection and a later eligible helper is already at its gate
- **THEN** the first eligible helper at that gate takes the only pickup ahead of an off-site helper
- **AND** the batch stays at the source until pickup and reaches the chosen receiver once

#### Scenario: Preferred staff and unavailable helpers
- **WHEN** a post carrier, producer or named worker has precedence
- **THEN** proximity does not override that order or a busy named appointment
- **AND** a resting or directly controlled resident cannot be taken as a general helper

#### Scenario: Waiting for staff
- **WHEN** no carrier is eligible and public storage has room
- **THEN** the source waits without claiming a receiver or stock
- **AND** the next decision sees current staff, reservations and haul priority
