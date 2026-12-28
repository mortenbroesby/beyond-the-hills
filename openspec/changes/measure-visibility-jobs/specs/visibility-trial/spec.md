## ADDED Requirements

### Requirement: Matched visibility measurements
The experiment SHALL keep production dependencies unchanged and compare identical visibility inputs.

#### Scenario: Crossing a window
- **WHEN** a trial executes a visibility scan
- **THEN** every signed cell and explored rectangle must match the current implementation before accepting timings

#### Scenario: Compare players
- **WHEN** interpreting results
- **THEN** distinguish packaged frame tails, memory, build size and simulation replay from isolated timings and identify unsupported variants
