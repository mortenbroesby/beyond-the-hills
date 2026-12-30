## ADDED Requirements
### Requirement: Inspectors share a quiet button hierarchy
Standard inspector buttons SHALL use subtle satin shading and fine edges with distinct primary, warning, disabled and focus treatments.
#### Scenario: Manage an operating bakery
- **WHEN** a player selects a bakery in Village control
- **THEN** the panel pairs ingredients with output, emphasises Orders and labels each painted management action
#### Scenario: Suspend a workplace
- **WHEN** the player suspends a workplace
- **THEN** the button offers Resume, unavailable staffing stays disabled and resuming restores the original controls
#### Scenario: Inspect a sawmill on a short screen
- **WHEN** the player inspects a sawmill in landscape
- **THEN** its input, output, report shortcut and management controls remain accessible with the same button roles as the bakery

### Requirement: Enter from the portrait
The Village inspector SHALL offer a compact door icon on the portrait of an enterable building while retaining a named Inside command and a target of at least 44 logical units on both axes.
#### Scenario: Visit the bakery
- **WHEN** a player presses the portrait door
- **THEN** the selected room opens and Back leaves it
#### Scenario: Outdoor workplace
- **WHEN** a player selects a sawmill
- **THEN** no room entry badge appears
