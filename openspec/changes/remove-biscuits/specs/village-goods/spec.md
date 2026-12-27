## ADDED Requirements

### Requirement: Bread-only bakery
The bakery SHALL accept flour and produce bread with no secondary recipe or unlock.

#### Scenario: Surplus
- **WHEN** four loaves are stored
- **THEN** the bakery still takes only flour and no new control or unlock appears

#### Scenario: Provisioned trip
- **WHEN** an eligible scout departs for Iron tor
- **THEN** the scout takes one loaf and returns it on recall before reaching the site

#### Scenario: Civic opening
- **WHEN** the final hall stage has its materials, season and supper prerequisites
- **THEN** opening requires no additional food and keeps the stored suppers
