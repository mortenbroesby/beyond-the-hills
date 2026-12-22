## ADDED Requirements

### Requirement: Follow one numbered workplace
A village SHALL keep each placed site's number for its lifetime and display the same reference across supply reports and site controls.

#### Scenario: Several bakeries
- **WHEN** a player moves between bakeries and opens orders
- **THEN** the selected site's number matches the chain, inspector and building list and its ordinal among bakeries stays separate
#### Scenario: Remove an earlier building
- **WHEN** an earlier site disappears and the valley is restored
- **THEN** the remaining sites keep their numbers, selection reaches the same workplace and new plans do not reuse retired numbers
#### Scenario: Invalid references
- **WHEN** a checkpoint has duplicate site numbers or the counter trails a site
- **THEN** reject it without changing the running valley
