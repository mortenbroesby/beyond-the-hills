## ADDED Requirements

### Requirement: Research catalog trial
The trial SHALL reject invalid study definitions and compare the candidate against the existing simulation without changing player builds.

#### Scenario: Invalid dependency
- **WHEN** a study is missing, unknown or part of a prerequisite cycle
- **THEN** generation fails before compilation

#### Scenario: Existing balance
- **WHEN** both simulations evaluate the same progress and discovery states
- **THEN** costs, prerequisites, remaining work, available and queued studies, river guidance and building unlocks match

#### Scenario: Changed balance
- **WHEN** a valid trial cost differs from the original
- **THEN** the comparison reports a mismatch
