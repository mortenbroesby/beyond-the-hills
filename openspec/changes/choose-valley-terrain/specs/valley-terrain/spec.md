## ADDED Requirements

### Requirement: Choose an opening
The game SHALL offer three distinct terrain starts with visible benefits and drawbacks before choosing a role.
#### Scenario: New valley
- **WHEN** a player previews any map and goes back from role selection
- **THEN** the map choice is available again and no checkpoint is replaced
#### Scenario: Continue
- **WHEN** the player continues a same-build game
- **THEN** map, work and remaining supplies are preserved without granting a second bonus
- **AND** invalid terrain identifiers and foreign builds are rejected

### Requirement: Elevation has consequences
The game SHALL use shared ground heights in travel, construction and presentation.
#### Scenario: Choose a shelf
- **WHEN** a proposed workshop spans a change in elevation
- **THEN** the preview explains that level ground is needed and the order spends nothing
- **AND** automatic building follows the same rule
#### Scenario: Haul uphill
- **WHEN** a worker travels uphill on an open ramp
- **THEN** the climb takes longer than on flat ground and paving reduces the cost
- **AND** a road forecast agrees with the trip in the selected direction
#### Scenario: Both starting roles
- **WHEN** a village or resident starts on each map
- **THEN** the hall, bridge and landmarks remain reachable and the steward can reach bread
- **AND** visible ground and taps agree across bearings
