## ADDED Requirements

### Requirement: Illustrated construction book
Build SHALL use one side index, scrollable parchment list and expanded action pattern for construction choices after founding.

#### Scenario: Browse
- **WHEN** a player moves between Homes, Food, Materials, Workshops, Village, Transport and Power
- **THEN** the selected tab, preview, purpose and cost follow the same layout
- **AND** the active parchment tab remains distinct without dots beside any category
- **AND** scrolling to the last row never selects it or spends materials

#### Scenario: Choose
- **WHEN** a player taps a collapsed plan
- **THEN** its details expand in place and the action remains reachable
- **AND** only an explicit action starts placement, opens an existing site or pursues an unlock

#### Scenario: Manage
- **WHEN** a player chooses Manage grid from Power and returns
- **THEN** grid operations remain accessible separately from the Power list and the player can resume browsing

#### Scenario: Navigate
- **WHEN** the player uses Road, All projects or Research
- **THEN** each is reachable from every category and leaving research restores the browsing context
