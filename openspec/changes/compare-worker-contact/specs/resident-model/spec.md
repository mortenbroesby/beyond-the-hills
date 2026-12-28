## ADDED Requirements

### Requirement: Observable worker contact comparison

The proof SHALL compare rendered contact on the same fitted worker and job without affecting simulation outcomes.

#### Scenario: Pickup through delivery

- **WHEN** the worker collects timber, turns, walks and delivers it
- **THEN** each take records both hands relative to the load, head direction and planted feet at matching phases and the same inventory transfer and timing

#### Scenario: Interrupted work

- **WHEN** the worker loses the target, changes assignment or completes delivery
- **THEN** the candidate drops the former destination as a gaze target and releases grip only when custody ends

#### Scenario: Returning timber after cancellation

- **WHEN** Town.Cancel recalls a worker who still carries a plank
- **THEN** both hands continue supporting the plank back to storage and release on deposit with exactly one return

#### Scenario: Work and camera

- **WHEN** a builder winds up, strikes and recovers at each bearing and both zoom levels
- **THEN** the comparison shows palm contact, tool scale, impact and stance and verifies pause and reduced motion

#### Scenario: Different bodies

- **WHEN** the comparison extends to another fitted body and Runa
- **THEN** it records the second worker's reach and checks Runa's free hand, tool and cape on her own pose path
