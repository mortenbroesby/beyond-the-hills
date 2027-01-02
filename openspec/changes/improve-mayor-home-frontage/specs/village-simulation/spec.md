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
