## ADDED Requirements

### Requirement: Preserve autonomous project and crew decisions
The simulation SHALL retain the existing order of projects, material reservations and builder assignments without using live stock queries inside hypothetical search steps.

#### Scenario: Choose a supplier
- **WHEN** a project needs timber or stone and a supplier is missing or delayed
- **THEN** the mayor selects the same feasible first project with the same readiness and explanation
- **AND** reviewing possible orders neither consumes stock nor changes the next seeded tie

#### Scenario: Competing work
- **WHEN** directed projects compete for a limited crew
- **THEN** higher ranks run first and ties retain site order
- **AND** a blocked site allows lower projects to proceed without moving active builders
