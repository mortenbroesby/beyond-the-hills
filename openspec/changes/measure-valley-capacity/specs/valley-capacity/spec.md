## ADDED Requirements

### Requirement: Checkpoint capacity and isolation
The Editor probe SHALL measure both real checkpoint slots and preserve existing saves.

#### Scenario: Travelling in each valley
- **WHEN** the probe writes two fresh checkpoints and later two after exploring and paving in each starting valley
- **THEN** it reports the combined UTF-8 payload for each pair and verifies restored map, discovery and pavement

#### Scenario: Invalid checkpoints
- **WHEN** only a foreign build exists or the newest of two same-build saves is malformed
- **THEN** loading rejects the foreign save and recovers the older valid save in the second case
- **AND** test keys are removed and the original prefix restored on exit including failure

### Requirement: Comparable routing workload
The probe SHALL separate route measurements from startup and storage.

#### Scenario: Warm repeated queries
- **WHEN** the same short and distant trips are repeated on each map after warmup
- **THEN** it reports trip cost, sample count, elapsed time and managed allocation and fails if a trip is unreachable or cost changes
