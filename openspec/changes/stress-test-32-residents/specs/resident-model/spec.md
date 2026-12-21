## ADDED Requirements
### Requirement: Optional crowded settlement
The title settings SHALL offer a separate playable 32-resident settlement.
#### Scenario: Load the test
- **WHEN** a player first opens the test
- **THEN** 32 distinct neighbours have beds, Liv plans and Runa can be controlled
#### Scenario: Switch saves
- **WHEN** the player saves the test and returns to title
- **THEN** Continue still uses the ordinary settlement and the test may resume separately
#### Scenario: Regular recruitment
- **WHEN** a normal village reaches 16 residents
- **THEN** no extra test slots can join
