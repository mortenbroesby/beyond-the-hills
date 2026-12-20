## ADDED Requirements

### Requirement: Deterministic frontier
Route search SHALL preserve exact baseline costs and ordered paths across reused searches.

#### Scenario: Mixed journeys
- **WHEN** distant, short, tied, blocked and strolling trips run in sequence
- **THEN** each cost and ordered path matches the original search, including empty paths on failure

#### Scenario: Changed connections
- **WHEN** a crossing becomes available or a proposed road is previewed then paved
- **THEN** the next route respects the current connections and committed travel time matches the preview
- **AND** a preview alone leaves live routes unchanged

### Requirement: Evidence before adoption
A frontier replacement SHALL meet the thresholds in the design.

#### Scenario: Repeated matched workloads
- **WHEN** warmed local and distant trips are measured on all three valleys
- **THEN** record timing, managed allocations and parity for each candidate and retain the original if no compatible candidate qualifies
