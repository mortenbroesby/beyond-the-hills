## ADDED Requirements

### Requirement: Price a visit without repeating the walk home

A visit decision SHALL price each considered gate's return at most once while preserving the original choice.

#### Scenario: Supper limits a visit
- **WHEN** a full rest cannot fit but a short rest and the actual return fit before supper
- **THEN** the resident can take the short rest
- **AND** an unreachable or late return disqualifies the visit

#### Scenario: Several neighbours want the same gate
- **WHEN** destinations tie or a companion has already claimed a gate
- **THEN** the planner retains stable travel, preference and site ordering and the existing shared destination rules
- **AND** later decisions use current occupancy and terrain
