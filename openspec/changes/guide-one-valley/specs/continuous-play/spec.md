## ADDED Requirements

### Requirement: Village first
A new valley SHALL open with building controls and active planning by default.

#### Scenario: Move between views
- **WHEN** a player follows a resident and chooses Village to build
- **THEN** the village tools appear without prompting for dismissal, the current job survives and the steward remains appointed

#### Scenario: Plan by hand
- **WHEN** automatic construction is disabled before a Normal start
- **THEN** the camp waits for a manual order and resuming stewardship leaves the existing work intact

### Requirement: Resident initiative
A resident SHALL pursue useful activity while watched and while the player plans the village.

#### Scenario: A day in the garden
- **WHEN** an independent resident has reachable seeds and clear ground
- **THEN** the resident gathers, plants and returns a real harvest without taking personal goods or a player-owned plot

#### Scenario: Deliberate guidance
- **WHEN** the player directs movement and stops
- **THEN** the resident waits until asked to carry on, including after a view change and restore
