## ADDED Requirements

### Requirement: Gather in the village square
A finished hall SHALL offer a square for one spare plank and host voluntary breaks.

#### Scenario: Common ground
- **WHEN** the planner opens the square and enough residents are idle
- **THEN** two neighbours can gather without taking the last two free hands or spending supper

### Requirement: Welcome Astrid
The square SHALL attract one new resident and require an explicit welcome.

#### Scenario: A place to live
- **WHEN** dawn finds the square open with a spare bed and food for the enlarged village
- **THEN** Astrid waits there without joining the workforce until welcomed

#### Scenario: Missing resources
- **WHEN** the spare bed or food disappears before acceptance
- **THEN** the invitation waits and the population stays unchanged

#### Scenario: Welcome and recover
- **WHEN** the planner or Runa at the hall welcomes Astrid and restores the settlement
- **THEN** she has one place on the roster, a bed and a share of supper, Runa retains her identity and a second invitation is unavailable

### Requirement: Forecast a welcome
The square SHALL compare present and prospective household needs before accepting a visitor.

#### Scenario: Prepare before dawn
- **WHEN** a planner reviews the square without a visitor
- **THEN** the hall shows current and prospective residents, workers, bed margin, meal coverage and full suppers in reserve, without providing an active welcome action

#### Scenario: A cottage under construction
- **WHEN** a new cottage has been ordered but has not finished
- **THEN** its two planned beds are shown separately and only completion increases the available beds

#### Scenario: Packed meal and stored food
- **WHEN** packed supper covers the village but stores cannot also satisfy the invitation rule
- **THEN** the forecast distinguishes meal coverage from the stored food shortage, with no automatic transfer or acceptance

#### Scenario: Meet a waiting guest
- **WHEN** the planner or Runa at the door reviews a waiting visitor, cancels and then confirms
- **THEN** cancel keeps the invitation, confirmation rechecks the existing rules, and a successful welcome fills one bed without changing the player's role or identity

#### Scenario: An upgrade is still on the road
- **WHEN** a carpenter is making or delivering bunks
- **THEN** two beds count as planned until delivery, with cancellation dropping the planned pair and delivery adding them exactly once to actual capacity
