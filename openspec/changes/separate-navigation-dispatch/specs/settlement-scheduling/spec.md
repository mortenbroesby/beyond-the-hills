## ADDED Requirements

### Requirement: Deterministic navigation
The search service SHALL preserve every step, cost and unreachable result without carrying map state between requests.

#### Scenario: Mixed searches
- **WHEN** a caller alternates maps, blocked and open paths, road previews or newly connected bridges
- **THEN** the selected steps and costs match the original search including ties

### Requirement: Deterministic dispatch
The scheduler SHALL preserve worker order, construction limits and reserved haulers.

#### Scenario: Competing work
- **WHEN** multiple workers qualify or a reserved crew and staged construction compete
- **THEN** the original skill and tie rules apply and the assigned crew stays within its limit

#### Scenario: Replay under load
- **WHEN** a busy settlement runs, pauses and resumes from a same-build checkpoint
- **THEN** work and settlement state agree with uninterrupted play and the baseline trace

### Requirement: Repeatable comparison
A developer SHALL be able to repeat the navigation and dispatch workload without profiling the ordinary player.

#### Scenario: Compare implementations
- **WHEN** the developer runs the warmed workload
- **THEN** route correctness, workload size, timing and allocation evidence support the queue decision
