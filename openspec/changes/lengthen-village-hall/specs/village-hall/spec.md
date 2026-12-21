## ADDED Requirements

### Requirement: Single village landmark
The village SHALL retain one hall with a longer three-bay silhouette.

#### Scenario: Approaching camp
- **WHEN** the starting hall is present or raised and viewed from any bearing
- **THEN** the longer roof covers three side windows per side, the chimney aligns and the gate remains accessible without another hall option

### Requirement: Consistent building portraits
Building previews SHALL use the cached Build geometry.

#### Scenario: Inspecting a building
- **WHEN** either role inspects the hall or another building or browses the site list
- **THEN** its portrait shows the completed model including any site-specific style

#### Scenario: Locked knowledge
- **WHEN** a study or project is locked
- **THEN** its model is muted according to the state of that study or project

#### Scenario: Village header
- **WHEN** the player switches between Village and personal play
- **THEN** the header alternates between a full-width text and progress display and the player portrait with day details while preserving the day control
