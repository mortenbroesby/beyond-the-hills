## ADDED Requirements

### Requirement: Reuse validation of unchanged checkpoints
The store SHALL avoid rebuilding an unchanged last published checkpoint during a subsequent write while preserving independent recovery.

#### Scenario: Repeat write
- **WHEN** the same key, marker and exact payload still match the previous successful publication
- **THEN** the next write rotates without decoding the previous Town and returns an independently validated replacement

#### Scenario: External change
- **WHEN** the active payload or marker changes between saves
- **THEN** the store inspects the actual slots, preserves the readable backup and sequences the next save from the recovered checkpoint

#### Scenario: Measured work
- **WHEN** the packaged trial alternates switched and repeated namespaces
- **THEN** both runs report matched successful save timings and Mac reports frame allocations when available
