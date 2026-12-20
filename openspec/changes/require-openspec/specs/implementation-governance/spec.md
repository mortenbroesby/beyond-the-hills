## ADDED Requirements

### Requirement: Implementation coverage

Every implementation SHALL have a proposal, design, testable requirement and ordered tasks before coding. Review SHALL match the change to the work.

#### Scenario: Missing change

- **WHEN** a branch changes implementation without updating its OpenSpec change
- **THEN** the coverage check fails

#### Scenario: Documented work

- **WHEN** a branch updates tasks for a complete change and passes strict validation
- **THEN** the coverage check accepts the work

#### Scenario: Documentation only

- **WHEN** only explanatory Markdown changes
- **THEN** no implementation proposal is required

#### Scenario: Release eligibility

- **WHEN** an implementation has only a whitespace change to existing tasks or lacks coverage
- **THEN** the release queue SHALL fail even if simulation checks pass
