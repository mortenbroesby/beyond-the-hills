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

### Requirement: Grow households automatically in a village trial
Village SHALL allow the family trial across all homes, show eligibility and children, and keep each child's food, bed, identity and development separate from adult labour until maturity.

#### Scenario: Room and food for everyone
- **WHEN** an enabled square has a home with two adults and a spare bed, room including a waiting guest and two full stored suppers for two consecutive dawns
- **THEN** one child joins automatically, occupies a bed, eats at the next meal and cannot work, be assigned or be controlled

#### Scenario: Respect the waiting guest
- **WHEN** the waiting visitor would lose their bed, roster place or second stored meal to a new child, or an earlier meal was missed
- **THEN** no child joins and progress towards the next arrival resets, without dismissing or automatically accepting the visitor

#### Scenario: A child grows up
- **WHEN** four fed nights with a bed have passed, including through a save and reload
- **THEN** the same named child becomes one worker at dawn with unchanged population and household, retaining Runa and any pending invitation

#### Scenario: Interrupted growth
- **WHEN** food or a home is lost or the player stops the trial
- **THEN** existing children remain, a night without food or a bed grants no growth, rebuilding can rehouse them, and stopping prevents new arrivals

#### Scenario: Inspect the trial
- **WHEN** a player opens Meals and homes or an occupied cottage
- **THEN** children and growth are visible, site controls remain adult-only and only Village may enable the trial
