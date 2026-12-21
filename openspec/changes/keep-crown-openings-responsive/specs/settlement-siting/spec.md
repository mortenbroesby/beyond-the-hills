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
