## ADDED Requirements

### Requirement: Prioritise the current task on touch
The phone field SHALL keep the work command visually distinct from mail and persistent navigation.

#### Scenario: An unread letter during work
- **WHEN** Signe’s arrival is visible with a nearby action on the phone
- **THEN** the notification uses at most 70 layout units with separate Later and Today controls, leaving the action and shortcut row available

#### Scenario: Choose work
- **WHEN** an available nearby task has a result
- **THEN** the player sees the subject, verb and outcome above the fixed shortcuts and can still open Pack independently

#### Scenario: Choose an item
- **WHEN** the solo player selects a slot on a phone
- **THEN** the item state and guidance appear together before the actions and a pending transfer can be cancelled without a change

#### Scenario: Consistent selected button padding
- **WHEN** a player presses or focuses a narrow or wide button
- **THEN** the press rim uses a fixed inset and the focus cue does not change content layout or cover a label

#### Scenario: Switch between pointer and keyboard
- **WHEN** a pointer press focuses a command and the player later navigates by keyboard
- **THEN** the pointer shows only the press treatment and keyboard navigation restores a visible focus outline without changing target size

#### Scenario: Room around nearby actions
- **WHEN** a player approaches the campfire, a service or a neighbour in the phone field
- **THEN** the control row has matching left and right margins inside its frame, including while held, and the frame still shields the map
