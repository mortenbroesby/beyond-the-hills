## ADDED Requirements

### Requirement: Quiet crops
Runa SHALL be able to leave growing or ripe crops alone while walking.

#### Scenario: An unattended turnip ripens
- **WHEN** a crop grows without selection in ordinary play
- **THEN** no automatic growth or harvest card appears and tapping a bed still offers manual work

#### Scenario: Choose automatic picking
- **WHEN** Runa selects Auto harvest from her work choices
- **THEN** she harvests reachable ripe beds and returns produce until stopped or interrupted
