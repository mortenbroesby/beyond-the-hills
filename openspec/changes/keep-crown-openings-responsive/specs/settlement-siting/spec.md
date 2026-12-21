## ADDED Requirements

### Requirement: Responsive automated opening
The simulation SHALL progress through expanding hill villages without recurring expensive work for unchanged conditions.

#### Scenario: Crowded highland
- **WHEN** Liv builds through day five on Stone Crown Normal seed 17
- **THEN** the diagnosed slow work is bounded and the village can feed and house its opening residents

#### Scenario: Reconsider a decision
- **WHEN** relevant terrain access, buildings or orders change or a checkpoint is restored
- **THEN** the decision reflects current conditions and save replay remains deterministic

#### Scenario: Other valleys
- **WHEN** the same opening runs on the other starting maps
- **THEN** ordinary deliveries, independent resident movement and decorative roads retain their behaviour

#### Scenario: Do not wall in a household
- **WHEN** a proposed body would cut the last walkable route between a settlement gate and the hall
- **THEN** the Village preview explains the access problem, confirmation makes no change and Liv skips that layout

#### Scenario: Keep alternatives available
- **WHEN** the player rotates or moves the building and every door has a path
- **THEN** the normal placement can proceed with no road requirement or automatic order
