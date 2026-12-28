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

#### Scenario: Worker journey crosses frame 349

- **WHEN** a standalone worker scenario runs past the full journey's road branch
- **THEN** it continues the job without entering road mode or closing a panel and the full journey still rejects a second workshop road

#### Scenario: Whole construction movement

- **WHEN** a worker changes from delivery to hammer, saw and hammer again
- **THEN** the proof compares whole-body anticipation, stance, bracing hand, working-end path and recovery against the original at the same stage and tick
- **AND** the tools remain at their original scale and the work completes at the same time and cost

#### Scenario: Matched player costs

- **WHEN** a dedicated measurement copy runs the same rendering and job workload on Mac and Web with original poses, fitted corrections and Animation Rigging
- **THEN** the report distinguishes one worker, busy village and controlled simultaneous posing, records solver activity, setup, allocations where supported, median and p95 frame and pose time, and keeps screenshots and per-frame logging outside timed intervals
- **AND** ordinary player builds and the default performance journey retain their original dependencies and entry points
