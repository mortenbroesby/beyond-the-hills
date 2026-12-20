## ADDED Requirements
### Requirement: Follow a rumour on foot
A resident SHALL be able to find a hidden runestone independently of the automatic hero system.
#### Scenario: Frontier
- **WHEN** a resident starts a valley or inspects a rumour
- **THEN** the site lies on the starting bank outside initial sight and inspecting it grants no terrain knowledge or loot
#### Scenario: Arrival
- **WHEN** exploration reveals the site and a resident approaches it
- **THEN** the carving is visible and readable without an active tutorial and no reward is selected automatically
#### Scenario: Keep access
- **WHEN** a road, crop or building would occupy the site
- **THEN** the plan cannot bury the carving

### Requirement: Choose one shared outcome
A valley SHALL keep at most one irreversible encounter outcome, with explicit player action.
#### Scenario: Leave
- **WHEN** a visitor closes the story, walks away or lacks pack space for supplies
- **THEN** nothing is consumed and the choice remains available
#### Scenario: Cache
- **WHEN** a nearby resident chooses the cache with space
- **THEN** the pack receives one stone, hall stock stays unchanged and the other outcome closes
#### Scenario: Sight
- **WHEN** a nearby resident chooses sight
- **THEN** the shared discovery mask expands beyond the site and no item is awarded
#### Scenario: Return
- **WHEN** another resident visits or the valley reloads
- **THEN** a resolved site remembers its outcome and cannot pay again, and invalid outcome data is rejected
