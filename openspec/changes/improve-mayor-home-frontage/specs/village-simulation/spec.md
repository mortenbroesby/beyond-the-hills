## ADDED Requirements

### Requirement: Usable residential frontage
The mayor SHALL prefer a residential street only when it serves the selected gate.

#### Scenario: Rear lane
- **WHEN** a lane lies behind the selected entrance or serves only a blocked rotation
- **THEN** the home receives no street bonus and remains eligible if otherwise legal

#### Scenario: Usable lane
- **WHEN** the selected gate or its next outward step meets the street
- **THEN** the home earns the existing street preference across review and restore

### Requirement: Current opening housing stress
The simulation SHALL exercise ordinary delegated expansion from inhabited River Meadow.

#### Scenario: Occupied Runa
- **WHEN** a Normal village grows under its mayor with Runa occupied and a checkpoint during expansion
- **THEN** it completes the starter frame and reaches 32 beds using ordinary supplies, with valid housing, served suppers and repeatable recovery

### Requirement: Feed planned housing
The mayor SHALL consider a second bakery for a large growing village short of food for its target.

#### Scenario: Spare beds and flour
- **WHEN** a village growing to 32 has at least 24 residents, spare beds, flour, one working bakery, insufficient stored supper for the target and an affordable legal yard
- **THEN** the mayor may order a second bakery through normal construction without bypassing admission or paused orders
- **AND** the seed 7 growth replay reaches 32 residents and recovers from interrupted baking

#### Scenario: Player-led comparison
- **WHEN** a player builds and prioritizes bread for the final arrivals
- **THEN** the manual replay reaches 32 by day 40 using ordinary production and passes the same shortage and recovery checks
