## ADDED Requirements

### Requirement: See winter shortages before supper

Village Overview SHALL surface the immediate stored food and fuel gap in autumn and winter.

#### Scenario: Supper covered but winter stores low

- **WHEN** the next supper is covered but stores fall short within the next three suppers before spring
- **THEN** the overview gives the missing quantities and opens the corresponding Readiness horizon without spending or assigning
- **AND** the warning clears after sufficient deliveries

#### Scenario: Supper at risk

- **WHEN** the very next supper is short
- **THEN** Food options stays available even if there is also a fuel shortage

#### Scenario: Try a delivery

- **WHEN** a player opens the winter link and chooses the temporary game
- **THEN** the player can compare leaving logs at the woodcutter with assigning a shared hauler before the first winter supper
- **AND** normal progress and the separate family trial remain available
