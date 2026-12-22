## ADDED Requirements

### Requirement: Assess the furniture order

The Village player SHALL see who can benefit before spending on furniture.

#### Scenario: Choose a cottage
- **WHEN** browsing an eligible cottage
- **THEN** show how many adults can receive the work reduction under current conditions and its size
- **AND** exclude children and distinguish paused benefits from an empty household

#### Scenario: Compare destinations
- **WHEN** moving between homes and a tavern
- **THEN** update the benefit for the destination and preserve price, availability and recovered sets
- **AND** browsing never orders or spends

#### Scenario: Measure the return
- **WHEN** comparing the three investments over several days
- **THEN** report both stock and activity and account for shortages without promising a fixed payback

#### Scenario: Same cost, different benefit
- **WHEN** a cottage can receive either a table or bunks
- **THEN** the Village player can compare current work eligibility with the additional beds and reach the existing bunk controls without placing an order
- **AND** compare five-day outcomes for both uses of the same materials without assuming visitors have arrived

#### Scenario: Try one spare plank
- **WHEN** opening the temporary joinery valley
- **THEN** start at a staffed-by-demand carpenter with one plank and eight neighbours in four homes
- **AND** allow either explicit purchase and a return to the title without replacing normal progress

#### Scenario: Confirm what is happening
- **WHEN** a carpenter is making or delivering bunks
- **THEN** the work status identifies bunks
- **AND** the temporary start shows an available shop and Runa's workplace does not advertise an unavailable cottage shortcut
