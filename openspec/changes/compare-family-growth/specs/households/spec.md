## ADDED Requirements

### Requirement: Compare playable household paths
The simulation checks SHALL compare ordinary growth through invitations, families and a combination without injected stocks, people, beds or studies.

#### Scenario: An invited adult shares a village with children
- **WHEN** a growing village adds bunks and holds the guest until a birth
- **THEN** record both routes to a new worker, keep the visitor separate until invited and verify a child grows only after enough fed nights at home

#### Scenario: Reserve a visitor place
- **WHEN** an eligible village waits through several dawns without accepting its guest
- **THEN** verify household growth respects the reserved bed, compare missed meals against an invitations-only control and verify deterministic recovery across dawn

#### Scenario: Know when help will arrive
- **WHEN** a player opens Families with children at home
- **THEN** show the next child's name, progress or missing meal and whether that child can work at dawn, in both Village and Runa views

#### Scenario: No bed
- **WHEN** no child has a place to sleep
- **THEN** show a bed warning instead of promising a new adult
