## ADDED Requirements
### Requirement: Direct garden controls
A resident SHALL be able to change seed and see available quantities without reopening Tools.
#### Scenario: Choose or change
- **WHEN** a resident previews grain, fir, harvest or wild seeds
- **THEN** the preview costs nothing and each plant still needs a seed and an explicit order
#### Scenario: Repeat
- **WHEN** a resident requests another preview while planting or packing grain
- **THEN** successful work previews a neighbouring bed or nearby ripe crop without starting another order
#### Scenario: Cancel or run out
- **WHEN** the player steers away, runs out of seeds or fills the pack
- **THEN** no further crop is ordered or spent and the player retains control
