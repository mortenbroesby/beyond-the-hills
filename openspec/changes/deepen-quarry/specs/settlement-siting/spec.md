## ADDED Requirements

### Requirement: Show individual quarry depth
Each quarry SHALL display nine working sections and three successive excavation layers inside its existing plot.

#### Scenario: Haul from a working pit
- **WHEN** a crew completes a stone cut
- **THEN** one section drops once even on a rich seam, and after 27 cuts the darkest layer persists while output continues

#### Scenario: Save or suspend
- **WHEN** the player suspends a quarry mid-cut or reloads a checkpoint
- **THEN** completed progress stays with that site and unfinished work adds no depth

#### Scenario: See the lift
- **WHEN** the player inspects a finished quarry
- **THEN** a timber derrick and suspended skip sit over the opening with an accessible entrance, and removing the quarry restores the meadow
