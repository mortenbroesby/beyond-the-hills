## ADDED Requirements

### Requirement: Stable deterministic household allocation

Housing rules SHALL preserve claims and distribute unclaimed beds in existing order independently of daily scheduling.

#### Scenario: Rehouse a mixed roster
- **WHEN** vacancies and unhoused people coexist
- **THEN** existing occupants stay put and each available bed goes to the first unplaced child then the first unplaced non-adventurer adult in roster order
- **AND** repeating allocation leaves the same claims and lookup results

#### Scenario: Validate a saved village
- **WHEN** the game checks its saved housing and meal state
- **THEN** duplicate claims, unknown occupants, invalid meals, overcapacity and avoidable vacancies remain invalid
- **AND** having fewer beds than villagers is valid when all beds are claimed
