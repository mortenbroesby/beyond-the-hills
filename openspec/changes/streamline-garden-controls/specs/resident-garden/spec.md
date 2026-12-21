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

### Requirement: Resident work focus
A controlled resident SHALL sustain a selected activity and resume after each delivery without asking where to place each item.
#### Scenario: Focus on one job
- **WHEN** a resident chooses Garden, Gather, Harvest or Fish
- **THEN** the resident repeatedly tends their own garden, gathers discovered wild seed, collects ripe crops or fishes respectively
#### Scenario: Bring it home
- **WHEN** a focused resident harvests grain or catches a fish
- **THEN** the load travels back to the hall or camp and counts once on arrival before the resident sets out again
#### Scenario: Interrupt and resume
- **WHEN** a player holds or steers
- **THEN** the routine stops without losing a load, and a same-build restore preserves an active routine
