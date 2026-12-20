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

### Requirement: Three seeded detours
Every valley SHALL contain one runestone, one abandoned cabin and one outdoor treasure chest with stable randomized placement, clue order and supply finds.
#### Scenario: Another valley
- **WHEN** a player changes the layout seed
- **THEN** the three hidden places can change positions and rewards while remaining accessible from the starting side
#### Scenario: Search inside
- **WHEN** a resident walks to the abandoned cabin and enters
- **THEN** they can search the chest inside, leave at the door, and gain no housing or construction rights
#### Scenario: Find treasure
- **WHEN** the visitor opens the outdoor chest or searches inside the cabin with room
- **THEN** one seeded parcel enters their pack and the find is exhausted for every resident
#### Scenario: Retry safely
- **WHEN** the pack is full, the player declines, changes resident or reloads
- **THEN** no unclaimed parcel is consumed or rerolled and exhausted sites cannot pay twice
#### Scenario: Hillside cabin
- **WHEN** a seeded cabin falls on a hillside
- **THEN** its foundation reaches the downhill ground and the resident can still reach its door
#### Scenario: An empty cache is still a landmark
- **WHEN** a resident takes a parcel or returns to the cabin after a search
- **THEN** the empty chest appears open so the blocked floor square remains understandable
